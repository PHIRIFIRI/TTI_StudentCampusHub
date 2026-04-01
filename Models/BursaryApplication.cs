using System.ComponentModel.DataAnnotations;


namespace TTI_StudentCampusHub.Models
{
    using System.ComponentModel.DataAnnotations;


    ///This class will represent one bursary application submitted by a student.
    public class BursaryApplication
    {
        // Primary key — EF Core auto-increments this
        public int Id { get; set; }

        // Generated on submission, for example 'TTI-2026-AB12CD'
        public string ReferenceNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student number is required")]
        [StringLength(20)]
        public string StudentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "University is required")]
        public string University { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe your financial need")]
        [StringLength(1000, ErrorMessage = "Maximum 1000 characters")]
        public string FinancialNeedStatement { get; set; } = string.Empty;

        // Status values: "Pending", "Approved", "Rejected"
        public string Status { get; set; } = "Pending"; //Because when a student submits an application,
                                                        //it will be pending until it is reviewed by the admin.

        public DateTime SubmittedAt { get; set; } = DateTime.Now; // Set to current date/time when application is created
    }
}