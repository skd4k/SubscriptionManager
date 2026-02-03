using SubscriptionManager.Domain.Subscriptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionManager.Domain.DTOs
{
    public record SubscriptionDto(
        Guid Id,
        string Name,
        decimal Price,
        BillingPeriod BillingPeriod,
        DateTime NextChargeDate
    );
}
