using SubscriptionManager.Application;
using SubscriptionManager.Application.Commands;
using SubscriptionManager.Domain.Subscriptions;
using System.Globalization;

namespace SubscriptionManager.ConsoleApp
{
    public class Menu
    {
        private readonly SubscriptionService _service;
        public Menu(SubscriptionService service)
        {
            _service = service;
        }

        public void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Subscription Manager ===");
                Console.WriteLine("1. Add Subscription");
                Console.WriteLine("2. List Subscriptions");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddSubscription();
                        break;
                    case "2":
                        ListSubscriptions();
                        break;
                    case "3":
                        exit = true;
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
        private void AddSubscription()
        {
            Console.Write("Enter subscription name: ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Enter price: ");
            var priceInput = Console.ReadLine() ?? "0";
            decimal price = decimal.TryParse(priceInput, out var p) ? p : 0;

            Console.WriteLine("Billing periods: 1. Monthly  2. Yearly");
            Console.Write("Choose billing period: ");
            var periodInput = Console.ReadLine();
            var billingPeriod = periodInput == "2" ? BillingPeriod.Yearly : BillingPeriod.Monthly;

            var command = new AddSubscriptionCommand(name, price, billingPeriod, DateTime.Now);
            _service.Add(command);

            Console.WriteLine($"Subscription '{name}' added successfully!");
        }

        private void ListSubscriptions()
        {
            var subscriptions = _service.GetAll();
            if (subscriptions.Count == 0)
            {
                Console.WriteLine("No subscriptions found.");
                return;
            }

            Console.WriteLine("\n--- Current subscriptions ---");
            var headers = new[] { "Id", "Name", "Price", "Period", "Next Charge" };

            int idWidth = Math.Max(headers[0].Length, subscriptions.Max(s => s.Id.ToString().Length));
            int nameWidth = Math.Max(headers[1].Length, subscriptions.Max(s => s.Name.Length));
            int priceWidth = Math.Max(headers[2].Length, subscriptions.Max(s => s.Price.ToString("C", new CultureInfo("ru-RU")).Length));
            int periodWidth = Math.Max(headers[3].Length, subscriptions.Max(s => s.BillingPeriod.ToString().Length));
            int nextWidth = Math.Max(headers[4].Length, subscriptions.Max(s => s.NextChargeDate.ToString("d").Length));

            Console.WriteLine($"{headers[0].PadRight(idWidth)} | {headers[1].PadRight(nameWidth)} | {headers[2].PadLeft(priceWidth)} | {headers[3].PadRight(periodWidth)} | {headers[4].PadRight(nextWidth)}");

            Console.WriteLine(new string('-', idWidth + nameWidth + priceWidth + periodWidth + nextWidth + 15));

            foreach (var s in subscriptions)
            {
                Console.WriteLine($"{s.Id.ToString().PadRight(idWidth)} | {s.Name.PadRight(nameWidth)} | {s.Price.ToString().PadLeft(priceWidth)} | {s.BillingPeriod.ToString().PadRight(periodWidth)} | {s.NextChargeDate:d}".PadRight(nextWidth));
            }
        }
    }
}
