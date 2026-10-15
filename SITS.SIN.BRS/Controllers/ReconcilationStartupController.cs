using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class ReconcilationStartupController : Controller
    {

        ReconciliationStartupCtrlLogic reconciliationStartupCtrlLogic = new ReconciliationStartupCtrlLogic();
        // GET: ReconcilationStartup
        [AuthorizeUser(AccessLevel = "ReconcileStartUp")]
        public ActionResult ReconcilationStartup()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(reconciliationStartupCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActivePaymentTypeList()
        {
            return Json(reconciliationStartupCtrlLogic.GetActivePaymentTypeList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveRslPeriodList()
        {
            return Json(reconciliationStartupCtrlLogic.GetActiveRslPeriodList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBankBalance(string GlCode,int RslPeriodId)
        {
            return Json(reconciliationStartupCtrlLogic.GetBankBalance(GlCode, RslPeriodId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProcessReconcileStartUPALL(int BankId, int RslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note)
        {
            return Json(reconciliationStartupCtrlLogic.ProcessReconcileStartUPALL(BankId, RslPeriodId, PaymentModeId, GlCode, ShortCode, paymentMode, fromDate, ReconDate, bankBalance, note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessReconcileMultiple(int RslPeriodId,List<ReconciliationStartupCtrlLogic.AccountList> AccountList, string RecFromDate, string RecToDate, decimal bankBalance, string note)
        {
            return Json(reconciliationStartupCtrlLogic.ProcessReconcileMultiple(RslPeriodId, AccountList, RecFromDate, RecToDate, bankBalance, note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProcessReconcileBS(int BankId, int RslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note)
        {
            return Json(reconciliationStartupCtrlLogic.ProcessReconcileBS(BankId, RslPeriodId, PaymentModeId, GlCode, ShortCode, paymentMode, fromDate, ReconDate, bankBalance, note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessReconcileCH(int BankId, int RslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note)
        {
            return Json(reconciliationStartupCtrlLogic.ProcessReconcileCH(BankId, RslPeriodId, PaymentModeId, GlCode, ShortCode, paymentMode, fromDate, ReconDate, bankBalance, note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessReconcileCC(int BankId, int RslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note)
        {
            return Json(reconciliationStartupCtrlLogic.ProcessReconcileCC(BankId, RslPeriodId, PaymentModeId, GlCode, ShortCode, paymentMode, fromDate, ReconDate, bankBalance, note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProcessReconcileWU(int BankId, int RslPeriodId, int PaymentModeId, string GlCode, string ShortCode, string paymentMode, DateTime fromDate, DateTime ReconDate, decimal bankBalance, string note)
        {
            return Json(reconciliationStartupCtrlLogic.ProcessReconcileWU(BankId, RslPeriodId, PaymentModeId, GlCode, ShortCode, paymentMode, fromDate, ReconDate, bankBalance, note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

    }
}