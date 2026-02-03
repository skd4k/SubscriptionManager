using SubscriptionManager.Application.Commands;
using SubscriptionManager.Domain.DTOs;
using SubscriptionManager.Domain.Interfaces;
using SubscriptionManager.Domain.Subscriptions;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SubscriptionManager.Application
{
    public class SubscriptionService
    {
        private readonly ISubscriptionRepository Subscriptions;
        public SubscriptionService(ISubscriptionRepository repo)
        {
            Subscriptions = repo;
        }

        public void Add(AddSubscriptionCommand cmd)
        {
            var subscription = Subscription.Create(cmd.Name, cmd.Price, cmd.Period, cmd.StartDate);
            Subscriptions.Add(subscription);
        }

        public IReadOnlyList<SubscriptionDto> GetAll()
        {
            return Subscriptions.GetAll()
            .Select(s => new SubscriptionDto(
                s.Id,
                s.Name,
                s.Price,
                s.BillingPeriod,
                s.NextChargeDate
            ))
            .ToList();
        }
    }
}
