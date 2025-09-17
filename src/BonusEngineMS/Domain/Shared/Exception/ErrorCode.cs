namespace BonusEngineMS.Domain.Shared.Exception;

/// <summary>
/// Contains standardized error codes used throughout the application.
/// Each error code consists of an integer code and a descriptive message.
/// </summary>
public abstract class ErrorCode
{
    //Generic 1-99 (Tuple type)

    /// <summary>
    /// Error code for when a requested resource cannot be found.
    /// </summary>
    public static (int errorCode, string errorMessage) NOT_FOUND = (1, "Not Found!");

    /// <summary>
    /// Error code for when access to a resource is denied due to insufficient permissions.
    /// </summary>
    public static (int errorCode, string errorMessage) ACCESS_DENIED = (2, "Access denied!");

    /// <summary>
    /// Error code for when a required argument is null. The message accepts a parameter for the argument name.
    /// </summary>
    public static (int errorCode, string errorMessage) NULL_ARGUMENT = (3, "Null Argument {0}!");

    /// <summary>
    /// Error code for when a query returns no records when at least one was expected.
    /// </summary>
    public static (int errorCode, string errorMessage) NO_RECORD_FOUND = (
        4,
        "No record was found!"
    );

    /// <summary>
    /// Error code for when access is attempted without proper authentication.
    /// </summary>
    public static (int errorCode, string errorMessage) ACCESS_UNAUTHORIZED = (
        5,
        "Access unauthorized!"
    );

    /// <summary>
    /// Error code for general internal server errors.
    /// </summary>
    public static (int errorCode, string errorMessage) INTERNAL_ERROR = (6, "Internal error!");

    /// <summary>
    /// Error code for when an operation is not supported by the system.
    /// </summary>
    public static (int errorCode, string errorMessage) UNSUPPORTED_OPERATION_ERROR = (
        7,
        "Unsupported operation!"
    );

    /// <summary>
    /// Error code for when a request is malformed or contains invalid data.
    /// </summary>
    public static (int errorCode, string errorMessage) BAD_REQUEST = (
        8,
        "Bad request, invalid data provided!"
    );

    /// <summary>
    /// Error code for when a bonus code is invalid or does not exist.
    /// </summary>
    public static (int errorCode, string errorMessage) APPLY_BONUS_CODE_INVALID = (
        100,
        "The bonus code is invalid or does not exist"
    );
}
