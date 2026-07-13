using System;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogicLayer.Models
{
    public class Tasks
    {
        [Key]
        public int TaskID { get; set; }

        [Required(ErrorMessage = "Task Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } // e.g., "Pending", "In Progress", "Completed"

        [Required(ErrorMessage = "Due Date is required")]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        public string Priority { get; set; } // e.g., "Low", "Medium", "High"

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
