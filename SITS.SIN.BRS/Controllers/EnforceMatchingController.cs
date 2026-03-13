using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class EnforceMatchingController : Controller
    {
        EnforceMatchingCtrlLogic enforceMatchingCtrlLogic = new EnforceMatchingCtrlLogic();
        // GET: EnforceMatching
        [AuthorizeUser(AccessLevel = "EnforceMatching")]
        public ActionResult EnforceMatching()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(enforceMatchingCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActivePaymentTypeList()
        {
            return Json(enforceMatchingCtrlLogic.GetActivePaymentTypeList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveRGLTransActions(int BankId, int ModeId, string StartDate, string EndDate)
        {

            var ResTrans = Json(enforceMatchingCtrlLogic.RetrieveGLTransActions(BankId, ModeId, StartDate, EndDate, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult RetrieveStatementTrans(int BankId, int ModeId, string StartDate, string EndDate, string STStartDate, string STEndDate)
        {

            var ResTrans = Json(enforceMatchingCtrlLogic.RetrieveSTMTTransActions(BankId, ModeId, STStartDate, STEndDate, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult ProcessTransActions(List<EnforceMatchingCtrlLogic.TransactionRecGLEntity> GLTransactioList, List<EnforceMatchingCtrlLogic.TransactionStatementEntity> STMTTransactioList,int BankId,int PaymetMode,string MatchedType,decimal ChgangeAmount,string Remarks, string StartDate,string EndDate)
        {
            return Json(enforceMatchingCtrlLogic.ProcessTransActions(GLTransactioList, STMTTransactioList, BankId, PaymetMode, MatchedType, ChgangeAmount, Remarks, StartDate, EndDate, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ClearButtonClicked()
        {
            return Json(enforceMatchingCtrlLogic.ClearReservation(User.UserId()), JsonRequestBehavior.AllowGet);
        }
    }
}