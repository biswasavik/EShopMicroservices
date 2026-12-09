using Basket.API.Data;

namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string userName) : IQuery<GetBasketResult>;
public record GetBasketResult(ShoppingCart Cart);

internal class GetBasketHandler(IBasketRepository repo) : IQueryHandler<GetBasketQuery, GetBasketResult>
{
    public async Task<GetBasketResult> Handle(GetBasketQuery query, CancellationToken cancellationToken)
    {
        // To do: Implement the logic to retrieve the shopping cart for the given user.
        var basket = await repo.GetBasketAsync(query.userName, cancellationToken);
        return new GetBasketResult(basket);
    }
}
