using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class OverSixMonthMatchingController : Controller
    {
        OverSixMonthMatchingCtrlLogic overSixMonthMatchingCtrlLogic = new OverSixMonthMatchingCtrlLogic();
        // GET: OverSixMonthMatching

        [AuthorizeUser(AccessLevel = "OverSixMonthBatchMatching")]
        public ActionResult OverSixMonthMatching()
        {
            return View();
        }
        public JsonResult RetrieveAdjustmentTrans(string BatchNo)
        {

            var ResTrans = Json(overSixMonthMatchingCtrlLogic.RetrieveAdjustmentTrans(BatchNo, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(overSixMonthMatchingCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveMatchedTrans(string StartDate, string EndDate, int BankId)
        {

            var ResTrans = Json(overSixMonthMatchingCtrlLogic.RetrieveMatchedTrans(StartDate, EndDate, BankId));
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult RetrieveRGLTransActions(string BatchNo)
        {

            var ResTrans = Json(overSixMonthMatchingCtrlLogic.RetrieveRGLTransActions(BatchNo, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ProcessTransActions(List<OverSixMonthMatchingCtrlLogic.BatchReferenceEntity> GLTransactioList, List<OverSixMonthMatchingCtrlLogic.BatchReferenceEntity> STMTTransactioList, string Remarks)
        {
            return Json(overSixMonthMatchingCtrlLogic.ProcessTransActions(GLTransactioList, STMTTransactioList, Remarks,  User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProcessPLTransActions(List<OverSixMonthMatchingCtrlLogic.SelectedDetailEntity> FiteredIdList)
        {
            return Json(overSixMonthMatchingCtrlLogic.ProcessPLTransActions(FiteredIdList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessRemoveTransActions(List<OverSixMonthMatchingCtrlLogic.SelectedDetailEntity> FiteredIdList)
        {
            return Json(overSixMonthMatchingCtrlLogic.ProcessRemoveTransActions(FiteredIdList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}