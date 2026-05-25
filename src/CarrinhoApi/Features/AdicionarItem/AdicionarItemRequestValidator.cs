using FluentValidation;

namespace CarrinhoApi.Features.AdicionarItem;

public sealed class AdicionarItemRequestValidator : AbstractValidator<AdicionarItemRequest>
{
    public AdicionarItemRequestValidator()
    {
        RuleFor(x => x.NomeProduto)
            .NotEmpty().WithMessage("nomeProduto é obrigatório.");

        RuleFor(x => x.Quantidade)
            .NotNull().WithMessage("quantidade é obrigatória.")
            .GreaterThanOrEqualTo(1).WithMessage("quantidade deve ser maior ou igual a 1.");

        RuleFor(x => x.PrecoUnitario)
            .NotNull().WithMessage("precoUnitario é obrigatório.")
            .GreaterThan(0).WithMessage("precoUnitario deve ser maior que zero.");
    }
}
