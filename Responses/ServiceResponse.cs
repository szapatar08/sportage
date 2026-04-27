namespace exam.Responses;

public class ServiceResponse<T>
{
    public T? Data { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }

    public ServiceResponse<T> Ok(T data)
    {
        return new ServiceResponse<T>()
        {
            Success = true,
            Data = data,
        };
    }
    
    public ServiceResponse<T> Error(string message)
    {
        return new ServiceResponse<T>()
        {
            Success = false,
            Message = message,
        };
    }
}