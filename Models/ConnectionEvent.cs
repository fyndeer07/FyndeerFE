namespace Fyndeer.App.Models;

public enum ConnectionEventType
{
    PhoneClick,
    EmailClick,
    MessageFormSubmit,
}

public record ConnectionEvent(
    string ProfessionalId,
    ConnectionEventType EventType,
    DateTime OccurredAt
);
