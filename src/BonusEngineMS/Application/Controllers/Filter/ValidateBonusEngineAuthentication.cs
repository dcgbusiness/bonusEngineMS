using System.Security.Cryptography;
using System.Text;
using BonusEngineMS.Application.BonusEngine.Service;
using BonusEngineMS.Application.Utils;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Application.Controllers.Filter;

/// <summary>
/// Action filter that validates the authentication of bonus engine requests
/// by verifying the signature in the request headers.
/// </summary>
public class ValidateBonusEngineAuthentication : ActionFilterAttribute
{
    private readonly IOptions<BonusEngineOptions> _bonusEngineOptions;
    private readonly ILogger<BonusEngineService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidateBonusEngineAuthentication"/> class.
    /// </summary>
    /// <param name="bonusEngineOptions">Configuration options for the bonus engine.</param>
    /// <param name="logger">Logger instance for recording validation events.</param>
    public ValidateBonusEngineAuthentication(
        IOptions<BonusEngineOptions> bonusEngineOptions,
        ILogger<BonusEngineService> logger
    )
    {
        _bonusEngineOptions = bonusEngineOptions;
        _logger = logger;
    }

    /// <summary>
    /// Executes before the action method and validates the authentication signature.
    /// </summary>
    /// <param name="context">The context for the executing action.</param>
    /// <param name="next">The delegate to execute after validation.</param>
    /// <returns>A Task representing the asynchronous operation.</returns>
    public override async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next
    )
    {
        HttpRequest? request = context.HttpContext.Request;

        ValidateAuthentication(
            signatureHeader: request
                .Headers[_bonusEngineOptions.Value.AuthenticationHeaderValue]
                .FirstOrDefault()
        );

        await next();
    }

    /// <summary>
    /// Validates the authentication signature from the request header.
    /// </summary>
    /// <param name="signatureHeader">The signature value from the request header.</param>
    /// <exception cref="SecurityException.UnauthorizedAccessException">Thrown when the signature is missing or invalid.</exception>
    private void ValidateAuthentication(string? signatureHeader)
    {
        if (string.IsNullOrEmpty(signatureHeader))
        {
            _logger.LogError($"Unauthorized Access");

            throw new SecurityException.UnauthorizedAccessException(ErrorCode.ACCESS_DENIED);
        }

        byte[] hash;
        hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(_bonusEngineOptions.Value.AuthenticationHeaderValue)
        );

        // Verify the signature
        bool isSignatureValid = SignatureVerifier.Verify(
            hash,
            signatureHeader,
            _bonusEngineOptions.Value.ExternalPublicKey
        );

        if (!isSignatureValid)
        {
            _logger.LogError($"Invalid signature: {signatureHeader}");

            throw new SecurityException.UnauthorizedAccessException(ErrorCode.ACCESS_UNAUTHORIZED);
        }
    }
}
