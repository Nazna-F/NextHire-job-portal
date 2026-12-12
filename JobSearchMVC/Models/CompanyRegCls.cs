using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class CompanyRegCls
    {
        [Required(ErrorMessage ="Enter the Name")]
        public string cname { get; set; }
        [Required(ErrorMessage ="Enter the Website")]
        public string website { get; set; }
        [Required(ErrorMessage = "Enter email")]
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { get; set; }
        [Required(ErrorMessage ="Enter the Address")]
        public string address { get; set; }
        [Required(ErrorMessage ="Enter the Username")]
        public string username { get; set; }
        [Required(ErrorMessage = "Enter the Password")]
        public string pass { get; set; }
        [Compare("pass",ErrorMessage ="Password Mismatch")]
        public string cpassword { get; set; }
        public string commsg { get; set; }
    }
}