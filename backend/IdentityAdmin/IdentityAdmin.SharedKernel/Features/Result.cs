namespace IdentityAdmin.SharedKernel.Features
{
    public class Result<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static Result<T> Ok(T data, string message = "") =>
            new() { Success = true, Data = data, Message = message };

        public static Result<T> Fail(params string[] messages) =>
            new() { Success = false, Message = string.Join("; ", messages) };

        public static Result<T> FailWithList(IEnumerable<string> messages) =>
            new() { Success = false, Message = string.Join("; ", messages) };
    }

    public class Result : Result<object?>
    {
        public static Result Ok(string message = "") =>
            new() { Success = true, Message = message };

        public static Result Fail(string message) =>
            new() { Success = false, Message = message };
    }
}
