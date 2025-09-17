using System.Net;
using System.Text.RegularExpressions;
using BonusEngineMS.Application.Controllers.Shared;
using CorrelationId.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BonusEngineMS.Application.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TestController : CustomBaseController
    {
        private readonly ILogger<TestController> _logger;
        private readonly ICorrelationContextAccessor _correlationContext;
        private readonly IConfiguration _configuration;

        public TestController(
            ILogger<TestController> logger,
            IConfiguration configuration,
            ICorrelationContextAccessor correlationContext
        )
        {
            _logger = logger;
            _configuration = configuration;
            _correlationContext = correlationContext;
        }

        [HttpGet("")]
        public IActionResult Get()
        {
            _logger.LogInformation(
                "Calling get... Request CorrelationId : {CorrelationId}",
                _correlationContext.CorrelationContext.CorrelationId
            );
            _logger.LogInformation(
                "End of calling get... Request CorrelationId : {CorrelationId}",
                _correlationContext.CorrelationContext.CorrelationId
            );
            return Ok("Ok");
        }

        [HttpGet("error")]
        public IActionResult GetError()
        {
            try
            {
                throw new ArgumentException("Parameter cannot be null");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get a manual Error", new List<string> { "Test", "Test2" });
            }
            return NotFound("Ok");
        }

        [HttpGet("warning")]
        public IActionResult GetWarning()
        {
            _logger.LogWarning(
                "Warning Log : {CorrelationId}",
                _correlationContext.CorrelationContext.CorrelationId
            );
            return NotFound("Ok");
        }

        [HttpGet("EnvParams")]
        public IActionResult GetEnvParams()
        {
            var environmentVariables = _configuration
                .AsEnumerable()
                .Where(kv => kv.Value != null)
                .ToDictionary(kv => kv.Key, kv => kv.Value);

            _logger.LogInformation(
                "Calling EnvParams... Request CorrelationId : {CorrelationId}",
                _correlationContext.CorrelationContext.CorrelationId
            );
            return Ok(environmentVariables);
        }

        [HttpGet("GetExternalIp")]
        public IActionResult GetExternalIp()
        {
            // some random comments
            return Ok(GetIp());
        }

        private string GetIp()
        {
            try
            {
                string externalIP;
                using (var webClient = new WebClient())
                {
                    externalIP = webClient.DownloadString("http://checkip.dyndns.org/");
                    externalIP = (new Regex(@"\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}"))
                        .Matches(externalIP)[0]
                        .ToString();
                }
                return externalIP;
            }
            catch
            {
                return null;
            }
        }
    }
}
