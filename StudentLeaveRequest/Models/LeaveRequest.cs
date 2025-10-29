using System;
using System.ComponentModel.DataAnnotations;

namespace StudentLeaveRequest.Models
{
    public class LeaveRequest
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";
        public DateTime AppliedOn { get; set; } = DateTime.Now;
    }
}
