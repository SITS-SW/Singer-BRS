using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.OverSixMonthBatchCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class OverSixMonthBatchController : Controller
    {
        OverSixMonthBatchCtrlLogic overSixMonthBatchCtrlLogic = new OverSixMonthBatchCtrlLogic();
        // GET: OverSixMonthBatch

        [AuthorizeUser(AccessLevel = "OverSixMonthBatchCreation")]
        public ActionResult OverSixMonthBatch()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(overSixMonthBatchCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveTransActions(int BankId, string EndDate)
        {

            var ResTrans = Json(overSixMonthBatchCtrlLogic.RetrieveTransActions(BankId, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult GetPendingBatchDetails(int BankId)
        {

            var ResTrans = Json(overSixMonthBatchCtrlLogic.GetPendingBatchDetails(BankId), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult GetLastCretatedDate(int modeId)
        {
            return Json(overSixMonthBatchCtrlLogic.GetLastCretatedDate(modeId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SentToIFS(List<SelectedDetailEntity> FilteredPendinList)
        {
            return Json(overSixMonthBatchCtrlLogic.SentToIFS(FilteredPendinList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }


        public JsonResult ProcessTransActions(List<OverSixMonthBatchCtrlLogic.SelectedDetailEntity> FiteredIdList,  int BankId, string EndDate, string Remarks)
        {
            return Json(overSixMonthBatchCtrlLogic.ProcessTransActions(FiteredIdList, BankId, EndDate, Remarks, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessCancelation(List<OverSixMonthBatchCtrlLogic.SelectedDetailEntity> FiteredIdList)
        {
            return Json(overSixMonthBatchCtrlLogic.ProcessCancelation(FiteredIdList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

        
    }
}