using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearchMVC.Models
{
    public class JobApplicationCls
    {
            public int aid { get; set; }
            public int can_id { get; set; }
            public int jid { get; set; }
            public DateTime applieddate { get; set; }
            public string resume { get; set; }
            public string appstatus { get; set; }

            //job
            public string title { get; set; }
            public string description { get; set; }
            public string requirements { get; set; }
            public string experience { get; set; }
            public string skills { get; set; }
            public int? salary { get; set; }
            public string location { get; set; }
            public DateTime? lastdate { get; set; }

            public string msg { get; set; }
        }

    }