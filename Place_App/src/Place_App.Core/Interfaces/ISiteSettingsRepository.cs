using Place_App.Core.Domain;

namespace Place_App.Core.Interfaces;

public interface ISiteSettingsRepository
{
    Task<SiteSettings?> GetAsync();
    Task UpdateAsync(SiteSettings settings);
}

