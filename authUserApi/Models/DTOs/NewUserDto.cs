using System.ComponentModel.DataAnnotations;

namespace authUserApi.Models.DTOs
{
    public class NewUserDto
    {
        [Required(ErrorMessage = "A név megadása kötelező")]
        [MaxLength(30, ErrorMessage = "A név legfeljebb 30 karakter lehet")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Az email megadása kötelező")]
        [EmailAddress(ErrorMessage = "Hibás email formátum")]
        [MaxLength(40, ErrorMessage = "Az email legfeljebb 40 karakter lehet")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "A jelszó megadása kötelező")]
        [MinLength(8, ErrorMessage = "A jelszó legalább 8 karakter legyen")]
        public string? Password { get; set; }

        [Compare(nameof(Password), ErrorMessage = "A két jelszó nem egyezik")]
        public string? PasswordAgain { get; set; }

        [Range(40, 45, ErrorMessage = "A méret 40 és 45 között lehet")]
        public int? ShoeSize { get; set; }
    }
}
