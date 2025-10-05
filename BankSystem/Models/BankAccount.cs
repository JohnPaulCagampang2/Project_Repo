//BANK ACCOUNT CS NI!

using System.ComponentModel.DataAnnotations;

namespace BankSystem.Models
{
    public class BankAccount
    {
        [Key]
        public string AccountNo { get; set; }  // Auto-generated, no [Required]

        [Required]
        public string Name { get; set; }

        public int Balance { get; set; }

        [Required]
        public string AccountType { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
