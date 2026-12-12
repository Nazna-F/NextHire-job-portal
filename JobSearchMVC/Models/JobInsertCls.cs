using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class JobInsertCls
    {
        [Required(ErrorMessage ="Enter the title")]
        public string title { get; set; }
        [Required(ErrorMessage = "Enter the description")]
        public string description { get; set; }
        [Required(ErrorMessage = "Enter the salary")]
        public int salary { get; set; }
        [Required(ErrorMessage = "Enter the experience")]
        public string experience { get; set; }
        [Required(ErrorMessage = "Enter the skills")]
        public string skills { get; set; }
        [Required(ErrorMessage = "Enter the requirements")]
        public string requirements { get; set; }
        [Required(ErrorMessage = "Enter the location")]
        public string location { get; set; }
        [Required(ErrorMessage = "Enter the lastdate")]
        public DateTime lastdate { get; set; }
        public string jobmsg { get; set; }


    }
}