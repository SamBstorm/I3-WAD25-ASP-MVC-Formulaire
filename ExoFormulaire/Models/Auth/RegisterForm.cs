using System.ComponentModel.DataAnnotations;

namespace ExoFormulaire.Models.Auth
{
    public class RegisterForm
    {
        [Required(ErrorMessage = "L'adresse e-mail est obligatoire")]
        [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide")]
        [MaxLength(320, ErrorMessage = "L'adresse e-mail est trop longue")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Le mot de passe doit être composé de 8 à 64 caractères")]
        public string Password { get; set; }
        
        [Required(ErrorMessage = "La confirmation du mot de passe est obligatoire")]
        [Compare(nameof(Password), ErrorMessage = "La confirmation ne correspond pas au mot de passe actuel")]
        public string ConfirmPassword { get; set; }
        
        [Required(ErrorMessage = "Le nom de famille est obligatoire")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "Le nom de famille doit être composé de 2 à 32 caractères")]
        public string LastName { get; set; }
        
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(32, MinimumLength = 2, ErrorMessage = "Le prénom doit être composé de 2 à 32 caractères")]
        public string FirstName { get; set; }
        
        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        public DateOnly BirthDate { get; set; }
    }
}
