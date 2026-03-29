using IAM.Provisioning.Client.Services;

namespace IAM.Provisioning.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                string apiKey = "a66c06fa-0c6d-442e-bf7f-fa0b9e3454e8";
                string baseUrl = "https://www.gross.nu/api/provision";

                var service = new ProvisioningService(baseUrl, apiKey);
                var users = await service.ReadUsersAsync("users.json");

                Console.Clear();

                var activeCount = users.Count(u => u.IsActive);
                Console.WriteLine($"Aktiva användare: {activeCount}");
                Console.WriteLine("-----------------------------");

                await service.ProcessAdvancedAsync("users.json");

                Console.WriteLine("\nTryck på en tangent för att fortsätta till användarsökning...");
                Console.ReadKey();

                while (true)
                {
                    Console.Clear();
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
            catch (Exception ex)
            {
                Console.WriteLine("Ett fel uppstod:");
                Console.WriteLine(ex.Message);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner exception:");
                    Console.WriteLine(ex.InnerException.Message);
                }
            }
        }
    }
}