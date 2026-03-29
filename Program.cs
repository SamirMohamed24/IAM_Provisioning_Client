using IAM.Provisioning.Client.Services;

namespace IAM.Provisioning.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiKey = "DIN_API_NYCKEL_HÄR";
            string baseUrl = "https://www.gross.nu/api/provision";

            var service = new ProvisioningService(baseUrl, apiKey);
            var users = await service.ReadUsersAsync("users.json");

            while (true)
            {
                Console.Clear();

                // visa antal aktiva
                var activeCount = users.Count(u => u.IsActive);
                Console.WriteLine($"Aktiva användare: {activeCount}");
                Console.WriteLine("-----------------------------");

                Console.WriteLine("Skriv ett namn (ex: Kalle Anka) eller 'exit':");

                string input = Console.ReadLine() ?? "";

                if (input.ToLower() == "exit")
                    break;

                var user = users.FirstOrDefault(u =>
                    $"{u.FirstName} {u.LastName}".ToLower() == input.ToLower());

                if (user == null)
                {
                    Console.WriteLine("Användare hittades inte.");
                }
                else
                {
                    Console.WriteLine(user.IsActive
                        ? "Användaren är AKTIV ✅"
                        : "Användaren är INAKTIV ❌");
                }

                Console.WriteLine("\nTryck på en tangent...");
                Console.ReadKey();
            }
        }
    }
}