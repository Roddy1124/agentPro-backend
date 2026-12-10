namespace AgentPro_backend.Common.Responses;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public ICollection<string> Errors { get; set; }  = [];
}