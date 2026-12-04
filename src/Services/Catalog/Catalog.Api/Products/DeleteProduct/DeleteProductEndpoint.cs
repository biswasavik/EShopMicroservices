namespace Catalog.Api.Products.DeleteProduct;

public record DeleteProductResponse(bool Success);

public class DeleteProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/products/{ProductId:guid}", async (Guid ProductId, ISender sender) =>
        {
            var command = new DeleteProductCommand(ProductId);
            var result = await sender.Send(command);
            var response = result.Adapt<DeleteProductResponse>();
            return Results.Ok(response);
        }).WithName("DeleteProduct")
          .Produces<DeleteProductResponse>(StatusCodes.Status200OK)
          .ProducesProblem(StatusCodes.Status400BadRequest)
          .WithSummary("Delete Product")
          .WithDescription("Deletes an existing product from the catalog.");
    }
}
