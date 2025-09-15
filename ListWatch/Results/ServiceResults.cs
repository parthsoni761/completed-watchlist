namespace ListWatch.Results
{
    public class ServiceResult
    {
        public bool Succeeded { get; protected set; }
        public string? ErrorMessage { get; protected set; }
        public ServiceResultType ResultType { get; protected set; }

        public static ServiceResult Success() => new() { Succeeded = true, ResultType = ServiceResultType.Success };
        public static ServiceResult Failure(string error, ServiceResultType type = ServiceResultType.Error) =>
            new() { Succeeded = false, ErrorMessage = error, ResultType = type };

        public static ServiceResult NotFound(string error = "Not found.") => Failure(error, ServiceResultType.NotFound);
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; private set; }

        public static ServiceResult<T> Success(T data) => new() { Succeeded = true, Data = data, ResultType = ServiceResultType.Success };
        public new static ServiceResult<T> Failure(string error, ServiceResultType type = ServiceResultType.Error) =>
            new() { Succeeded = false, ErrorMessage = error, ResultType = type };

        public new static ServiceResult<T> NotFound(string error = "Not found.") => Failure(error, ServiceResultType.NotFound);
        public static ServiceResult<T> Conflict(string error = "Conflict.") => Failure(error, ServiceResultType.Conflict);
    }

    public enum ServiceResultType { Success, Error, NotFound, Conflict }
}