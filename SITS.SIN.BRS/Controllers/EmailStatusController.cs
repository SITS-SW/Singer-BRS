using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using static SITS.SIN.BRS.BL.Controller.EmailStatusUpdateCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class EmailStatusController : Controller
    {
        EmailStatusUpdateCtrlLogic TnxEmail = new EmailStatusUpdateCtrlLogic();
        // GET: EmailStatus
        [AuthorizeUser(AccessLevel = "EmailStatus")]
        public ActionResult EmailStatus()
        {
            return View();
        }

        public JsonResult GetTransactionsForEmailUpdate()
        {
            return Json(TnxEmail.GetEmailStatusUpdate(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateEmailStatus(List<TransactionEmailEntity> listTnxEmail)
        {
            return Json(TnxEmail.UpdateEmailStatus(listTnxEmail, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

    }
}