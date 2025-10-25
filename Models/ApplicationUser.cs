using Microsoft.AspNetCore.Identity;

namespace MVC.ToDoList.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string? FullName { get; set; }

        public List<Task> Tasks { get; set; } = new List<Task>();
    }
}