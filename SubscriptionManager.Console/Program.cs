using SubscriptionManager.Application;
using SubscriptionManager.Domain;
using SubscriptionManager.Infrastructure.Repos;

namespace SubscriptionManager.ConsoleApp
{
    public class Program
    {
        public static void Main()
        {
            var repo = new FileSubscriptionRepository("subs.json");

            var service = new SubscriptionService(repo);

            var menu = new Menu(service);

            menu.Show();
        }
    }
}
