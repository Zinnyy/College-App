using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace College_App.Models
{
    public class StudentDto
    {
        [ValidateNever]
        public int Id { get; set; }
        //[Required(ErrorMessage = "Student Name is required")]
        //[StringLength(30)]
        public string StudentName { get; set; } = string.Empty;
        //[EmailAddress(ErrorMessage = "Please enter valid Email Address")]
        public string Email { get; set; } = string.Empty;


        public string Address { get; set; } = string.Empty;
        public int? DepartmentId { get; set; }
       
        


       // public string Password { get; set; }
        //[Compare(nameof(Password))]
        //public string ConfirmPassword { get; set; }
        //[Validators.DateCheck ]
        //public DateTime AdmissionDate { get; set; }
    }
}
