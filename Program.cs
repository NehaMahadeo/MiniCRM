using MiniCrm.Models;
using MiniCrm.Services;
using MiniCrm.Services.Interfaces;
using System.Text.RegularExpressions;

class Program
{
    private readonly ICustomerService customerService;
    private readonly IOpportunityService opportunityService;

    public Program(ICustomerService customerService, IOpportunityService opportunityService)
    {
        this.customerService = customerService;
        this.opportunityService = opportunityService;
    }

    static void Main()
    {
        var program = new Program(new CustomerService(), new OpportunityService());
        program.Run();
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("=== MINI CRM ===");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. List Customers");
            Console.WriteLine("3. Search Customer");
            Console.WriteLine("4. Delete Customer");
            Console.WriteLine("5. Add Opportunity");
            Console.WriteLine("6. List Opportunities for a Customer");
            Console.WriteLine("7. Change Opportunity Status");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");
            string input = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (input)
            {
                case "1": AddCustomer(); break;
                case "2": ListCustomers(); break;
                case "3": SearchCustomer(); break;
                case "4": DeleteCustomer(); break;
                case "5": AddOpportunity(); break;
                case "6": ListOpportunities(); break;
                case "7": ChangeOpportunityStatus(); break;
                case "0": return;
                default: Console.WriteLine("Invalid option!"); break;
            }
            Console.WriteLine();
        }
    }

    // CUSTOMER METHODS

    void AddCustomer()
    {
        string name = "";
        while (true)
        {
            Console.Write("Name: ");
            name = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
                Console.WriteLine("Name must be at least 3 characters. Try again.");
            else break;
        }

        string email = "";
        while (true)
        {
            Console.Write("Email: ");
            email = Console.ReadLine() ?? "";
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
                Console.WriteLine("Invalid email format. Try again.");
            else break;
        }

        string phone = "";
        while (true)
        {
            Console.Write("Phone: ");
            phone = Console.ReadLine() ?? "";
            if (!Regex.IsMatch(phone, @"^\d{9}$"))
                Console.WriteLine("Phone must be 9 digits. Try again.");
            else break;
        }

        var customer = new Customer { Name = name, Email = email, Phone = phone };
        try
        {
            customerService.AddCustomer(customer);
            Console.WriteLine($"Customer added successfully! ID: {customer.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    void ListCustomers()
    {
        var customers = customerService.ListAllCustomers();
        if (customers.Count == 0) { Console.WriteLine("No customers found."); return; }

        foreach (var c in customers)
        {
            int oppCount = opportunityService.ListAllOpportunitiesForCustomer(c.Id).Count;
            Console.WriteLine($"{c.Id} | {c.Name} | {c.Email} | Opportunities: {oppCount}");
        }
    }

    void SearchCustomer()
    {
        Console.Write("Search name or email: ");
        string query = Console.ReadLine() ?? "";
        var results = customerService.SearchCustomers(query);
        if (results.Count == 0) { Console.WriteLine("No matching customers."); return; }

        foreach (var c in results)
        {
            int oppCount = opportunityService.ListAllOpportunitiesForCustomer(c.Id).Count;
            Console.WriteLine($"{c.Id} | {c.Name} | {c.Email} | Opportunities: {oppCount}");
        }
    }

    void DeleteCustomer()
    {
        Console.Write("Enter Customer ID: ");
        string input = Console.ReadLine() ?? "";
        if (!Guid.TryParse(input, out Guid id)) { Console.WriteLine("Invalid GUID."); return; }

        bool deleted = customerService.DeleteCustomer(id);
        Console.WriteLine(deleted ? "Customer deleted." : "Customer not found.");
    }

    //    OPPORTUNITY METHODS

    void AddOpportunity()
    {
        Console.Write("Enter Customer ID OR Email: ");
        string input = Console.ReadLine() ?? "";

        Customer? customer = null;

        // Try find by GUID
        if (Guid.TryParse(input, out Guid customerId))
            customer = customerService.GetCustomerById(customerId);

        // Try find by email
        if (customer == null)
        {
            customer = customerService
                .SearchCustomers(input)
                .FirstOrDefault(c => c.Email.Equals(input, StringComparison.OrdinalIgnoreCase));
        }

        if (customer == null)
        {
            Console.WriteLine("❌ Customer not found.");
            return;
        }

        Console.WriteLine($"\nCustomer found: {customer.Name} ({customer.Email})");

        Console.WriteLine("\n--- Add New Opportunity ---");
        string title = "";
        while (true)
        {
         string[] allowedTitles = { "New", "InProgress", "Won", "Lost" };
            Console.WriteLine("\nChoose Opportunity Title from the list:");
            for (int i = 0; i < allowedTitles.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {allowedTitles[i]}");
            }
            Console.Write("Enter number: ");

            if (int.TryParse(Console.ReadLine(), out int choice) &&
                choice >= 1 && choice <= allowedTitles.Length)
            {
                title = allowedTitles[choice - 1];
                break;
            }
            Console.WriteLine("Invalid choice. Try again.");
        };

        decimal amount;
        while (true)
        {
            Console.Write("Amount: ");
            if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0) break;
            Console.WriteLine("Invalid amount. Enter a positive number.");
        }

        var opp = new Opportunity { CustomerId = customer.Id, Title = title, Amount = amount };
        opportunityService.AddOpportunity(opp);

        Console.WriteLine($"\n✔ Opportunity added for customer {customer.Name}! ID: {opp.Id}");
    }

    void ListOpportunities()
    {
        Console.Write("Enter Customer ID: ");
        string input = Console.ReadLine() ?? "";

        if (!Guid.TryParse(input, out Guid customerId) ||
            customerService.GetCustomerById(customerId) == null)
        {
            Console.WriteLine("Customer not found.");
            return;
        }

        var opps = opportunityService.ListAllOpportunitiesForCustomer(customerId);
        if (opps.Count == 0)
        {
            Console.WriteLine("No opportunities found."); return;
        }

        for (int i = 0; i < opps.Count; i++)
        {
            var o = opps[i];
            switch (o.Status)
            {
                case OpportunityStatus.New: Console.ForegroundColor = ConsoleColor.Yellow; break;
                case OpportunityStatus.InProgress: Console.ForegroundColor = ConsoleColor.Blue; break;
                case OpportunityStatus.Won: Console.ForegroundColor = ConsoleColor.Green; break;
                case OpportunityStatus.Lost: Console.ForegroundColor = ConsoleColor.Red; break;
            }

            Console.WriteLine($"{i + 1}. {o.Title} | {o.Amount} | {o.Status}");
            Console.ResetColor();
        }
    }

    void ChangeOpportunityStatus()
    {
        Console.Write("Enter Customer ID: ");
        string input = Console.ReadLine() ?? "";

        if (!Guid.TryParse(input, out Guid customerId) ||
            customerService.GetCustomerById(customerId) == null)
        {
            Console.WriteLine("Customer not found.");
            return;
        }

        var opps = opportunityService.ListAllOpportunitiesForCustomer(customerId);
        if (opps.Count == 0)
        {
            Console.WriteLine("No opportunities found.");
            return;
        }

        // Show opportunities
        Console.WriteLine("\nSelect an opportunity to change status:");
        for (int i = 0; i < opps.Count; i++)
        {
            var o = opps[i];
            Console.WriteLine($"{i + 1}. {o.Title} | {o.Amount} | {o.Status}");
        }

        int index;
        while (true)
        {
            Console.Write("Enter number: ");
            if (int.TryParse(Console.ReadLine(), out index) &&
                index >= 1 && index <= opps.Count)
            {
                index -= 1;
                break;
            }
            Console.WriteLine("Invalid choice. Try again.");
        }

        // Display available status
        var statuses = opportunityService.GetAvailableStatuses();
        Console.WriteLine("\nAvailable statuses:");
        for (int i = 0; i < statuses.Count; i++)
        {
            Console.WriteLine($"{i} = {statuses[i]}");
        }

        int statusIndex;
        while (true)
        {
            Console.Write("Enter status number: ");
            if (int.TryParse(Console.ReadLine(), out statusIndex) &&
                statusIndex >= 0 && statusIndex < statuses.Count)
            {
                break;
            }
            Console.WriteLine("Invalid status number.");
        }

        var opportunity = opps[index];
        opportunityService.ChangeOpportunityStatus(opportunity.Id, statuses[statusIndex]);

        Console.WriteLine($"✔ Status updated to {statuses[statusIndex]}.");
    }
}
