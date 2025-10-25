using System.ComponentModel.DataAnnotations;

namespace MVC.ToDoList.Models
{
    // API Model for JSON
    public class LoginApiModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}