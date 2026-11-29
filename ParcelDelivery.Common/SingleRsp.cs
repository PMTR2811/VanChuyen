namespace ParcelDelivery.Common;

public class SingleRsp
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }

    public void SetError(string message)
    {
        Success = false;
        Message = message;
    }
}