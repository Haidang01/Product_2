using Libs.Constants;
using Libs.Models.Commons;

namespace Libs.Helpers;

public static class ResponseUtil
{
    public static HdsResponse<T> Ok<T>(T data)
        => HdsResponse<T>.SuccessResponse(data, LocalizationUtil.Get(SuccessMessages.Ok));

    public static HdsResponse<T> Created<T>(T data)
        => HdsResponse<T>.SuccessResponse(data, LocalizationUtil.Get(SuccessMessages.Created));

    public static HdsResponse<T> Updated<T>(T data)
        => HdsResponse<T>.SuccessResponse(data, LocalizationUtil.Get(SuccessMessages.Updated));

    public static HdsResponse<string> Deleted()
        => new HdsResponse<string>(SuccessMessages.Deleted);

    public static HdsResponse<T> Build<T>(int code, string message, T data)
    {
        return new HdsResponse<T>
        {
            Message = message,
            Data = data,
        };
    }

    public static HdsResponse<string> Error(Message message)
    {
        return new HdsResponse<string>(message);
    }

    public static HdsResponse<string> Unauthorized()
    {
        return new HdsResponse<string>(ErrorMessages.Unauthorized);
    }

    public static HdsResponse<string> Forbidden()
    {
        return new HdsResponse<string>(ErrorMessages.Forbidden);
    }
}