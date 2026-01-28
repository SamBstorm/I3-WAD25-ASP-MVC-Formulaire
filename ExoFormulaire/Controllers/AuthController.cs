using ExoFormulaire.Handlers;
using ExoFormulaire.Models.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ExoFormulaire.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterForm form)
        {
            try
            {
                PasswordValidators(form);
                ModelState.AgeValidator(nameof(form.BirthDate), form.BirthDate, 18, "Vous devez être majeur (minimum 18 ans)");
                if (!ModelState.IsValid) throw new InvalidOperationException("Le formulaire n'est pas valide.");
                //Envois des données en DB
                return RedirectToAction("Index","Home");
            }
            catch (Exception ex)
            {
                TempData["message"] = ex.Message;
                return View();
            }
        }

        private void PasswordValidators(RegisterForm form)
        {
            ModelState.ContainsNumberValidator(nameof(form.Password), form.Password, "Le mot de passe doit contenir au minimum un caractère numérique");
            ModelState.ContainsLowerCharacterValidator(nameof(form.Password), form.Password, "Le mot de passe doit contenir au minimum un caractère minuscule");
            ModelState.ContainsUpperCharacterValidator(nameof(form.Password), form.Password, "Le mot de passe doit contenir au minimum un caractère majuscule");
            ModelState.ContainsSymbolCharacterValidator(nameof(form.Password), form.Password, "Le mot de passe doit contenir au minimum un caractère suivant : -, =, +, $, #, @, µ, %, !, <, >");
        }
    }
}
