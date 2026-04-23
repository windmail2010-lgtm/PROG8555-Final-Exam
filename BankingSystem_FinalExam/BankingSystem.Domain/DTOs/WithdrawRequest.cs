using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.DTOs
{
    public class WithdrawRequest
    {
        [Required]
        public int AccountId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
    }
}
