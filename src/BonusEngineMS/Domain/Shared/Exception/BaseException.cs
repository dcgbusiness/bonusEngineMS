using System.Text.RegularExpressions;

namespace BonusEngineMS.Domain.Shared.Exception;

public abstract class BaseException : System.Exception
{
    /// <summary>
    /// Create a user/api friendly error message
    /// </summary>
    /// <param name="error">Error Tuple(int,string)</param>
    /// <param name="args">arguments values to replace the placeholders in the error message</param>
    public BaseException((int errorCode, string message) error, string[] args)
        : base(ResolveMessage(error, args))
    {
        ErrorCode = error.errorCode;
    }

    private static string ResolveMessage((int errorCode, string message) error, string[] args)
    {
        var message = args != null ? string.Format(error.message, args) : error.message;
        return Regex.Replace(message, @" ?\{.*?\}", string.Empty);
    }

    public int ErrorCode { get; set; }
}
