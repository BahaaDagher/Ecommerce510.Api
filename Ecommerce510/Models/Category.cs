using Ecommerce510.Api.Validations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce510.Api.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        //[MinLength(2)]
        //[MaxLength(30)]
        //[MinMaxValidation(1,5)]
        public string Name { get; set; } = string.Empty;
        [MinLength(10)]
        public string? Description { get; set; }
        public bool Status { get; set; }
        

    }
}
