namespace Fyndeer.App.Models;

public record Professional(
    string Id,
    string Slug,
    string FullName,
    string Title,
    string CategoryId,
    string CategoryName,
    int YearsOfExperience,
    string? LicenseNumber,
    List<string> Languages,
    string Phone,
    string Email,
    string? Website,
    string ServiceArea,
    string Bio,
    string? PhotoUrl,
    bool IsSponsored,
    bool IsVerified,
    double Rating,
    int ReviewCount,
    List<Review> Reviews
);
