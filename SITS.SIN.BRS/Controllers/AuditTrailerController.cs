using Microsoft.Extensions.Logging;
using Microsoft.Reporting.WebForms;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class AuditTrailerController : Controller
    {
        AuditTrailerControlLogic auditTrailerControlLogic = new AuditTrailerControlLogic();
        // GET: AuditTrailer
        //public ActionResult AuditTrailer()
        //{
        //    return View();
        //}

        public JsonResult ViewAuditTrailer(string fromdate, string todate)
        {
            return Json(auditTrailerControlLogic.ViewAuditTrailer(fromdate, todate), JsonRequestBehavior.AllowGet);
        }
        [AuthorizeUser(AccessLevel = "AuditTrailer")]
        public ActionResult AuditTrailer(AuditTrailerModel reportModel)
        {
            try
            {


                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {
                  
                    var result = auditTrailerControlLogic.ViewAuditTrailer(reportModel.fromDate, reportModel.toDate);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/AuditTrailer.rdlc");


                    ReportParameter[] param = new ReportParameter[3];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_AUDIT_TRAILER", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = auditTrailerControlLogic.ViewAuditTrailer(reportModel.fromDate, reportModel.toDate);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/AuditTrailer.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_AUDIT_TRAILER", result));
                    ViewBag.ReportViewer = reportViewer;
                }


                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "AuditTrailerController", "AuditTrailerRDLC");
                return View(reportModel);
            }
        }
    }
}