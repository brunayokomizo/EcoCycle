using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoCycle.Web.Models;
using EcoCycle.Web.Services;

namespace EcoCycle.Web.ViewModels;

public partial class EcoCycleDashboardViewModel(EcoCycleApiClient apiClient) : ObservableObject
{
    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string sector = string.Empty;

    [ObservableProperty]
    private int selectedPointId;

    [ObservableProperty]
    private int selectedWasteTypeId;

    [ObservableProperty]
    private decimal disposalWeightKg;

    [ObservableProperty]
    private string newPointName = string.Empty;

    [ObservableProperty]
    private string newPointLocation = string.Empty;

    [ObservableProperty]
    private decimal newPointCapacityKg;

    [ObservableProperty]
    private string newWasteTypeName = string.Empty;

    [ObservableProperty]
    private string newWasteClassification = "Reciclavel";

    [ObservableProperty]
    private decimal newCarbonFactor;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? message;

    [ObservableProperty]
    private bool messageIsError;

    [ObservableProperty]
    private string activeSection = "overview";

    [ObservableProperty]
    private IReadOnlyList<CollectionPoint> points = [];

    [ObservableProperty]
    private IReadOnlyList<WasteType> wasteTypes = [];

    [ObservableProperty]
    private IReadOnlyList<DisposalRecord> disposals = [];

    [ObservableProperty]
    private IReadOnlyList<CollectionOrder> orders = [];

    [ObservableProperty]
    private IReadOnlyList<HazardousWasteAudit> hazardousAudit = [];

    [ObservableProperty]
    private SustainabilitySummary? sustainability;

    public bool IsAuthenticated => apiClient.IsAuthenticated;
    public bool CanManageOrders => apiClient.Role is "Logistica" or "Administrador";
    public bool CanRegisterDisposals => apiClient.Role is "Operador" or "Administrador";
    public bool CanManageCatalog => apiClient.Role == "Administrador";
    public string? Role => apiClient.Role;

    [RelayCommand]
    private async Task LoginAsync()
    {
        await RunAsync(async () =>
        {
            await apiClient.LoginAsync(Username.Trim(), Password);
            Password = string.Empty;
            await LoadDashboardAsync();
            SetSuccess($"Acesso autorizado ao EcoCycle para o perfil {Role}.");
        });
    }

    [RelayCommand]
    private async Task RefreshAsync() =>
        await RunAsync(async () =>
        {
            await LoadDashboardAsync();
            SetSuccess("Dados atualizados.");
        });

    [RelayCommand]
    private async Task RegisterDisposalAsync()
    {
        if (SelectedPointId <= 0 || SelectedWasteTypeId <= 0 || DisposalWeightKg <= 0 ||
            string.IsNullOrWhiteSpace(Sector))
        {
            SetError("Informe ponto, resíduo, setor e peso maior que zero.");
            return;
        }

        await RunAsync(async () =>
        {
            var created = await apiClient.CreateDisposalAsync(new CreateDisposalRequest(
                SelectedPointId,
                SelectedWasteTypeId,
                Sector.Trim(),
                DisposalWeightKg));
            Sector = string.Empty;
            DisposalWeightKg = 0;
            await LoadDashboardAsync();
            SetSuccess($"Descarte #{created.Id} registrado. Carbono evitado: {created.CarbonoEvitadoKg:N2} kg.");
        });
    }

    [RelayCommand]
    private async Task CompleteOrderAsync(int orderId) =>
        await RunAsync(async () =>
        {
            var completed = await apiClient.CompleteOrderAsync(orderId);
            await LoadDashboardAsync();
            SetSuccess($"Ordem #{completed.Id} concluída; volume do ponto atualizado.");
        });

    [RelayCommand]
    private async Task CreatePointAsync()
    {
        if (string.IsNullOrWhiteSpace(NewPointName) ||
            string.IsNullOrWhiteSpace(NewPointLocation) ||
            NewPointCapacityKg <= 0)
        {
            SetError("Informe nome, localização e capacidade maior que zero.");
            return;
        }

        await RunAsync(async () =>
        {
            var created = await apiClient.CreatePointAsync(new CreatePointRequest(
                NewPointName.Trim(),
                NewPointLocation.Trim(),
                NewPointCapacityKg));
            NewPointName = string.Empty;
            NewPointLocation = string.Empty;
            NewPointCapacityKg = 0;
            await LoadDashboardAsync();
            SetSuccess($"Ponto de coleta “{created.Nome}” cadastrado.");
        });
    }

    [RelayCommand]
    private async Task CreateWasteTypeAsync()
    {
        if (string.IsNullOrWhiteSpace(NewWasteTypeName) || NewCarbonFactor < 0 ||
            NewWasteClassification is not ("Reciclavel" or "Perigoso"))
        {
            SetError("Informe o nome, um fator de carbono válido e a classificação do resíduo.");
            return;
        }

        await RunAsync(async () =>
        {
            var created = await apiClient.CreateWasteTypeAsync(new CreateWasteTypeRequest(
                NewWasteTypeName.Trim(),
                NewCarbonFactor,
                NewWasteClassification));
            NewWasteTypeName = string.Empty;
            NewCarbonFactor = 0;
            await LoadDashboardAsync();
            SetSuccess($"Tipo de resíduo “{created.Nome}” cadastrado.");
        });
    }

    [RelayCommand]
    private void Logout()
    {
        apiClient.Logout();
        Points = [];
        WasteTypes = [];
        Disposals = [];
        Orders = [];
        HazardousAudit = [];
        Sustainability = null;
        ActiveSection = "overview";
        SetSuccess("Sessão encerrada.");
    }

    private async Task LoadDashboardAsync()
    {
        var loadedPoints = await apiClient.GetPointsAsync();
        var loadedTypes = await apiClient.GetWasteTypesAsync();
        var loadedDisposals = await apiClient.GetDisposalsAsync();
        Points = loadedPoints.Items;
        WasteTypes = loadedTypes.Items;
        Disposals = loadedDisposals.Items;
        Sustainability = await apiClient.GetSustainabilityAsync();

        if (Points.Count > 0 && SelectedPointId == 0)
        {
            SelectedPointId = Points[0].Id;
        }

        if (WasteTypes.Count > 0 && SelectedWasteTypeId == 0)
        {
            SelectedWasteTypeId = WasteTypes[0].Id;
        }

        if (CanManageOrders)
        {
            var loadedOrders = await apiClient.GetOrdersAsync();
            var loadedAudit = await apiClient.GetHazardousAuditAsync();
            Orders = loadedOrders.Items;
            HazardousAudit = loadedAudit.Items;
        }
    }

    private async Task RunAsync(Func<Task> action)
    {
        IsBusy = true;
        Message = null;
        try
        {
            await action();
        }
        catch (EcoCycleApiException exception)
        {
            SetError(exception.Message);
        }
        catch (HttpRequestException)
        {
            SetError("Não foi possível conectar à API. Verifique se os serviços estão ativos.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void SetSuccess(string message)
    {
        Message = message;
        MessageIsError = false;
    }

    private void SetError(string message)
    {
        Message = message;
        MessageIsError = true;
    }
}
