using System.ComponentModel.DataAnnotations;

namespace Ecommerce510.Api.Validations
{
    public class MinMaxValidationAttribute : ValidationAttribute
    {
        private int minLength ;  
        private int maxLength ;  
        public MinMaxValidationAttribute(int minLength , int maxLength)
        {
            this.minLength = minLength ;
            this.maxLength = maxLength ;
        }
        public override string FormatErrorMessage(string name)
        {
            return $"the {name} must be between {minLength} and {maxLength}"; 
        }
        public override bool IsValid(object? value)
        {
            if (value is string name )
            {
                return name.Length > minLength && name.Length < maxLength; 
            }
            return false; 
        }
    }
}
