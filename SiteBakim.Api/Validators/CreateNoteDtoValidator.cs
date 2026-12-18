using FluentValidation;
using SiteBakim.Api.Dtos;

namespace SiteBakim.Api.Validators;

public class CreateNoteDtoValidator : AbstractValidator<CreateNoteDto>
{
    public CreateNoteDtoValidator()
    {
        RuleFor(x => x.Message)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Mesaj boş bırakılamaz.")
            .MinimumLength(2).WithMessage("Mesaj en az 2 karakter olmalıdır.")
            .MaximumLength(2000).WithMessage("Mesaj en fazla 2000 karakter olabilir.");
    }
}
