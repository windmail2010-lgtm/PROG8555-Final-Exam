using System.Threading.Tasks;
using BankingSystem.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Mvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly IBankRepository _bankRepository;

        public AccountController(IBankRepository bankRepository)
        {
            _bankRepository = bankRepository;
        }

        public async Task<IActionResult> Index()
        {
            var accounts = await _bankRepository.GetAllAccountsAsync();
            return View(accounts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var account = await _bankRepository.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            return View(account);
        }
    }
}
