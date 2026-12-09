namespace Basket.API.Data;

public class CachedBasketRepository(IBasketRepository basketRepo, IDistributedCache cache) : IBasketRepository
{
    public async Task<ShoppingCart> GetBasketAsync(string userName, CancellationToken cancellationToken = default)
    {
        var cachedBasket = await cache.GetStringAsync(userName, cancellationToken);
        if(!String.IsNullOrEmpty(cachedBasket))
        {
            return JsonSerializer.Deserialize<ShoppingCart>(cachedBasket) ?? throw new BasketNotFoundException(userName);
        }

        var basket = await basketRepo.GetBasketAsync(userName, cancellationToken);
        await cache.SetStringAsync(userName, JsonSerializer.Serialize(basket), cancellationToken);
        return basket;
    }

    public async Task<ShoppingCart> StoreBasketAsync(ShoppingCart basket, CancellationToken cancellationToken = default)
    {
        var storedBasket = await basketRepo.StoreBasketAsync(basket, cancellationToken);
        await cache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(storedBasket), cancellationToken);
        return storedBasket;
    }

    public async Task<bool> DeleteBasketAsync(string userName, CancellationToken cancellationToken = default)
    {
        var deleted = await basketRepo.DeleteBasketAsync(userName, cancellationToken);
        if (deleted)
        {
            await cache.RemoveAsync(userName, cancellationToken);
        }
        return deleted;
    }
}
