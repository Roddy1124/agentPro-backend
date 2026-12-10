namespace AgentPro_backend.Common.Responses;

public class ApiResponse<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string ErrorMessage { get; set; }
    
    public ApiResponse()
    {
        IsSuccess = false;
        ErrorMessage = string.Empty;
    }

    public ApiResponse(T data)
    {
        IsSuccess = true;
        Data = data;
        ErrorMessage = string.Empty;
    }

    public ApiResponse(Exception ex)
    {
        IsSuccess = false;
        Data = default(T);
        ErrorMessage = ex.Message;
    }
}