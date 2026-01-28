using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.RegularExpressions;

namespace ExoFormulaire.Handlers
{
    public static class ModelStateExtensions
    {
        public static void RegularExpressionValidator(this ModelStateDictionary modelState, string key, object? value, string pattern, string errorMessage)
        {
            if(!Regex.IsMatch(value.ToString(), pattern))
            {
                modelState.AddModelError(key, errorMessage);
            }
        }

        public static void ContainsNumberValidator(this ModelStateDictionary modelState, string key, object? value, string errorMessage)
        {
            modelState.RegularExpressionValidator(key, value, "[0-9]", errorMessage);
        }

        public static void ContainsLowerCharacterValidator(this ModelStateDictionary modelState, string key, object? value, string errorMessage)
        {
            modelState.RegularExpressionValidator(key, value, "[a-z]", errorMessage);
        }

        public static void ContainsUpperCharacterValidator(this ModelStateDictionary modelState, string key, object? value, string errorMessage)
        {
            modelState.RegularExpressionValidator(key, value, "[A-Z]", errorMessage);
        }
        public static void ContainsSymbolCharacterValidator(this ModelStateDictionary modelState, string key, object? value, string errorMessage)
        {
            modelState.RegularExpressionValidator(key, value, @"[\-=+$#@µ%!<>]", errorMessage);
        }

        public static void AgeValidator(this ModelStateDictionary modelState, string key, object? value, int limitAge, string errorMessage)
        {
            if(value is not DateTime && value is not DateOnly)
            {
                modelState.AddModelError(key, "La valeur n'est pas une Date");
                return;
            }
            DateTime startDate;
            if(value is DateOnly date)
            {
                startDate = new DateTime(date, new TimeOnly(0));
            }
            else
            {
                startDate = (DateTime)value;
            }
            TimeSpan diff = DateTime.Now - startDate;
            int year = (int)(diff.TotalDays / 365.2425);
            if(year < limitAge)
            {
                modelState.AddModelError(key, errorMessage);
            }
        }
    }
}
