namespace ExepenceTracker.GenericResponce;

public class ResponceResult<T>
{
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public T Data { get; set; }
    public static ResponceResult<T> Success(T data, string message)
    {
        return new ResponceResult<T>
        {
            StatusCode = 200,
            IsSuccess = true,
            Message = message,
            Data = data
        };
    }
    public static ResponceResult<T> Failure(string message, int statusCode = 400)
    {
        return new ResponceResult<T>
        {
            StatusCode = statusCode,
            IsSuccess = false,
            Message = message,
            Data = default
        };
    }

    public static ResponceResult<T> Added(T data, string message)
    {
        return new ResponceResult<T>
        {
            StatusCode = 200,
            IsSuccess = true,
            Message = message,
            Data = data
        };
    }


    public static ResponceResult<T> Exist(T data, string message)
    {
        return new ResponceResult<T>
        {
            StatusCode = 409,
            IsSuccess = true,
            Message = "Category not found, first create categry",
            Data = data
        };
    }
}