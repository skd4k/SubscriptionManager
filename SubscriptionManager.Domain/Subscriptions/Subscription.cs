using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SubscriptionManager.Domain.Subscriptions
{
    public class Subscription
    {
        public Guid Id { get; }
        public string Name { get; }
        public decimal Price { get; }
        public BillingPeriod BillingPeriod { get; }
        public DateTime StartDate { get; }
        public DateTime NextChargeDate { get; private set; }
        public bool IsActive { get; private set; }

        private Subscription(Guid id, string name, decimal price, BillingPeriod billingPeriod, DateTime startDate)
        {
            Id = id;
            Name = name;
            Price = price;
            BillingPeriod = billingPeriod;
            StartDate = startDate;
            IsActive = true;
            NextChargeDate = CalculateNextChargeDate(startDate, billingPeriod);
        }

        [JsonConstructor]
        public Subscription(Guid id, string name, decimal price, BillingPeriod billingPeriod, DateTime startDate, DateTime nextChargeDate, bool isActive)
        {
            Id = id;
            Name = name;
            Price = price;
            BillingPeriod = billingPeriod;
            StartDate = startDate;
            NextChargeDate = nextChargeDate;
            IsActive = isActive;
        }

        public static Subscription Create(string name, decimal price, BillingPeriod billingPeriod, DateTime startDate)
        {
            return new Subscription(
                Guid.NewGuid(),
                name,
                price,
                billingPeriod,
                startDate
            );
        }

        public void MoveToNextBillingCycle()
        {
            NextChargeDate = CalculateNextChargeDate(NextChargeDate, BillingPeriod);
        }
        
        public void Deactivate() => IsActive = false;

        private static DateTime CalculateNextChargeDate(DateTime date, BillingPeriod billingPeriod)
        {
            return billingPeriod switch
            {
                BillingPeriod.Monthly => date.AddMonths(1),
                BillingPeriod.Yearly => date.AddYears(1),
                _ => throw new ArgumentOutOfRangeException(nameof(billingPeriod)),
            };
        }
    }

}
