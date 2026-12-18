using FluentValidation;
using SiteBakim.Api.Dtos;

namespace SiteBakim.Api.Validators;

public class CreateMaintenanceDtoValidator : AbstractValidator<CreateMaintenanceDto>
{
    private static readonly string[] AllowedAreaTypes = ["DaireIci", "OrtakAlan"];
    private static readonly string[] AllowedCategories = ["Elektrik", "SuTesisati", "Asansor", "Isitma", "Genel"];
    private static readonly string[] AllowedUrgencies = ["Normal", "Acil"];

    public CreateMaintenanceDtoValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Arıza başlığı boş bırakılamaz.")
            .MinimumLength(5).WithMessage("Arıza başlığı en az 5 karakter olmalıdır.")
            .MaximumLength(150).WithMessage("Arıza başlığı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Arıza açıklaması zorunludur.")
            .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.")
            .MaximumLength(1500).WithMessage("Açıklama en fazla 1500 karakter olabilir.");

        RuleFor(x => x.BlockName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Blok adı zorunludur (örn. A Blok).")
            .MaximumLength(20).WithMessage("Blok adı en fazla 20 karakter olabilir.");

        RuleFor(x => x.AreaType)
            .Must(a => AllowedAreaTypes.Contains(a))
            .WithMessage("Alan türü yalnızca 'DaireIci' veya 'OrtakAlan' olabilir.");

        RuleFor(x => x.Category)
            .Must(c => AllowedCategories.Contains(c))
            .WithMessage("Geçersiz kategori. İzin verilenler: Elektrik, SuTesisati, Asansor, Isitma, Genel.");

        RuleFor(x => x.Urgency)
            .Must(u => AllowedUrgencies.Contains(u))
            .WithMessage("Aciliyet yalnızca 'Normal' veya 'Acil' olabilir.");

        // Özgün kural: Daire içi arızalarda 1-200 arası daire numarası zorunludur
        When(x => x.AreaType == "DaireIci", () =>
        {
            RuleFor(x => x.ApartmentNo)
                .InclusiveBetween(1, 200)
                .WithMessage("Daire içi arızalarda daire numarası 1 ile 200 arasında olmalıdır.");
        });
    }
}
