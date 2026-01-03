using System;
using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using BaseAppSettings.Utility;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Data.Repository
{
    public interface IConfigRepository
    {
        IQueryable<ConfigurationSetting> GetList();
        Task Update(ConfigurationSetting config);
        IQueryable<ConfigurationSetting> GetByName(string name);
        string GetString(ConfigurationSettingName configurationSettingName);
        int GetInt(ConfigurationSettingName configurationSettingName);
        decimal GetDecimal(ConfigurationSettingName configurationSettingName);
        bool GetBool(ConfigurationSettingName configurationSettingName);
        DateTime GetLastModifiedTimestamp();
        bool HasChanged(DateTime lastCheckedTimestamp);
    }
    public class ConfigRepository : IConfigRepository
    {
        private readonly AppDbContext _appDbContext;

        public ConfigRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public IQueryable<ConfigurationSetting> GetList()
        {
            var data = _appDbContext.ConfigurationSettings;
            IQueryable<ConfigurationSetting> dataList = data;
            return dataList;
        }

        public async Task Update(ConfigurationSetting config)
        {
            _appDbContext.ConfigurationSettings.Update(config);
            await _appDbContext.SaveChangesAsync();
        }

        public IQueryable<ConfigurationSetting> GetByName(string name)
        {
            return _appDbContext.ConfigurationSettings.AsNoTracking().Where(x => x.Name == name);
        }
        public string GetString(ConfigurationSettingName configurationSettingName)
        {
            var r = GetByName(configurationSettingName.ToString()).FirstOrDefault();
            return r == null ? string.Empty : r.Value;
        }
        public int GetInt(ConfigurationSettingName configurationSettingName)
        {
            int i = 0;
            var r = GetByName(configurationSettingName.ToString()).FirstOrDefault();
            if (r == null) { return i; }
            int.TryParse(r.Value, out i);
            return i;
        }
        public Decimal GetDecimal(ConfigurationSettingName configurationSettingName)
        {
            decimal i = 0;
            var r = GetByName(configurationSettingName.ToString()).FirstOrDefault();
            if (r == null) { return i; }
            decimal.TryParse(r.Value, out i);
            return i;
        }
        public bool GetBool(ConfigurationSettingName configurationSettingName)
        {
            bool i = true;
            var r = GetByName(configurationSettingName.ToString()).FirstOrDefault();
            if (r == null) { return i; }
            bool.TryParse(r.Value, out i);
            return i;
        }
        //public int GetInt(ConfigurationSettingName configurationSettingName)
        //{
        //    var i = 0;
        //    var r = GetByName(configurationSettingName.ToString()).FirstOrDefault();
        //    if (r == null) { return i; }
        //    int.TryParse(r.Value, out i);
        //    return i;
        //}


        public DateTime GetLastModifiedTimestamp()
        {
            var settingsToUpdate = _appDbContext.ConfigurationSettings.Where(c => c.ModifiedDate == null).ToList();

            foreach (var setting in settingsToUpdate)
            {
                setting.ModifiedDate = DateTime.Now;
            }

            _appDbContext.SaveChanges();

            var lastModifiedTimestamp = _appDbContext.ConfigurationSettings
                .OrderByDescending(c => c.ModifiedDate)
                .Select(c => c.ModifiedDate)
                .FirstOrDefault();
            if(lastModifiedTimestamp != null)
            {
                return (DateTime)lastModifiedTimestamp;
            }
            return DateTime.UtcNow;
        }

        public bool HasChanged(DateTime lastCheckedTimestamp)
        {
            var hasChanged = _appDbContext.ConfigurationSettings
                .Any(c => c.ModifiedDate > lastCheckedTimestamp);

            return hasChanged;
        }
    }
}
