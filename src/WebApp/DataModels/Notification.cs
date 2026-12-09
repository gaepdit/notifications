using JetBrains.Annotations;
using System.ComponentModel.DataAnnotations;

namespace WebApp.DataModels;

// API classes
[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record Notification
{
    [UsedImplicitly]
    private Notification() { } // Used by ORM.

    public Notification(Guid id) => Id = id;

    public Guid Id { get; }

    [StringLength(4000)]
    public required string Message { get; init; }

    public DateTime DisplayStart { get; init; }
    public DateTime DisplayEnd { get; init; }
    public bool Active { get; set; } = true;

    public void Deactivate() => Active = false;

    public static Notification Create(CreateNotificationDto resource) =>
        new(Guid.NewGuid())
        {
            Message = resource.Message!,
            DisplayStart = resource.DisplayStart!.Value,
            DisplayEnd = resource.DisplayEnd!.Value,
        };
}
