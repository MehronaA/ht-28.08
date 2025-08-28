using System;
using Domain.Entities;

namespace Infrastucture.IServices;

public interface IClientService
{
    List<Client> GetClients();
    int CreateClient(Client client);
    int UpdateClient(Client client);
    int DeleteClient(int id);
    Client GetClientByID(int id);
    Client ClientWithMaxBalance();
    long Count();
    decimal BalanceAvg();
}
