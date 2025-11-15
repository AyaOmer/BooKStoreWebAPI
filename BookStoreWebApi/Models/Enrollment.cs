using System.ComponentModel.DataAnnotations;

namespace BookStoreWebApi.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Active";
        public string PaymentStatus { get; set; } = "Pending";
        public DateTime? CompletionDate { get; set; }
        public float Progress { get; set; } = 0;
    }
}
