using System.Text.Json.Serialization;

namespace ECommerce.Application.Common
{
    public sealed record Error(string Code, string Description, ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Faliure(string code = "General.Failure", string description = "General Faliure Has Occured")
        => new Error(code, description);
        public static Error Validation(string code = "General.Validation", string description = "Validation Failed")
        => new Error(code, description);
        public static Error NotFound(string code = "General.NotFound", string description = "Resource Not Found")
        => new Error(code, description, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string description = "Conflict Has Occured")
        => new Error(code, description, ErrorType.Conflict);
        public static Error UnAuthorized(string code = "General.UnAuthorized", string description = "UnAuthorized")
        => new Error(code, description, ErrorType.UnAuthorized);
        public static Error Forbidden(string code = "General.Forbidden", string description = "Forbidden")
        => new Error(code, description, ErrorType.Forbidden);
        public static Error InvalidCredintials(string code = "General.InvalidCredintials", string description = "Invalid Credintials")
        => new Error(code, description, ErrorType.InvalidCredintials);
        
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        UnAuthorized = 4,
        Forbidden = 5,
        InvalidCredintials = 6,
    }
}