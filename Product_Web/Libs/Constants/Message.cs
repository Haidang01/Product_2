using System;
using System.Collections.Generic;
using Libs.Helpers;
using Microsoft.AspNetCore.Http;

namespace Libs.Constants;

public sealed record Message(int Code, string MessageCode, params object[] Args);

public static class SuccessMessages
{
    public static readonly Message Ok = new(StatusCodes.Status200OK, "messages.ok");
    public static readonly Message Created = new(StatusCodes.Status201Created, "messages.created");
    public static readonly Message Updated = new(StatusCodes.Status200OK, "messages.updated");
    public static readonly Message Deleted = new(StatusCodes.Status200OK, "messages.deleted");
    public static readonly Message NoContent = new(StatusCodes.Status204NoContent, "messages.no_content");
}

public static class ErrorMessages
{
    public static readonly Message InvalidAccount = new(StatusCodes.Status400BadRequest, "errors.invalid_account");
    public static readonly Message Unauthorized = new(StatusCodes.Status401Unauthorized, "errors.unauthorized");
    public static readonly Message InvalidValue = new(StatusCodes.Status400BadRequest, "errors.invalid_value");
    public static readonly Message Forbidden = new(StatusCodes.Status403Forbidden, "errors.forbidden");
    public static Message BadRequest(string key) => new Message(StatusCodes.Status400BadRequest, key);

    public static class NotFound
    {
        public static readonly Message Mold = new(StatusCodes.Status404NotFound, "errors.not_found.mold");
        public static readonly Message Account = new(StatusCodes.Status404NotFound, "errors.not_found.account");
        public static readonly Message Product = new(StatusCodes.Status404NotFound, "errors.not_found.product");
    }

    public static readonly Message Conflict = new(StatusCodes.Status409Conflict, "errors.conflict");

    public static readonly Message InternalServerError =
        new(StatusCodes.Status500InternalServerError, "errors.internal_server_error");

    public static readonly Message CodeIsDuplicate = new(StatusCodes.Status400BadRequest, "errors.code_is_duplicate");
    public static readonly Message NameIsDuplicate = new(StatusCodes.Status400BadRequest, "errors.name_is_duplicate");

    public static readonly Message NotAuthentication = new(StatusCodes.Status403Forbidden, "errors.not_authentication");

    // public static Message EntityNotFound<T, TClass>(T id) => new(StatusCodes.Status404NotFound,
    //     "errors.entity_not_found", typeof(TClass).Name, id!);
    //
    public static Message EntityNotFound(string tableName, Guid id)
    {
        var entityName = GetLocalizedName(tableName);
        return new Message(StatusCodes.Status404NotFound,
            "errors.entity_not_found",
            entityName,
            id!);
    }

    public static Message ExistsByName(string name) =>
        new(StatusCodes.Status400BadRequest, "errors.exists_by_name", name);

    public static Message ExistsByCode(string code) =>
        new(StatusCodes.Status400BadRequest, "errors.exists_by_code", code);

    private static readonly Dictionary<string, string> LocalizationDictionary = new()
    {
        { "MasterMold", LocalizationUtil.Get("entity.mold") },
    };

    private static string GetLocalizedName(string entityName)
    {
        return LocalizationDictionary.TryGetValue(entityName, out var localizedName)
            ? localizedName
            : entityName;
    }
}