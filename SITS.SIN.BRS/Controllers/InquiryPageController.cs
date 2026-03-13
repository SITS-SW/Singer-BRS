using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class InquiryPageController : Controller
    {
        // GET: InquiryPage
        InquiryPageCtrlLogic inquiryPageCtrlLogic = new InquiryPageCtrlLogic();

        [AuthorizeUser(AccessLevel = "InquiryPage")]
        public ActionResult InquiryPage()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(inquiryPageCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveTransActions(string Source, string DocumentNo,string StartDate, string EndDate,int BankId,decimal Amount)
        {

            var ResTrans = Json(inquiryPageCtrlLogic.RetrieveTransActions(Source, DocumentNo, StartDate, EndDate, BankId, Amount, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult GetMatchedTransaction(int ItemId, int StatusNo,string SelectedType)
        {
            return Json(inquiryPageCtrlLogic.GetMatchedTransaction(ItemId, StatusNo, SelectedType), JsonRequestBehavior.AllowGet);
        }

      
        public JsonResult RetrieveRGLTransActions( int StatusNo, string Mode, string BatchNo)
        {

            var ResTrans = Json(inquiryPageCtrlLogic.RetrieveGLTransActions( StatusNo, Mode, BatchNo), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult RetrieveStatementTrans(int StatusNo, string Mode, string BatchNo, string SelectedType)
        {

            var ResTrans = Json(inquiryPageCtrlLogic.RetrieveSTMTTransActions(StatusNo, Mode, BatchNo, SelectedType), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

    }
}