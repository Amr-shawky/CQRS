using CQRS.Features.Products.GetAllProducts.Dtos;
using CQRS.Features.Products.GetAllProducts.Queries;
using CQRS.Features.Shared;
using MediatR;

namespace CQRS.Features.Products.GetAllProducts.Endpoints
{
    public static class GetAllEndpoint
    {
        public static void MapGetAllEndpoint(this WebApplication app)
        {
            app.MapGet("/api/product", async (IMediator mediator) =>
            {

                var result = await mediator.Send(new GetAllProductQuery());
                var ProductDtos = result.Data;
                return EndpointResponse<List<GetAllProductDto>>.SuccessResponse(
                    ProductDtos,
                    "operation completed Successfully",
                    "العمليه تمت بنجاح");
            })
            .WithName("GetAllproduct")
            .WithTags("products");
        }
    }
}