namespace TontikMonopoly.Core.Models;

public sealed record OperationResult(bool Success, string Message, bool NeedsConfirmation = false)
{
    public static OperationResult Ok(string message = "") => new(true, message);

    public static OperationResult Warn(string message) => new(true, message);

    public static OperationResult Fail(string message) => new(false, message);

    public static OperationResult Confirm(string message) => new(false, message, true);
}
