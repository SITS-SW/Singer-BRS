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
    public class TransactionBookingController : Controller
    {
        TransactionBookingCtrlLogic TnXBooking = new TransactionBookingCtrlLogic();
        // GET: TransactionBooking
        [AuthorizeUser(AccessLevel = "TransactionBooking")]
        public ActionResult TransactionBooking()
        {
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(TnXBooking.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetUnmatchTransactionDetails()
        //{
        //    var res = Json(TnXBooking.GetUnmatchTnxForTnxBooking(), JsonRequestBehavior.AllowGet);
        //    res.MaxJsonLength = Int32.MaxValue;
        //    return res;
        //}

        public JsonResult UpdateTnxBookingDetails(List<TransactionBookingEntity> listTnxUnmatch)
        {
            return Json(TnXBooking.UpdateTransactionBooking(listTnxUnmatch,User.UserId(),User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult CheckSaveApproval(List<TransactionBookingEntity> listTnxUnmatch)
        {
            return Json(TnXBooking.CheckSaveApproval(listTnxUnmatch, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult RemoveSelectedTrans(List<TBL_TRANSACTIONBOOKING> listTnxRemove)
        {
            return Json(TnXBooking.RemoveSelectedTrans(listTnxRemove, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUnmatchTnxDetailsByBankID(int bankID,string DocumentNo,string fromDate,string toDate,decimal fromAmount,decimal toAmount,string AuthCode)
        {

            var esr = Json(TnXBooking.GetUnmatchTnxForByBankID(bankID, DocumentNo,fromDate,toDate,fromAmount,toAmount,AuthCode), JsonRequestBehavior.AllowGet);
            esr.MaxJsonLength = Int32.MaxValue;
            return esr;
        }
        public JsonResult SerachExistingBooking(string DocumentNo)
        {
            var exstingList = Json(TnXBooking.SerachExistingBooking(DocumentNo,User.UserId()), JsonRequestBehavior.AllowGet);
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult CheckIsUnbookable()
        {
            return Json(TnXBooking.CheckIsUnbookable(User.UserId()), JsonRequestBehavior.AllowGet);
        }

    }
}