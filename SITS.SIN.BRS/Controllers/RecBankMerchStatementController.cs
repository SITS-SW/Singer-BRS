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
namespace SITS.SIN.BRS.Controllers
{
    public class RecBankMerchStatementController : Controller
    {
        RecBankMerchStatementCtrlLogic recTnxBankMS = new RecBankMerchStatementCtrlLogic();
        // GET: RecBankMerchStatement
        [AuthorizeUser(AccessLevel = "RecBankMerchantStatement")]
        public ActionResult RecBankMerchStatement()
        {
            //var list = recTnxBankMS.listMatchUnmatch(1,Convert.ToDateTime("01-FEB-18"));
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(recTnxBankMS.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRecMatchUnmatchTransactions(int bankID,string RecFromDate,string RecToDate)
        {
            return Json(recTnxBankMS.GetRecMatchUnmatchTransactions(bankID,Convert.ToDateTime(RecFromDate), Convert.ToDateTime(RecToDate)), JsonRequestBehavior.AllowGet);
        }
        public JsonResult UpdateBankMerchantStatementMaching(int bankID, string RecFromDate, string RecToDate)
        {
            return Json(recTnxBankMS.UpdateBankMerchantStatementMaching(bankID, Convert.ToDateTime(RecFromDate), Convert.ToDateTime(RecToDate), User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsOngoingMerchantMatching(int bankID)
        {
            return Json(recTnxBankMS.IsOngoingMerchantMatching(bankID), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ManualUpdateTransactions(List<TransactionMatchUnmatch> listTnxUnmatch)
        {
            return Json(recTnxBankMS.ManualUpdateTransactions(listTnxUnmatch, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}