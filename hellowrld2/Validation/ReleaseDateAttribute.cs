using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace hellowrld2.Validation;

// наследуем его
public class ReleaseDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        // (год, месяц, день)
        DateTime fromTime = new DateTime(1000, 1, 1);

        if (value is DateTime yourTime)
        {
            if (yourTime >= fromTime && yourTime <= DateTime.UtcNow)
            {
                return ValidationResult.Success!;
            }
            else
            {
                //return false;
                return new ValidationResult("дата не в тех рамках");
            }
        }

        //return false;
        return new ValidationResult("дата не в том формате");
    }
}