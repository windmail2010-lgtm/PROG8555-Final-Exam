using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingSystem.Domain.Data;
using BankingSystem.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Domain.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly BankingDbContext _context;

        public BankRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Account>> GetAllAccountsAsync()
        {
            return await _context.Accounts
                .Include(a => a.Customer)
                .ToListAsync();
        }

        public async Task<Account?> GetAccountByIdAsync(int accountId)
        {
            return await _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.AccountId == accountId);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
        {
            return await _context.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message, decimal NewBalance)> ProcessDepositAsync(int accountId, decimal amount, string description = "ATM Deposit")
        {
            if (amount <= 0)
                return (false, "Amount must be greater than zero", 0);

            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null)
                return (false, "Account not found", 0);

            account.Balance += amount;

            var transaction = new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                TransactionType = TransactionType.Deposit,
                TransactionDate = DateTime.Now,
                Description = description
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return (true, "Deposit successful", account.Balance);
        }

        public async Task<(bool Success, string Message, decimal NewBalance)> ProcessWithdrawalAsync(int accountId, decimal amount, string description = "ATM Withdrawal")
        {
            if (amount <= 0)
                return (false, "Amount must be greater than zero", 0);

            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null)
                return (false, "Account not found", 0);

            if (account.Balance < amount)
                return (false, "Insufficient funds", account.Balance);

            account.Balance -= amount;

            var transaction = new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                TransactionType = TransactionType.Withdrawal,
                TransactionDate = DateTime.Now,
                Description = description
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return (true, "Withdrawal successful", account.Balance);
        }
    }
}
