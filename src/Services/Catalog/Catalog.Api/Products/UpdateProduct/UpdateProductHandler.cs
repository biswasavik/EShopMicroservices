using Catalog.Api.Exceptions;
using Catalog.Api.Products.GetProducts;

namespace Catalog.Api.Products.UpdateProduct;

public record UpdateProductCommand(Guid id, string name, decimal price, List<string> category, string description, string imageFile) : ICommand<UpdateProductResult>;
public record UpdateProductResult(bool IsUpdated);

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.id).NotEmpty().NotEqual(Guid.Empty).WithMessage("Product ID is required and should be valid.");
        RuleFor(x => x.name).NotEmpty().WithMessage("Product name is required.").Length(5, 25).WithMessage("Product name must be between 5 and 25 characters.");
        RuleFor(x => x.category).NotEmpty().WithMessage("At least one category is required.");
        RuleFor(x => x.description).NotEmpty().WithMessage("Product description is required.").Length(5, 100).WithMessage("Product description must be between 5 and 100 characters.");
        RuleFor(x => x.imageFile).NotEmpty().WithMessage("Image file path is required.");
        RuleFor(x => x.price).GreaterThan(0).WithMessage("Price must be greater than zero.");
    }
}
internal class UpdateProductHandler(IDocumentSession session) : ICommandHandler<UpdateProductCommand, UpdateProductResult>
{
    public async Task<UpdateProductResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await session.Query<Product>().FirstOrDefaultAsync(p => p.Id == request.id);
        if(product == null)
        {
            throw new ProductNotFoundException(request.id);
        }
        
        product.Name = request.name;
        product.Price = request.price;
        product.Category = request.category;
        product.Description = request.description;
        product.ImageFile = request.imageFile;

        session.Update(product);
        await session.SaveChangesAsync(cancellationToken);
        return new UpdateProductResult(true);
    }
}
