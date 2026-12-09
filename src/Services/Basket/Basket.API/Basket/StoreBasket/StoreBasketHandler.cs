using FluentValidation;

namespace Basket.API.Basket.StoreBasket;

public record StoreBasketCommand(ShoppingCart Cart) : ICommand<StoreBasketResult>;
public record StoreBasketResult(string userName);

public class StoreBasketValidation: AbstractValidator<StoreBasketCommand>
{
    public StoreBasketValidation()
    {
        RuleFor(x => x.Cart).NotNull().WithMessage("Shopping cart cannot be null.");
        RuleFor(x => x.Cart.UserName).NotEmpty().WithMessage("User name cannot be empty.");
        RuleFor(x => x.Cart.Items).NotEmpty().WithMessage("Shopping cart must contain at least one item.");
    }
}

internal class StoreBasketHandler(IBasketRepository repo) : ICommandHandler<StoreBasketCommand, StoreBasketResult>
{
    public async Task<StoreBasketResult> Handle(StoreBasketCommand command, CancellationToken cancellationToken)
    {
        // To do: Implement the logic to store the shopping cart for the given user.
        var basket = await repo.StoreBasketAsync(command.Cart, cancellationToken);
        return new StoreBasketResult(basket.UserName);
    }
}
