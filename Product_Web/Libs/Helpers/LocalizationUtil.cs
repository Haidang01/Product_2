using System;
using Libs.Constants;
using Libs.Resources;
using Microsoft.Extensions.Localization;

namespace Libs.Helpers;

public static class LocalizationUtil
{
    private static IStringLocalizer<IBaseMessages> _localize = null!;
    private static bool _hasInit;

    /// <summary>
    /// Set config -> Only run 1 time in Program.cs
    /// </summary>
    /// <param name="localize"></param>
    public static void Init(IStringLocalizer<IBaseMessages> localize)
    {
        if (_hasInit)
        {
            return;
        }

        _localize = localize ?? throw new ArgumentNullException(nameof(localize));
        _hasInit = true;
    }

    public static string Get(string message, params object[] args)
    {
        if (_localize == null)
        {
            throw new InvalidOperationException("LocalizationUtil is not initialized. Please call Init first.");
        }

        return _localize[message, args];
    }

    public static string Get(Message message)
    {
        if (_localize == null)
        {
            throw new InvalidOperationException("LocalizationUtil is not initialized. Please call Init first.");
        }
        return _localize[message.MessageCode, message.Args];
    }
}