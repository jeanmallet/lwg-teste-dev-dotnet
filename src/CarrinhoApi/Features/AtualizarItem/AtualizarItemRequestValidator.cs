using FluentValidation;

namespace CarrinhoApi.Features.AtualizarItem;

public sealed class AtualizarItemRequestValidator : AbstractValidator<AtualizarItemRequest>
{
    public AtualizarItemRequestValidator()
    {
        RuleFor(x => x.Quantidade)
            .NotNull().WithMessage("quantidade é obrigatória.")
            .GreaterThanOrEqualTo(1).WithMessage("quantidade deve ser maior ou igual a 1.");
    }
}
