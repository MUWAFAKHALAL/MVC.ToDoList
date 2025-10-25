using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MVC.ToDoList.Models
{
    public class Task
    {
        public int Id { get; set; }

        [Required] 
        public string Description { get; set; } = string.Empty;

        public string? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public DateTime? DueDate { get; set; }

        public string StatusId { get; set; } = "open";

        [ForeignKey("StatusId")]
        public Status? Status { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public bool Overdue => StatusId == "open" && DueDate.HasValue && DueDate < DateTime.Today;
    }
}