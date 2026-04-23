using System.Collections.Generic;
using System.Threading.Tasks;
using BankingSystem.Domain.Models;

namespace BankingSystem.Domain.Repositories
{
    public interface IBankRepository
    {
        Task<IEnumerable<Account>> GetAllAccountsAsync();
        Task<Account?> GetAccountByIdAsync(int accountId);
        Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId);
        Task<(bool Success, string Message, decimal NewBalance)> ProcessDepositAsync(int accountId, decimal amount, string description = "ATM Deposit");
        Task<(bool Success, string Message, decimal NewBalance)> ProcessWithdrawalAsync(int accountId, decimal amount, string description = "ATM Withdrawal");
    }
}
