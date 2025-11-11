using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    // Model user untuk autentikasi sederhana
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        [MaxLength(50)]
        public string Role { get; set; } = "Admin";
    }
}
