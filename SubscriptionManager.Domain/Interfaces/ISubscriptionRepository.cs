using SubscriptionManager.Domain.Subscriptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionManager.Domain.Interfaces
{
    public interface ISubscriptionRepository
    {
        void Add(Subscription subscription);
        Subscription? GetById(Guid id);
        IReadOnlyList<Subscription> GetAll();
        void Update(Subscription subscription);
    }
}
