using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class UploadedStatusController : Controller
    {

        UploadedStatusCtrlLogic uploadedStatusCtrlLogic = new UploadedStatusCtrlLogic();
        // GET: UploadedStatus
        [AuthorizeUser(AccessLevel = "UploadedDocumentStatus")]
        public ActionResult UploadedStatus()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(uploadedStatusCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessUploadStatus(int bank,string type,string fromdate,string todate)
        {
            return Json(uploadedStatusCtrlLogic.ProcessUploadStatus(bank, type, fromdate, todate), JsonRequestBehavior.AllowGet);
        }
        
    }
}