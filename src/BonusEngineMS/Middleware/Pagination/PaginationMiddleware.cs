using BonusEngineMS.Middleware.Pagination.Attribute;

namespace BonusEngineMS.Middleware.Pagination;

public class PaginationMiddleware
{
    /// <inheritdoc/>
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint is not null)
        {
            var requiresPagination = endpoint.Metadata.GetMetadata<RequiresPaginationAttribute>();
            var request = context.Request;

            if (requiresPagination is not null)
            {
                if (!request.Query.ContainsKey("pageSize"))
                {
                    request.QueryString = QueryString.Create(request.Query).Add("pageSize", "10");
                }

                if (!request.Query.ContainsKey("pageNumber"))
                {
                    request.QueryString = QueryString.Create(request.Query).Add("pageNumber", "1");
                }

                if (!request.Query.ContainsKey("order"))
                {
                    request.QueryString = QueryString.Create(request.Query).Add("order", "desc");
                }
            }
        }

        await next(context);
    }
}
