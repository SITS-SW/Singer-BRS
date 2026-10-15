using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class CashBookSyncController : Controller
    {
        CashBookSyncCtrlLogic cashBookSyncCtrlLogic = new CashBookSyncCtrlLogic();
        // GET: CashBookSync
        [AuthorizeUser(AccessLevel = "CashBookSync")]
        public ActionResult CashBookSync()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(cashBookSyncCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult GetActiveRslPeriodList()
        {
            return Json(cashBookSyncCtrlLogic.GetActiveRslPeriodList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessCashBookSync(DateTime FromDate, DateTime ToDate, string GLACC_No,   int RslPeriodID, int BankId, string Note)
        {

            return Json(cashBookSyncCtrlLogic.ProcessCashBookSync(FromDate, ToDate, GLACC_No, DateTime.Now, RslPeriodID, BankId, User.UserId(), User.Department(), Note), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSyncSummery(DateTime StartDate, int bankId)
        {
            return Json(cashBookSyncCtrlLogic.GetSyncSummery(StartDate,bankId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RslPeriodChange( int RSLId)
        {
            return Json(cashBookSyncCtrlLogic.RslPeriodChange(RSLId), JsonRequestBehavior.AllowGet);
        }

    }
}