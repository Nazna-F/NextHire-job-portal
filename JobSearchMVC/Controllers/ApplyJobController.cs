using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class ApplyJobController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();

        public ActionResult SelectJob(int jid)
        {
            Session["jid"] = jid;
            return RedirectToAction("Apply_pageload");
        }

        public ActionResult Apply_pageload()
        {
            int jid = Convert.ToInt32(Session["jid"]);

            var job = dbobj.Jobs.Where(x => x.jid == jid).FirstOrDefault();
            var clsobj = new JobApplicationCls();

            if (job != null)
            {
                clsobj.jid = job.jid;
                clsobj.title = job.title;
                clsobj.description = job.description;
                clsobj.requirements = job.requirements;
                clsobj.experience = job.experience;
                clsobj.skills = job.skills;
                clsobj.salary = job.salary;
                clsobj.location = job.location;
                clsobj.lastdate = job.lastdate;
            }

            return View(clsobj);
        }

        public ActionResult Apply_Click(JobApplicationCls clsobj, HttpPostedFileBase file)
        {
            int candidateId = Convert.ToInt32(Session["uid"]);
            int jobId = Convert.ToInt32(Session["jid"]);

            if (file != null && file.ContentLength > 0)
            {
                string fname = Path.GetFileName(file.FileName);
                var s = Server.MapPath("~/Resumes");
                string pa = Path.Combine(s, fname);
                file.SaveAs(pa);

                var fullpath = Path.Combine("~\\Resumes", fname);
                clsobj.resume = fullpath;
            }

            dbobj.sp_insertapplication(candidateId, jobId, DateTime.Now, clsobj.resume, "Applied");
            clsobj.msg = "Application Submitted Successfully!";

            var job = dbobj.Jobs.Where(x => x.jid == jobId).FirstOrDefault();
            if (job != null)
            {
                clsobj.jid = job.jid;
                clsobj.title = job.title;
                clsobj.description = job.description;
                clsobj.requirements = job.requirements;
                clsobj.experience = job.experience;
                clsobj.skills = job.skills;
                clsobj.salary = job.salary;
                clsobj.location = job.location;
                clsobj.lastdate = job.lastdate;
            }

            return View("Apply_pageload", clsobj);
        }
    }
}