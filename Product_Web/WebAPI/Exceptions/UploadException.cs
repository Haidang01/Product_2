using System;

namespace WebAPI.Exceptions;

public class UploadException : Exception
{
    // Dữ liệu kèm theo lỗi
    public string Data { get; }

    // Constructor cho UploadException
    public UploadException(string message, string data = null)
        : base(message)
    {
        Data = data;
    }

    // Constructor cho UploadException với InnerException
    public UploadException(string message, Exception innerException, string data = null)
        : base(message, innerException)
    {
        Data = data;
    }
}