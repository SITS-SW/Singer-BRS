using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class DashboardController : Controller
    {
        Dashboard dashboardLogic = new Dashboard();
        // GET: Dashboard
        [AuthorizeUser(AccessLevel = "HomePage")]
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult LastBankStatement()
        {
            return Json(dashboardLogic.LastBankStatementUpdateLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult LastMerchStatement()
        {
            return Json(dashboardLogic.LastMerchStatementUpdateLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ModeWiseTransactionDetails(TransactionDateDiff model)
        {
            return Json(dashboardLogic.ModeWiseTranDetailsLogic(model.fromDate, model.toDate), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ModeWiseUnreconcuiledTransactionDetails(TransactionDateDiff model)
        {
            return Json(dashboardLogic.ModeWiseUnreconciledTranLogic(model.fromDate, model.toDate), JsonRequestBehavior.AllowGet);
        }
        public JsonResult TransactionAgingDetails()
        {
            return Json(dashboardLogic.TransactionAgingLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult DNRDNRCCUPDetails()
        {
            return Json(dashboardLogic.DNRDNRCCLogic(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult NoOfTransactions()
        {
            return Json(dashboardLogic.NoOfTransMatchedLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult NoOfTransactions1()
        {
            return Json(dashboardLogic.NoOfTransMatchedLogic1(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult NoOfTransactionsBankWise()
        {
            return Json(dashboardLogic.NoOfTransactionBankWiseLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult NoOfTransactionsPendingToReconcile()
        {
            return Json(dashboardLogic.NoOfTransactionPendingToReconcileLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult NoOfTransactionsBankWiseRatio()
        {
            return Json(dashboardLogic.NoOfTransactionBankWiseRatioLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult NoOfTransactionToTotalTransactionRatio()
        {
            return Json(dashboardLogic.NoOfTransactionToTotalTransactionRatioLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult AllTreasuryLastFreezeList()
        {
            return Json(dashboardLogic.AllTreasuryLastFreezeListLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult AllFinanceLastFreezeList()
        {
            return Json(dashboardLogic.AllFinanceLastFreezeListLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult AllUnderremitanceList()
        {
            return Json(dashboardLogic.UnderremitanceLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult CcOfflineList()
        {
            return Json(dashboardLogic.CcOfflineLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult TransactionBookingList()
        {
            return Json(dashboardLogic.TransactionBookingLogic(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult TransactionReserveList()
        {
            return Json(dashboardLogic.TransactionReserveStatusLogic(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult BankStatementVsMerchStatementBarChart()
        {
            return Json(dashboardLogic.BankStatementVsMerchStatementBarChartLogic(), JsonRequestBehavior.AllowGet);

        }
    }
}