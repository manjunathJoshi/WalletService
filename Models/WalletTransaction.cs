using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WalletService.Models { 
    public enum TransactionType
    {
        Credit,
        Debit
    }

    [Index(nameof(UserId), nameof(Id), IsUnique = false)]
    public class WalletTransaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ClosingBalance { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [MaxLength(100)] // Good practice to limit string length for DB indexing
        public string ReferenceId { get; set; }

        public long UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}