using FluentValidation;
using JetBrains.Annotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApp.DataModels;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record CreateNotificationDto
{
    [StringLength(4000)]
    public string? Message { get; init; }

    [DisplayName("Start Date/Time")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:s}", ApplyFormatInEditMode = true)]
    public DateTime? DisplayStart { get; init; }

    [DisplayName("End Date/Time")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:s}", ApplyFormatInEditMode = true)]
    public DateTime? DisplayEnd { get; init; }
}

public class CreateNotificationValidator : AbstractValidator<CreateNotificationDto>
{
    public CreateNotificationValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("The message is required.")
            .MaximumLength(4000).WithMessage("Message cannot be longer than 4000 characters.");
        RuleFor(x => x.DisplayStart)
            .NotNull().WithMessage("The start date/time is required.");
        RuleFor(x => x.DisplayEnd)
            .GreaterThan(x => x.DisplayStart)
            .WithMessage("The end date/time must be after start date/time.");
        RuleFor(x => x.DisplayEnd)
            .NotNull().WithMessage("The end date/time is required.")
            .GreaterThan(DateTime.Now)
            .WithMessage("The end date/time must be in the future.");
    }
}
