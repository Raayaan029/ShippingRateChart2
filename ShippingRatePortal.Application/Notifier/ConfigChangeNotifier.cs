using ShippingRatePortal.Data.Repository;
using ShippingRatePortal.Data.Repository;

namespace ShippingRatePortal.Application.Notifier
{
    public class ConfigChangeNotifier
    {

        public event EventHandler ConfigChanged;
        private readonly IConfigRepository _configRepository;
        public ConfigChangeNotifier(IConfigRepository configRepository)
        {
            _configRepository = configRepository;
        }
        protected virtual void OnConfigChanged(EventArgs e)
        {
            ConfigChanged?.Invoke(this, e);
        }

        public void MonitorDatabaseChanges()
        {
            var lastModifiedTimestamp = _configRepository.GetLastModifiedTimestamp();
            if (_configRepository.HasChanged(lastModifiedTimestamp))
            {
                OnConfigChanged(EventArgs.Empty);
            }
        }
    }
}