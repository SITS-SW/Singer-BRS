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
using static SITS.SIN.BRS.BL.Controller.RecBankMerchantMatchingCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class RecBankMerchMatchingController : Controller
    {
        RecBankMerchantMatchingCtrlLogic recTnxBankMS = new RecBankMerchantMatchingCtrlLogic();
        // GET: RecBankMerchMatching
        [AuthorizeUser(AccessLevel = "RecBankMerchantMatching")]
        public ActionResult RecBankMerchMatching()
        {
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(recTnxBankMS.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetRecMatchUnmatchTransactions(int bankID, string RecFromDate, string RecToDate,string MatchStatus)
        {
            var ResTrans = Json(recTnxBankMS.GetRecMatchUnmatchTransactions(bankID, Convert.ToDateTime(RecFromDate), Convert.ToDateTime(RecToDate),Convert.ToInt32(MatchStatus)), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult IsOngoingMerchantMatching(int bankID)
        {
            return Json(recTnxBankMS.IsOngoingMerchantMatching(bankID), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ManualUpdateTransactions(int bankID,List<BankMerchantTnxMatchUnmatch> listTnxUnmatch)
        {
            return Json(recTnxBankMS.ManualUpdateTransactions(bankID,listTnxUnmatch, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSuggestedTransList(int DrCrType, string DocumentNo, int Index, int BankID,decimal Amount)
        {
            var ResTrans = Json(recTnxBankMS.GetSuggestedTransList(DrCrType, DocumentNo, Index, BankID, Amount), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
    }
}