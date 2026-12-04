namespace Catalog.Api.Products.GetProductsById;

public record GetProductsByIdResponse(Product Product);
public class GetProductsByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{productId:guid}", async (Guid productId, ISender sender) =>
        {
            var query = new GetProductByIdQuery(productId);
            var result = await sender.Send(query);
            var response = result.Adapt<GetProductsByIdResponse>();
            return Results.Ok(response);
        }).WithName("GetProductById")
          .Produces<GetProductsByIdResponse>(StatusCodes.Status200OK)
          .ProducesProblem(StatusCodes.Status400BadRequest)
          .WithSummary("Get Product By Id")
          .WithDescription("Retrieves a product from the catalog by its unique identifier.");
    }
}
