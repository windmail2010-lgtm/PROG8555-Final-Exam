using BankingSystem.Domain.DTOs;
using BankingSystem.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace BankingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/atm")]
    public class AtmController : ControllerBase
    {
        private readonly IBankRepository _bankRepository;

        public AtmController(IBankRepository bankRepository)
        {
            _bankRepository = bankRepository;
        }

        [HttpGet("balance/{accountId}")]
        public async Task<IActionResult> GetBalance(int accountId)
        {
            var account = await _bankRepository.GetAccountByIdAsync(accountId);
            if (account == null)
            {
                return NotFound(new { error = "Account not found" });
            }

            var response = new BalanceResponse
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance
            };

            return Ok(response);
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest request)
        {
            // The ApiController attribute handles model validation and returns 400 automatically if binding fails
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.Amount <= 0)
                return BadRequest(new { error = "Amount must be greater than zero" });

            var account = await _bankRepository.GetAccountByIdAsync(request.AccountId);
            if (account == null)
            {
                return NotFound(new { error = "Account not found" });
            }

            if (account.Balance < request.Amount)
            {
                return BadRequest(new { error = "Insufficient funds", currentBalance = account.Balance });
            }

            var result = await _bankRepository.ProcessWithdrawalAsync(request.AccountId, request.Amount, "ATM Withdrawal");

            if (result.Success)
            {
                return Ok(new { message = "Withdrawal successful", newBalance = result.NewBalance });
            }

            return BadRequest(new { error = result.Message });
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.Amount <= 0)
                return BadRequest(new { error = "Amount must be greater than zero" });

            var account = await _bankRepository.GetAccountByIdAsync(request.AccountId);
            if (account == null)
            {
                return NotFound(new { error = "Account not found" });
            }

            var result = await _bankRepository.ProcessDepositAsync(request.AccountId, request.Amount, "ATM Deposit");

            if (result.Success)
            {
                return Ok(new { message = "Deposit successful", newBalance = result.NewBalance });
            }

            return BadRequest(new { error = result.Message });
        }

        [HttpGet("transactions/{accountId}")]
        public async Task<IActionResult> GetTransactions(int accountId)
        {
            var account = await _bankRepository.GetAccountByIdAsync(accountId);
            if (account == null)
            {
                return NotFound(new { error = "Account not found" });
            }

            var transactions = await _bankRepository.GetTransactionsByAccountIdAsync(accountId);
            
            var response = transactions.Select(t => new TransactionResponse
            {
                TransactionId = t.TransactionId,
                Amount = t.Amount,
                TransactionType = t.TransactionType.ToString(),
                TransactionDate = t.TransactionDate,
                Description = t.Description ?? string.Empty
            });

            return Ok(response);
        }
    }
}
