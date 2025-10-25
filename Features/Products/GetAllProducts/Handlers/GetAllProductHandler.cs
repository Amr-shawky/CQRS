using CQRS.Domain.Entities;
using CQRS.Domain.Interfaces;
using CQRS.Features.Products.GetAllProducts.Dtos;
using CQRS.Features.Products.GetAllProducts.Queries;
using CQRS.Features.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Features.Products.GetAllProducts.Handlers
{
    public record GetAllProductHandler : IRequestHandler<GetAllProductQuery, RequestResponse<List<GetAllProductDto>>>
    {
        private readonly IBaseRepository<Product> _productRepository;
        public GetAllProductHandler(IBaseRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<RequestResponse<List<GetAllProductDto>>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            var products = _productRepository.GetAll();
            var productDtos =await products.Select(p => new GetAllProductDto
            {
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId
            }).ToListAsync();
            if (productDtos == null || !productDtos.Any())
            {
                return RequestResponse<List<GetAllProductDto>>.Fail(
                    "No products found",
                    "لم يتم العثور على منتجات"
                );
            }
            return RequestResponse<List<GetAllProductDto>>.Success(
                productDtos,
                "Products retrieved successfully",
                "تم استرجاع المنتجات بنجاح"
            );
        }
    }

}
