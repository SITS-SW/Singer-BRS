using SITS.SIN.BRS.BL.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using static SITS.SIN.BRS.BL.Controller.RecMerchantCCMatchingCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class RecMerchCreditCardMatchingController : Controller
    {
        RecMerchantCCMatchingCtrlLogic recTnxMerchCCMatching = new RecMerchantCCMatchingCtrlLogic();
        [AuthorizeUser(AccessLevel = "RecCreditCardMerchStatementMatching")]
        // GET: RecMerchCreditCardMatching
        public ActionResult RecMerchCreditCardMatching()
        {
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(recTnxMerchCCMatching.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRecMatchUnmatchTransactions(int bankID, string RecFromDate, string RecToDate, string MatchStatus)
        {
            var ResTrans = Json(recTnxMerchCCMatching.GetRecMatchUnmatchTransactions(bankID, Convert.ToDateTime(RecFromDate), Convert.ToDateTime(RecToDate), Convert.ToInt32(MatchStatus),User.UserId()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ManualUpdateTransactions(int bankID,List<MerchantCCTnxMatchUnmatch> listTnxUnmatch)
        {
            return Json(recTnxMerchCCMatching.ManualUpdateTransactions(bankID,listTnxUnmatch, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsOngoingMerchantMatching(int bankID)
        {
            return Json(recTnxMerchCCMatching.IsOngoingMerchantMatching(bankID), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSuggestedTransList(string DocumentNo,int BankMasterID, int Index, int MCCID)
        {
            var ResTrans = Json(recTnxMerchCCMatching.GetSuggestedTransList(DocumentNo, BankMasterID, Index, MCCID), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ClearReservation()
        {
            return Json(recTnxMerchCCMatching.ClearReservation(User.UserId()), JsonRequestBehavior.AllowGet);
        }
    }
}