using System.ComponentModel.DataAnnotations;

namespace BazaKlientowMVC.Models
{
    public class Klient
    {
        public int Id { get; set; }

        [Display(Name = "Imię")]
        [Required(ErrorMessage = "Imię jest wymagane")]
        [StringLength(50)]
        public string Imie { get; set; } = string.Empty;

        [Display(Name = "Nazwisko")]
        [Required(ErrorMessage = "Nazwisko jest wymagane")]
        [StringLength(50)]
        public string Nazwisko { get; set; } = string.Empty;

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "E-mail jest wymagany")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Phone(ErrorMessage = "Podaj poprawny numer telefonu")]
        public string? Telefon { get; set; }

        [Display(Name = "Miasto")]
        [StringLength(100)]
        public string? Miasto { get; set; }
    }
}