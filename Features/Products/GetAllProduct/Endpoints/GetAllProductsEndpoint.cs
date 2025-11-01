using CQRS.Features.Products.GetAllProduct.Queries;
using MediatR;

namespace CQRS.Features.Products.GetAllProduct.Endpoints
{
    public static class GetAllProductsEndpoint
    {
        public static void MapGetAllProductsEndpoint(this WebApplication app)
        {
            app.MapGet("/api/products", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllProductQuery());
                return Results.Ok(result);
            })
            .WithName("GetAllProducts")
            .WithTags("Products");
        }
    }
}
