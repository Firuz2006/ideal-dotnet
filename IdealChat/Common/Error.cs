namespace IdealChat.Common;

public abstract record Error(string Code, string Message);

public record NotFoundError(string Entity, object Key)
    : Error("not_found", $"{Entity} with key '{Key}' was not found.");

public record ConflictError(string Message)
    : Error("conflict", Message);

public record ForbiddenError(string Message)
    : Error("forbidden", Message);

public record ValidationError(string Field, string Message)
    : Error("validation", Message);
