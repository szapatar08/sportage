namespace exam.Responses;

public class ServiceResponse<T>
{
    public T? Data { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }

    public ServiceResponse<T> Ok(T? data, string message)
    {
        return new ServiceResponse<T>()
        {
            Success = true,
            Data = data,
            Message = message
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