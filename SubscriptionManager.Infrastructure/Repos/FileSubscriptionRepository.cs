using SubscriptionManager.Domain.Interfaces;
using SubscriptionManager.Domain.Subscriptions;
using System.Text.Json;

namespace SubscriptionManager.Infrastructure.Repos
{
    public class FileSubscriptionRepository : ISubscriptionRepository
    {
        private readonly string _filePath;
        private readonly List<Subscription> _cache;

        public FileSubscriptionRepository(string filePath)
        {
            _filePath = filePath;

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }

            _cache = JsonSerializer.Deserialize<List<Subscription>>(File.ReadAllText(_filePath)) ?? new List<Subscription>();
        }

        private void SaveToFile()
        {
            var json = JsonSerializer.Serialize(_cache, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        public void Add(Subscription subscription)
        {
            _cache.Add(subscription);
            SaveToFile();
        }

        Subscription? ISubscriptionRepository.GetById(Guid id)
        {
            return _cache.FirstOrDefault(s => s.Id == id);
        }

        IReadOnlyList<Subscription> ISubscriptionRepository.GetAll()
        {
            return _cache.AsReadOnly();
        }

        void ISubscriptionRepository.Update(Subscription subscription)
        {
            var index = _cache.FindIndex(s => s.Id == subscription.Id);
            if (index >= 0)
            {
                _cache[index] = subscription;
                SaveToFile();
            }
        }
    }
}
