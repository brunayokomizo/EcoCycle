using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EcoCycle.Web.Models;

namespace EcoCycle.Web.Services;

public sealed class EcoCycleApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private string? _accessToken;

    public string? Role { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(_accessToken);

    public async Task LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/auth/token",
            new { Username = username, Password = password },
            JsonOptions,
            cancellationToken);
        var token = await ReadResponseAsync<TokenResponse>(response, cancellationToken);
        _accessToken = token.AccessToken;
        Role = token.Role;
    }

    public void Logout()
    {
        _accessToken = null;
        Role = null;
    }

    public Task<PagedResponse<CollectionPoint>> GetPointsAsync(CancellationToken cancellationToken = default) =>
        GetAsync<PagedResponse<CollectionPoint>>("api/pontos-coleta?page=1&pageSize=100", cancellationToken);

    public Task<PagedResponse<WasteType>> GetWasteTypesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<PagedResponse<WasteType>>("api/tipos-residuo?page=1&pageSize=100", cancellationToken);

    public Task<PagedResponse<DisposalRecord>> GetDisposalsAsync(CancellationToken cancellationToken = default) =>
        GetAsync<PagedResponse<DisposalRecord>>("api/registros-descarte?page=1&pageSize=20", cancellationToken);

    public Task<PagedResponse<CollectionOrder>> GetOrdersAsync(CancellationToken cancellationToken = default) =>
        GetAsync<PagedResponse<CollectionOrder>>("api/ordens-coleta?page=1&pageSize=100", cancellationToken);

    public Task<PagedResponse<HazardousWasteAudit>> GetHazardousAuditAsync(CancellationToken cancellationToken = default) =>
        GetAsync<PagedResponse<HazardousWasteAudit>>(
            "api/auditoria/residuos-perigosos?page=1&pageSize=20",
            cancellationToken);

    public Task<SustainabilitySummary> GetSustainabilityAsync(CancellationToken cancellationToken = default) =>
        GetAsync<SustainabilitySummary>(
            "api/indicadores/sustentabilidade?page=1&pageSize=100",
            cancellationToken);

    public Task<DisposalRecord> CreateDisposalAsync(
        CreateDisposalRequest request,
        CancellationToken cancellationToken = default) =>
        SendAsync<DisposalRecord>(HttpMethod.Post, "api/registros-descarte", request, cancellationToken);

    public Task<CollectionPoint> CreatePointAsync(
        CreatePointRequest request,
        CancellationToken cancellationToken = default) =>
        SendAsync<CollectionPoint>(HttpMethod.Post, "api/pontos-coleta", request, cancellationToken);

    public Task<WasteType> CreateWasteTypeAsync(
        CreateWasteTypeRequest request,
        CancellationToken cancellationToken = default) =>
        SendAsync<WasteType>(HttpMethod.Post, "api/tipos-residuo", request, cancellationToken);

    public Task<CollectionOrder> CompleteOrderAsync(int orderId, CancellationToken cancellationToken = default) =>
        SendAsync<CollectionOrder>(
            HttpMethod.Patch,
            $"api/ordens-coleta/{orderId}/status",
            new UpdateOrderStatusRequest("CONCLUIDO"),
            cancellationToken);

    private Task<T> GetAsync<T>(string path, CancellationToken cancellationToken) =>
        SendAsync<T>(HttpMethod.Get, path, body: null, cancellationToken);

    private async Task<T> SendAsync<T>(
        HttpMethod method,
        string path,
        object? body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path);
        if (!string.IsNullOrEmpty(_accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body, options: JsonOptions);
        }

        using var response = await httpClient.SendAsync(request, cancellationToken);
        return await ReadResponseAsync<T>(response, cancellationToken);
    }

    private static async Task<T> ReadResponseAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            var value = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            return value ?? throw new EcoCycleApiException(
                response.StatusCode,
                "A API retornou uma resposta vazia ou inválida.");
        }

        var detail = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = TryGetErrorMessage(detail) ?? $"A API respondeu HTTP {(int)response.StatusCode}.";
        throw new EcoCycleApiException(response.StatusCode, message);
    }

    private static string? TryGetErrorMessage(string content)
    {
        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;
            var title = root.TryGetProperty("title", out var titleElement) ? titleElement.GetString() : null;
            var detail = root.TryGetProperty("detail", out var detailElement) ? detailElement.GetString() : null;
            return string.Join(" ", new[] { title, detail }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

public sealed class EcoCycleApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
