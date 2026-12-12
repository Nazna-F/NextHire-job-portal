using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearchMVC.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace JobSearchMVC.Controllers
{
    public class JobsearchController : Controller
    {
        // GET: Jobsearch
        JobSearchMVCEntities dbobj = new JobSearchMVCEntities();
        // GET: JobView
        public ActionResult jobviewpageload()
        {
            return View(GetJobList());
        }
        private Jobsearch GetJobList()
        {
            var joblists = new Jobsearch();
            joblists.selectjob = new List<Jobsearch>();
            var job = dbobj.Jobs.ToList();
            foreach (var j in job)
            {
                var jobobj = new Jobsearch();

                jobobj.jid = j.jid;
                jobobj.cid = j.cid;
                jobobj.title = j.title;
                jobobj.description = j.description;
                jobobj.salary = j.salary;
                jobobj.experience = j.experience;
                jobobj.skills = j.skills;
                jobobj.requirements = j.requirements;
                jobobj.location = j.location;
                jobobj.lastdate = j.lastdate;

                joblists.selectjob.Add(jobobj);
            }
            return joblists;
        }
        public ActionResult searchjobclick(Jobsearch clsobj)
        {
            {
                string qry = "";
                if (!string.IsNullOrWhiteSpace(clsobj.experience))
                {
                    qry += " and experience like '%" + clsobj.experience + "%'";
                }
                if (!string.IsNullOrWhiteSpace(clsobj.skills))
                {
                    qry += " and skills like '%" + clsobj.skills + "%'";
                }
                if (!string.IsNullOrWhiteSpace(clsobj.location))
                {
                    qry += " and location like '%" + clsobj.location + "%'";
                }
                if (clsobj.salary.HasValue)
                {
                    qry += " and salary >= " + clsobj.salary.Value;
                }
                return View("jobviewpageload", getdata(clsobj, qry));

            }
        }

        private Jobsearch getdata(Jobsearch clsobj, string qry)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["JobCon"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SPJobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new Jobsearch();
                joblist.selectjob = new List<Jobsearch>();
                while (dr.Read())
                {
                    var jobcls = new Jobsearch();
                    jobcls.jid = Convert.ToInt32(dr["jid"].ToString());
                    jobcls.cid = Convert.ToInt32(dr["cid"].ToString());
                    jobcls.title = dr["title"].ToString();
                    jobcls.description = dr["description"].ToString();
                    jobcls.salary = Convert.ToInt32(dr["salary"].ToString());
                    jobcls.experience = dr["experience"].ToString();
                    jobcls.skills = dr["skills"].ToString();
                    jobcls.requirements = dr["requirements"].ToString();
                    jobcls.location = dr["location"].ToString();
                    jobcls.lastdate = Convert.ToDateTime(dr["lastdate"].ToString());

                    joblist.selectjob.Add(jobcls);
                }
                con.Close();
                return joblist;
            }
        }
        }

    }

