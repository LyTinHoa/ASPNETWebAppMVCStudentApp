using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Reporting.WebForms;
using System.Web;
using System.Web.Mvc;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    public class ReportController : Controller
    {
        private SchoolDBEntities db = new SchoolDBEntities();

        // 1. Show the page with the Course dropdown
        public ActionResult Index()
        {
            // Gets list of courses for the dropdown
            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "Title");
            return View();
        }

        // 2. This handles the "Download PDF" button click
        [HttpPost]
        public ActionResult GenerateReport(int CourseID)
        {
            LocalReport lr = new LocalReport();
            string path = System.IO.Path.Combine(Server.MapPath("~/Reports"), "StudentReport.rdlc");
            lr.ReportPath = path;

            // Use LINQ to get the data the report needs
            var data = (from s in db.Students
                        join e in db.Enrollments on s.StudentID equals e.StudentID
                        where e.CourseID == CourseID
                        select new
                        {
                            StudentID = s.StudentID,
                            FirstName = s.FirstName,
                            LastName = s.LastName,
                            Grade = e.Grade
                        }).ToList();

            // "StudentDataSet" must match the Name you gave your dataset in the RDLC!
            ReportDataSource rd = new ReportDataSource("StudentDataSet", data);
            lr.DataSources.Add(rd);

            // Boilerplate code to render as a PDF file
            string reportType = "PDF";
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>";
            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;

            renderedBytes = lr.Render(reportType, deviceInfo, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            return File(renderedBytes, mimeType);
        }
    }
}
