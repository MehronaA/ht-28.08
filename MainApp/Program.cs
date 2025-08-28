using Domain.Entities;
using Infrastucture.Services;

var clientService = new ClientService();
var clientList = clientService.GetClients();
Console.WriteLine("ID\tFullName\t BirthDate\tEmail\tPhone\tAddress\tAccount Number\t Account Type\tBalance\tBranch\tCreated at\t Updated at");
foreach (var client in clientList)
{
    Console.WriteLine($"{client.Id}\t {client.FullName}\t{client.BirthDate}\t{client.Email}\t{client.Address}\t{client.AccountNumber}\t{client.AccountType}\t{client.Balance}\t{client.Branch}\t{client.CreatedAt}\t{client.UpdatedAt}");
}

var newclient = new Client()
{
    FullName = "Мунира Саидова",
    BirthDate = new DateTime(1987, 9, 23),
    Email = "munira.saidova@example.com",
    Phone = "+992900000002",
    Address = "г. Худжанд",
    AccountNumber = "ACC10002",
    AccountType = "Текущий",
    Balance = 1530.40m,
    Branch = "Худжанд-2",
    CreatedAt = null,
    UpdatedAt = DateTime.Now
};
var created = clientService.CreateClient(newclient);
if (created > 0) Console.WriteLine("Client created");
else Console.WriteLine("Something goes wrong");









