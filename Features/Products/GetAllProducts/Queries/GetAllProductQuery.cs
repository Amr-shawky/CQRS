using MediatR;
using CQRS.Features.Products.GetAllProducts.Dtos;
using CQRS.Features.Shared;

namespace CQRS.Features.Products.GetAllProducts.Queries
{
    public record GetAllProductQuery: IRequest<RequestResponse<List<GetAllProductDto>>>; 
}
