namespace EcoCycle.Api.Services;

public enum ServiceError
{
    NotFound,
    Conflict,
    InvalidRange
}

public sealed record ServiceResult<T>(T? Value, ServiceError? Error = null) where T : class
{
    public static ServiceResult<T> Success(T value) => new(value);
    public static ServiceResult<T> Failure(ServiceError error) => new(null, error);
}
