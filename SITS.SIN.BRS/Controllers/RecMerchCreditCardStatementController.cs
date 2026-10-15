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
    public class RecMerchCreditCardStatementController : Controller
    {
        RecMerchantCreditCardStatementCtrlLogic recTnxMerchCC = new RecMerchantCreditCardStatementCtrlLogic();
        [AuthorizeUser(AccessLevel = "RecCreditCardMerchStatement")]
        // GET: RecMerchCreditCardStatement
        public ActionResult RecMerchCreditCardStatement()
        {
            return View();
        }

        public JsonResult GetBankMasterList()
        {
            return Json(recTnxMerchCC.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsOngoingMerchantMatching(int bankID)
        {
            return Json(recTnxMerchCC.IsOngoingMerchantMatching(bankID), JsonRequestBehavior.AllowGet);
        }
        public JsonResult UpdateMerchantCCTransactions(int bankID, string RecDate, string RecToDate)
        {
            return Json(recTnxMerchCC.UpdateMerchantCCTransactions(bankID, Convert.ToDateTime(RecDate), Convert.ToDateTime(RecToDate), User.UserId(),User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}