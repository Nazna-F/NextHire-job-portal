using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;

namespace JobSearchMVC.Controllers
{
    public class CompanyRegController : Controller
    {
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: CompanyReg
        public ActionResult Insert_Pageload()
        {
            return View();
        }
        public ActionResult Company_Click(CompanyRegCls clsobj)
        {
            if(ModelState.IsValid)
            {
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
                dbobj.sp_CompanyReg(user_id,clsobj.cname,clsobj.website, clsobj.email, clsobj.address);
                dbobj.sp_UserReg(user_id, clsobj.username, clsobj.pass, "Company");
                clsobj.commsg = "Successfully Inserted";
                return View("Insert_Pageload", clsobj);

            }
            else
            {
                return View("Insert_Pageload", clsobj);
            }
        }

    }
}