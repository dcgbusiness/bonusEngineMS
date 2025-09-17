using BonusEngineMS.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BonusEngineMS.Application.Controllers.Shared;

using System.Collections.Generic;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class AddRequiredHeaderParameter : IOperationFilter
{
    private readonly BonusEngineOptions _bonusEngineOptions;

    // Directory of paths where headers are required
    private readonly Dictionary<string, string> _pathHeaderMap;

    public AddRequiredHeaderParameter(IOptions<BonusEngineOptions> bonusEngineOptions)
    {
        _bonusEngineOptions = bonusEngineOptions.Value;

        // Initialize and fill the directory in the constructor
        _pathHeaderMap = new Dictionary<string, string>
        {
            {
                "/bem/api/BonusEngine/bonus-engine/casino/game-providers",
                _bonusEngineOptions.AuthenticationHeaderValue
            },
            {
                "/bem/api/BonusEngine/bonus-engine/casino/games",
                _bonusEngineOptions.AuthenticationHeaderValue
            },
            {
                "/bem/api/BonusEngine/bonus-engine/sportsbook/sports",
                _bonusEngineOptions.AuthenticationHeaderValue
            },
            {
                "/bem/api/BonusEngine/bonus-engine/sportsbook/categories",
                _bonusEngineOptions.AuthenticationHeaderValue
            },
            {
                "/bem/api/BonusEngine/bonus-engine/sportsbook/championship",
                _bonusEngineOptions.AuthenticationHeaderValue
            },
            {
                "/bem/api/BonusEngine/bonus-engine/sportsbook/events",
                _bonusEngineOptions.AuthenticationHeaderValue
            }
        };
    }

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Parameters == null)
            operation.Parameters = new List<OpenApiParameter>();

        // Get the current API request path
        var requestPath = context.ApiDescription.RelativePath;

        // Check if the path is present in the directory
        if (_pathHeaderMap.ContainsKey("/" + requestPath)) // Adding "/" to match routing structure
        {
            var headerName = _pathHeaderMap["/" + requestPath];

            // Add the header to Swagger documentation
            operation.Parameters.Add(
                new OpenApiParameter
                {
                    Name = headerName,
                    In = ParameterLocation.Header,
                    Required = true, // Mark it as required
                    Schema = new OpenApiSchema { Type = "string" },
                    Description =
                        $"Required header for security; Crypt this Header Name as Value with your PrivateKey"
                }
            );
        }
    }
}
