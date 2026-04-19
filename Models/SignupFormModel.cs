using System.ComponentModel.DataAnnotations;

namespace Fyndeer.App.Models;

public class SignupFormModel
{
    [Required(ErrorMessage = "Full name is required.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Professional title is required.")]
    public string ProfessionalTitle { get; set; } = "";

    [Required(ErrorMessage = "Category is required.")]
    public string CategoryId { get; set; } = "";

    [Required(ErrorMessage = "Years of experience is required.")]
    [Range(0, 60, ErrorMessage = "Enter a valid number between 0 and 60.")]
    public int? YearsOfExperience { get; set; }

    [Required(ErrorMessage = "License or certification number is required.")]
    public string LicenseNumber { get; set; } = "";

    public List<string> Languages { get; set; } = [];

    [Required(ErrorMessage = "Phone number is required.")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    public string? Website { get; set; }

    [Required(ErrorMessage = "Service area is required.")]
    public string ServiceArea { get; set; } = "";

    public bool IsAcceptingClients { get; set; } = true;
    public bool AvailableForConsultations { get; set; } = true;
    public bool IsVirtualAvailable { get; set; }
    public bool WeekendAvailability { get; set; }

    [Required(ErrorMessage = "Bio is required.")]
    public string Bio { get; set; } = "";

    public string? ProfilePhotoUrl { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must confirm your information is accurate.")]
    public bool ConfirmedAccurate { get; set; }
}
