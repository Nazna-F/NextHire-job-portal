using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class CandidateRegController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: CandidateReg
        public ActionResult Insert_Pageload()
        {
            return View();
        }
        public ActionResult Candidate_Click(CandidateRegCls clsobj,HttpPostedFileBase file)
        {
            if(ModelState.IsValid)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resumes");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\Resumes", fname);
                    clsobj.resume = fullpath;
                }
                var mid = dbobj.sp_maxiduser().FirstOrDefault();
                int id = Convert.ToInt32(mid);
                int user_id = 0;
                if(id==0)
                {
                    user_id = 1;
                }
                else
                {
                    user_id = id + 1;
                }
                dbobj.sp_CandidateReg(user_id,clsobj.name, clsobj.age, clsobj.phone, clsobj.email, clsobj.address, clsobj.experience, clsobj.skills, clsobj.qualification, clsobj.resume);
                dbobj.sp_UserReg(user_id, clsobj.username, clsobj.pass, "Candidate");
                clsobj.canmsg = "Successfully Inserted";
                return View("Insert_Pageload", clsobj);
                
            }
            else
            {
                return View("Insert_Pageload", clsobj);
            }
        }
    }
}