using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class JobInsertController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: JobInsert
        public ActionResult Job_Pageload()
        {
            return View();
        }
        public ActionResult Job_Click(JobInsertCls clsobj)
        {
            if(ModelState.IsValid)
            {
                int uid = Convert.ToInt32(Session["uid"]);
                //var cid = dbobj.sp_companyId(uid).FirstOrDefault();
                dbobj.sp_jobinsert(uid, clsobj.title, clsobj.description, clsobj.salary, clsobj.experience, clsobj.skills, clsobj.requirements, clsobj.location, clsobj.lastdate);
                clsobj.jobmsg = "Job Added";
            }
            return View("Job_Pageload", clsobj);
        }
    }
}