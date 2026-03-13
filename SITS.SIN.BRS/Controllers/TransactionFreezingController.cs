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
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.Controllers
{
    public class TransactionFreezingController : Controller
    {
        TransactionFreezingCtrlLogic TnxFreezing = new TransactionFreezingCtrlLogic();
        // GET: TransactionFreezing
        [AuthorizeUser(AccessLevel = "TransactionFreezing")]
        public ActionResult TransactionFreezing()
        {
            return View();
        }
        public JsonResult GetBankMasterList(string department)
        {
            return Json(TnxFreezing.GetBankMasterList(department), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPaymentModeList()
        {
            return Json(TnxFreezing.GetPaymentMode(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRolesList()
        {
            return Json(TnxFreezing.GetRoles(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRSLPeriod()
        {
            return Json(TnxFreezing.GetActiveRslPeriodList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateTransactionFreezing(int bankID,int paymentMode,int rslPeriodID, string department)
        {
            return Json(TnxFreezing.UpdateTransactionFreezing(bankID,paymentMode, rslPeriodID, department,User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult UpdateTransactionFreezingFinance(int bankID, int paymentMode, DateTime? FreezeDate, string department)
        {
            return Json(TnxFreezing.UpdateTransactionFreezingFinance(bankID, paymentMode, FreezeDate, department, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ValidateTransactionFreezing(int bankID, int paymentMode, int rslPeriodID, string department)
        {
            return Json(TnxFreezing.ValidateFreezingByRSLPeriod(bankID, paymentMode, rslPeriodID, department, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}