using System.ComponentModel.DataAnnotations;

namespace RevisaoProvaH1.Validations
{
    public class IdadeValidationsAttributte : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value is null)
            {
                return new ValidationResult("O campo Idade é obrigatório.");
            }
            int idade = (int)value;
            if(idade > 15)
            {
                return new ValidationResult("A idade maxima permitida é 15 anos.");
            }
            return ValidationResult.Success;
        }
    }
}
