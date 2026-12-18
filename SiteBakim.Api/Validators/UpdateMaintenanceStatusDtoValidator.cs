using FluentValidation;
using SiteBakim.Api.Dtos;

namespace SiteBakim.Api.Validators;

public class UpdateMaintenanceStatusDtoValidator : AbstractValidator<UpdateMaintenanceStatusDto>
{
    private static readonly string[] AllowedStatuses = ["Beklemede", "Inceleniyor", "Cozuldu", "IptalEdildi"];

    public UpdateMaintenanceStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Geçersiz durum! İzin verilenler: Beklemede, Inceleniyor, Cozuldu, IptalEdildi.");
    }
}
