using System.Threading.Tasks;
using BankingSystem.Domain.DTOs;
using BankingSystem.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Mvc.Controllers
{
    public class TransactionController : Controller
    {
        private readonly IBankRepository _bankRepository;

        public TransactionController(IBankRepository bankRepository)
        {
            _bankRepository = bankRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Deposit(int accountId)
        {
            var account = await _bankRepository.GetAccountByIdAsync(accountId);
            if (account == null)
                return NotFound();

            ViewBag.Balance = account.Balance;
            ViewBag.AccountNumber = account.AccountNumber;
            
            var model = new DepositRequest { AccountId = accountId };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Deposit(DepositRequest request)
        {
            if (!ModelState.IsValid)
            {
                var account = await _bankRepository.GetAccountByIdAsync(request.AccountId);
                if (account != null)
                {
                    ViewBag.Balance = account.Balance;
                    ViewBag.AccountNumber = account.AccountNumber;
                }
                return View(request);
            }

            var result = await _bankRepository.ProcessDepositAsync(request.AccountId, request.Amount, "Web Deposit");

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Details", "Account", new { id = request.AccountId });
            }

            ModelState.AddModelError("", result.Message);
            var accountRefresh = await _bankRepository.GetAccountByIdAsync(request.AccountId);
            if (accountRefresh != null)
            {
                ViewBag.Balance = accountRefresh.Balance;
                ViewBag.AccountNumber = accountRefresh.AccountNumber;
            }
            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> Withdraw(int accountId)
        {
            var account = await _bankRepository.GetAccountByIdAsync(accountId);
            if (account == null)
                return NotFound();

            ViewBag.Balance = account.Balance;
            ViewBag.AccountNumber = account.AccountNumber;

            var model = new WithdrawRequest { AccountId = accountId };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Withdraw(WithdrawRequest request)
        {
            if (!ModelState.IsValid)
            {
                var account = await _bankRepository.GetAccountByIdAsync(request.AccountId);
                if (account != null)
                {
                    ViewBag.Balance = account.Balance;
                    ViewBag.AccountNumber = account.AccountNumber;
                }
                return View(request);
            }

            var result = await _bankRepository.ProcessWithdrawalAsync(request.AccountId, request.Amount, "Web Withdrawal");

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Details", "Account", new { id = request.AccountId });
            }

            TempData["ErrorMessage"] = result.Message;
            ModelState.AddModelError("", result.Message);
            var accountRefresh = await _bankRepository.GetAccountByIdAsync(request.AccountId);
            if (accountRefresh != null)
            {
                ViewBag.Balance = accountRefresh.Balance;
                ViewBag.AccountNumber = accountRefresh.AccountNumber;
            }
            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> History(int accountId)
        {
            var account = await _bankRepository.GetAccountByIdAsync(accountId);
            if (account == null)
                return NotFound();

            ViewBag.AccountNumber = account.AccountNumber;
            var transactions = await _bankRepository.GetTransactionsByAccountIdAsync(accountId);
            
            // Calculate running balance
            var currentBalance = account.Balance;
            var historyList = new System.Collections.Generic.List<dynamic>();
            
            foreach (var t in transactions) // Orders are descending by date
            {
                historyList.Add(new
                {
                    t.TransactionDate,
                    t.TransactionType,
                    t.Amount,
                    t.Description,
                    BalanceAfter = currentBalance
                });

                if (t.TransactionType == BankingSystem.Domain.Models.TransactionType.Deposit)
                    currentBalance -= t.Amount;
                else
                    currentBalance += t.Amount;
            }

            return View(historyList);
        }
    }
}
