using System;
using System.Collections.Generic;
using Libs.Constants;
using Libs.Helpers;

namespace Libs.Models.Commons;

public class HdsResponse<T>
{
    // Indicates if the response is successful.
    public bool Success { get; init; }

    // The localized message for the response.
    public string Message { get; init; } = LocalizationUtil.Get(SuccessMessages.Ok);

    // The data payload for the response.
    public T Data { get; set; }

    public string Timestamp { get; init; } = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

    // A list of error messages if the response is not successful.
    public List<string> Errors { get; init; } = new();

    // Default constructor for successful responses.
    public HdsResponse()
    {
    }

    // Constructor to initialize a response with a specific message.
    public HdsResponse(Message message)
    {
        Success = IsSuccessCode(message.Code);
        Message = LocalizationUtil.Get(message);
    }

    // Constructor to initialize a response with a message and data.
    public HdsResponse(Message message, T data) : this(message)
    {
        Data = data;
    }

    // Constructor to initialize a response with a message and errors.
    public HdsResponse(Message message, List<string> errors) : this(message)
    {
        Success = false; // If there are errors, the response is not successful.
        Errors = errors ?? new List<string>();
    }

    // Static method to quickly create a success response with data.
    public static HdsResponse<T> SuccessResponse(T data, string message = null)
        => new()
        {
            Success = true,
            Data = data,
            Message = message ?? LocalizationUtil.Get(SuccessMessages.Ok)
        };

    // Static method to quickly create an error response with a message and optional errors.
    public static HdsResponse<T> ErrorResponse(Message message, List<string> errors = null)
        => new HdsResponse<T>(message, errors);

    /// <summary>
    /// Determines if the response code represents a success (2xx range).
    /// </summary>
    private static bool IsSuccessCode(int code) => code is >= 200 and < 300;
}