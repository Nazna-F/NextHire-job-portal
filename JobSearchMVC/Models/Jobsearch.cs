using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class Jobsearch
    {
        public List<Jobsearch> selectjob { get; set; }
        public string cname { get; set; }

        public int jid { get; set; }
        public int? cid { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public int? salary { get; set; }
        public string experience { get; set; }
        public string skills { get; set; }
        public string requirements { get; set; }
        public string location { get; set; }
        public DateTime? lastdate { get; set; }
    }
}