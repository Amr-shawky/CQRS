using CQRS.Features.Products.Createproduct.Commands;
using CQRS.Features.Products.Createproduct.Dtos;
using CQRS.Features.Shared;
using MediatR;

namespace CQRS.Features.Products.Createproduct.Endpoints
{
    public static class CreateProductEndpoint
    {
        public static void MapCreateProductEndpoint(this WebApplication app)
        {
            app.MapPost("/api/product", async (IMediator mediator, CreateProductDto dto) =>
            {
                var result = await mediator.Send(new CreateProductCommand(dto));
                return EndpointResponse<bool>.SuccessResponse(
                    result.IsSuccess
                );
            })
            .WithName("CreateProduct")
            .WithTags("products");
        }
    }
}
