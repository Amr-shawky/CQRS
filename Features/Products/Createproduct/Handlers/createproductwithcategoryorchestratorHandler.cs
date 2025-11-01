using CQRS.Domain.Entities;
using CQRS.Domain.Interfaces;
using CQRS.Features.Categories.CreateCategory.Commands;
using CQRS.Features.Categories.CreateCategory.Dtos;
using CQRS.Features.Products.Createproduct.Commands;
using CQRS.Features.Products.Createproduct.Dtos;
using CQRS.Features.Products.Createproduct.Orchestrators;
using CQRS.Features.Shared;
using MediatR;

namespace CQRS.Features.Products.Createproduct.Handlers
{
    public class createproductwithcategoryorchestratorHandler : IRequestHandler<createproductwithcategoryorchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        private IBaseRepository<Category> _categoryRepository;
        public createproductwithcategoryorchestratorHandler(IMediator mediator , IBaseRepository<Category> categoryRepository)
        {
            _mediator = mediator;
            _categoryRepository = categoryRepository;
        }
        public async Task<RequestResponse<bool>> Handle(createproductwithcategoryorchestrator request, CancellationToken cancellationToken)
        {
            // step 1: create category
            var categorydto = new CreateCategoryDto { Name = request.dto.CategoryName };
            var categorycommand = await _mediator.Send(new CreateCategoryCommand(categorydto));

            var Categoryobj = _categoryRepository.GetAll().FirstOrDefault(c => c.Name == request.dto.CategoryName);
            int categoryId = Categoryobj.Id;

            // step 2: create product with the created category id
            var GetAllProductDto = new CreateProductDto
            {
                Name = request.dto.Name,
                Price = request.dto.Price,
                Stock = request.dto.Stock,
                CategoryId = categoryId
            };
            var productcommand = await _mediator.Send(new CreateProductCommand(GetAllProductDto));

            return RequestResponse<bool>.Success(
                true,
                "Product with category created successfully",
                "تم إنشاء المنتج مع الفئة بنجاح"
            );
        }
    }
}
