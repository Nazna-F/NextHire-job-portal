using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class CandidateRegCls
    {
        [Required(ErrorMessage = "Enter Name")]
        public string name {get; set;}
        [Range(18,50,ErrorMessage ="Enter the Age")]
        public int age { get; set; }
        [Required(ErrorMessage = "Enter the phone")]

        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid number")]
        public string phone { get; set; }
        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { get; set; }
        [Required(ErrorMessage = "Enter Address")]
        public string address { get; set; }
        [Required(ErrorMessage = "Enter Experience")]
        public string experience { get; set; }
        [Required(ErrorMessage = "Enter Skills")]
        public string skills { get; set; }
        [Required(ErrorMessage = "Enter qualification")]
        public string qualification { get; set; }
      
        public string resume { get; set; }
        [Required(ErrorMessage = "Enter username")]
        public string username { get; set; }

        [Required(ErrorMessage = "Enter password")]
        public string pass { get; set; }

        [Compare("pass", ErrorMessage = "Password mismatch")]
        public string cpassword { get; set; }

        public string canmsg { get; set; }

    }
}