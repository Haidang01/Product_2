using System;
using Libs.Constants;
using Libs.Helpers;

namespace WebAPI.Exceptions;

public class HdsException : Exception
{
    public Message Error { get; }

    public HdsException(Message error)
        : base(error.MessageCode + ": " + (LocalizationUtil.Get(error) ?? "Localization not available"))
    {
        Error = error;
    }
}