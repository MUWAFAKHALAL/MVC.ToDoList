using System.ComponentModel.DataAnnotations;

namespace MVC.ToDoList.Models
{
    // API Model for JSON
     public class RegisterApiModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }

}