using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BonusEngineMS.Application.Controllers.Filter;

public class EndpointVisibilityFilter : IDocumentFilter
{
    private readonly IConfiguration _configuration;

    public EndpointVisibilityFilter(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        return;
        #region Hide controller(s)

        // Retrieves the list of controllers to show
        var allowedServices = _configuration["VisibleControllers"]
            ?.Split(',')
            .ToList()
            .Select(x => x.ToLower());

        if (allowedServices is null || !allowedServices.Any())
            return;

        var apiDescriptions = context.ApiDescriptions;

        foreach (var apiDescription in apiDescriptions)
        {
            // Search for the controller name
            var endpointAttributes = apiDescription.ActionDescriptor.RouteValues["controller"];

            // Verify if the controller name is part of the controller(s) which need(s) to be shown
            if (allowedServices.Contains(endpointAttributes.ToLower()))
                continue;

            // Remove the controller
            swaggerDoc.Paths.Remove("/" + apiDescription.RelativePath);
        }

        #endregion
    }
}
