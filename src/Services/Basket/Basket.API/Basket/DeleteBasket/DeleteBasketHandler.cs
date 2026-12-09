namespace Basket.API.Basket.DeleteBasket;

public record DeleteBasketCommand(string UserName) : ICommand<DeleteBasketResult>;
public record DeleteBasketResult(bool IsDeleted);

public class DeleteBasketValidator : AbstractValidator<DeleteBasketCommand>
{
    public DeleteBasketValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("User name cannot be empty for deletion a shopping cart.");
    }
}

internal class DeleteBasketHandler(IBasketRepository repo) : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
{
    public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
    {
        // To do: Implement the logic to delete the shopping cart for the given user.
        var isDeleted = await repo.DeleteBasketAsync(command.UserName, cancellationToken);
        return new DeleteBasketResult(isDeleted);
    }
}
