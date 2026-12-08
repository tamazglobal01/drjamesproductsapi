
namespace drjamesapi.Models.DTO
{
    public class ResponseDTO
    {
        public object? Result { get; set; }
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public int ResponseCode { get; set; }
    }


    public class APIResponse<T>
    {
        public int StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public T? Data { get; set; }
    }


}
