using Microsoft.EntityFrameworkCore;
using Place_App.Core.Domain;
using Place_App.Core.Interfaces;
using Place_App.Infrastructure.Data;

namespace Place_App.Infrastructure.Repositories;

public class SiteSettingsRepository : ISiteSettingsRepository
{
    private readonly ApplicationDbContext _context;

    public SiteSettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SiteSettings?> GetAsync()
    {
        return await _context.SiteSettings.FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(SiteSettings settings)
    {
        _context.SiteSettings.Update(settings);
        await _context.SaveChangesAsync();
    }
}

