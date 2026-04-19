using Fyndeer.App.Models;

namespace Fyndeer.App.Services;

public interface IDataService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Professional>> GetProfessionalsAsync(SearchQuery? query = null);
    Task<Professional?> GetProfessionalBySlugAsync(string slug);
    Task<List<Professional>> GetSponsoredProfessionalsAsync(string? categoryId = null);
    Task<List<Professional>> GetRelatedProfessionalsAsync(string categoryId, string excludeId, int count = 2);
    Task LogConnectionEventAsync(ConnectionEvent connectionEvent);
    Task<bool> SubmitSignupFormAsync(SignupFormModel form);
}
