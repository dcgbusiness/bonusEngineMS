using System.Collections;
using BonusEngineMS.Application.Shared;
using BonusEngineMS.Middleware.Pagination.Attribute;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BonusEngineMS.Application.Controllers.Filter;

public class PaginationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next
    )
    {
        var request = context.HttpContext.Request;

        var requiresPagination = context.ActionDescriptor.EndpointMetadata.Any(em =>
            em.GetType() == typeof(RequiresPaginationAttribute)
        );

        var resultContext = await next();

        if (requiresPagination && resultContext.Result is ObjectResult objectResult)
        {
            var valueType = objectResult.Value.GetType();
            if (
                valueType != null
                && valueType.IsGenericType
                && valueType.GetGenericTypeDefinition() == typeof(PaginationResponse<>)
            )
            {
                var totalItemsProperty = valueType.GetProperty(
                    nameof(PaginationResponse<object>.TotalNumberOfItems)
                );
                var totalPagesProperty = valueType.GetProperty(
                    nameof(PaginationResponse<object>.TotalNumberOfPages)
                );
                var enumerations = valueType.GetProperty("Enumerations");

                if (totalItemsProperty != null && totalPagesProperty != null)
                {
                    var totalItems = (int?)totalItemsProperty.GetValue(objectResult.Value);
                    var totalPages = (int?)totalPagesProperty.GetValue(objectResult.Value);

                    resultContext.HttpContext.Response.Headers.Add(
                        nameof(PaginationResponse<object>.TotalNumberOfItems),
                        totalItems is not null ? totalItems.ToString() : "0"
                    );
                    resultContext.HttpContext.Response.Headers.Add(
                        nameof(PaginationResponse<object>.TotalNumberOfPages),
                        totalPages is not null ? totalPages.ToString() : "0"
                    );
                }

                var items = (IEnumerable?)enumerations?.GetValue(objectResult.Value);
                resultContext.Result = new ObjectResult(items);
            }
        }
    }
}
