using System;
using Domain.Entities;
using Infrastucture.IServices;
using Npgsql;

namespace Infrastucture.Services;

public class ClientService : IClientService
{
    public List<Client> GetClients()
    {
        List<Client> clients = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = "select * from clients";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var selectedClient = new Client()
            {
                Id = (int)reader["id"],
                FullName = (string)reader["fullName"],
                BirthDate = (DateTime)reader["birthDate"],
                Email = (string)reader["email"],
                Phone = (string)reader["phone"],
                Address = (string)reader["address"],
                AccountNumber = (string)reader["accountNumber"],
                AccountType = (string)reader["accountType"],
                Balance = (decimal)reader["balance"],
                Branch = (string)reader["branch"],
                CreatedAt = (DateTime)reader["createdAt"],
                UpdatedAt = (DateTime)reader["updatedAt"]
            };
            clients.Add(selectedClient);
        }
        return clients;
    }
    public Client GetClientByID(int id)
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $"select * from clients where id ={id}";
        var byId = new NpgsqlCommand(cmd, connection);
        var reader = byId.ExecuteReader();
        reader.Read();
        var clientByID = new Client()
        {
            Id = (int)reader["id"],
            FullName = (string)reader["fullName"],
            BirthDate = (DateTime)reader["birthDate"],
            Email = (string)reader["email"],
            Phone = (string)reader["phone"],
            Address = (string)reader["address"],
            AccountNumber = (string)reader["accountNumber"],
            AccountType = (string)reader["accountType"],
            Balance = (decimal)reader["balance"],
            Branch = (string)reader["branch"],
            CreatedAt = (DateTime)reader["createdAt"],
            UpdatedAt = (DateTime)reader["updatedAt"]
        };
        return clientByID;
    }
    public int CreateClient(Client client)
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $"input into clients(fullName,birthDate,email,phone,address,accountNumber,accountType,balance,branch,createdAt,updatedAt) values('{client.FullName}','{client.BirthDate}','{client.Email}','{client.Phone}','{client.Address}','{client.AccountNumber}','{client.AccountType}',{client.Balance},'{client.Branch}','{client.CreatedAt}','{client.UpdatedAt}')";
        var create = new NpgsqlCommand(cmd, connection);
        var result = create.ExecuteNonQuery();
        return result;
    }
    public int UpdateClient(Client client)
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $"update clients set fullName='{client.FullName}', birthDate='{client.BirthDate}',email='{client.Email}',phone='{client.Phone}',address='{client.Address}',accountNumber='{client.AccountNumber}',accountType={client.AccountType},balance={client.Balance},branch='{client.Branch}',createdAt='{client.CreatedAt}', updatedAt='{client.UpdatedAt}' where id={client.Id}";
        var update = new NpgsqlCommand(cmd, connection);
        var result = update.ExecuteNonQuery();
        return result;
    }
    public int DeleteClient(int id)
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $"delete * from clients where id={id}";
        var delete = new NpgsqlCommand(cmd, connection);
        var result = delete.ExecuteNonQuery();
        return result;
    }
    public Client ClientWithMaxBalanceDTO()
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = "Select * from cliets order by balance desc limit 1";
        var maxBalance = new NpgsqlCommand(cmd, connection);
        var reader = maxBalance.ExecuteReader();
        reader.Read();
        var client = new Client()
        {
            Id = (int)reader["id"],
            FullName = (string)reader["fullName"],
            BirthDate = (DateTime)reader["birthDate"],
            Email = (string)reader["email"],
            Phone = (string)reader["phone"],
            Address = (string)reader["address"],
            AccountNumber = (string)reader["accountNumber"],
            AccountType = (string)reader["accountType"],
            Balance = (decimal)reader["balance"],
            Branch = (string)reader["branch"],
            CreatedAt = (DateTime)reader["createdAt"],
            UpdatedAt = (DateTime)reader["updatedAt"]
        };
        return client;
    }
    public long Count()
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = "select count() from clients";
        var count = new NpgsqlCommand(cmd, connection);
        var countOfClients = (long)count.ExecuteScalar()!;
        return countOfClients;
    }
    public decimal BalanceAvg()
    {
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = "select Avg(balance) from clients";
        var select = new NpgsqlCommand(cmd, connection);
        var avg = (long)select.ExecuteScalar()!;
        return avg;
    }
}


