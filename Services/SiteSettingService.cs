using GiveAid.Data;
using GiveAid.Models;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Services
{
    public interface ISiteSettingService
    {
        Task<Dictionary<string, string>> GetSettingsByGroupAsync(string group);
        Task<string> GetValueAsync(string key, string fallback = "");
        Task UpsertSettingAsync(string key, string value, string group, string? label = null);
    }

    public class SiteSettingService : ISiteSettingService
    {
        private readonly ApplicationDbContext _context;

        public SiteSettingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string, string>> GetSettingsByGroupAsync(string group)
        {
            return await _context.SiteSettings
                .Where(s => s.SettingGroup == group)
                .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue);
        }

        public async Task<string> GetValueAsync(string key, string fallback = "")
        {
            var setting = await _context.SiteSettings.FirstOrDefaultAsync(s => s.SettingKey == key);
            return setting?.SettingValue ?? fallback;
        }

        public async Task UpsertSettingAsync(string key, string value, string group, string? label = null)
        {
            var existing = await _context.SiteSettings.FirstOrDefaultAsync(s => s.SettingKey == key);
            if (existing == null)
            {
                _context.SiteSettings.Add(new SiteSetting
                {
                    SettingKey = key,
                    SettingValue = value,
                    SettingGroup = group,
                    Label = label ?? key,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing.SettingValue = value;
                existing.UpdatedAt = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(label))
                {
                    existing.Label = label;
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
