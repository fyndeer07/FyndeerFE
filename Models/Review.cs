namespace Fyndeer.App.Models;

public record Review(
    string Id,
    string ProfessionalId,
    string ReviewerName,
    bool IsVerified,
    double Rating,
    string Comment,
    DateTime CreatedAt
);
