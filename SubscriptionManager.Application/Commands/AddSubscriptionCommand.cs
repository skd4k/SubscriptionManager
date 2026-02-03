using SubscriptionManager.Domain.Subscriptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionManager.Application.Commands
{
    public record AddSubscriptionCommand(
        string Name,
        decimal Price,
        BillingPeriod Period,
        DateTime StartDate
    );
}
