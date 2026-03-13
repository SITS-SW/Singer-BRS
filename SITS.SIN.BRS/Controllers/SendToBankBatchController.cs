using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class SendToBankBatchController : Controller
    {

        SendToBankBatchCtrlLogic sendToBankBatchCtrlLogic = new SendToBankBatchCtrlLogic();
        // GET: SendToBankBatch
        [AuthorizeUser(AccessLevel = "SendToBankBatch")]
        public ActionResult SendToBankBatch()
        {
            return View();

        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(sendToBankBatchCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveTransActions(int ModeId, int BankId, string EndDate)
        {

            var ResTrans = Json(sendToBankBatchCtrlLogic.RetrieveTransActions(ModeId, BankId, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult GetLastCretatedDate(int modeId)
        {
            return Json(sendToBankBatchCtrlLogic.GetLastCretatedDate(modeId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProcessTransActions(List<SendToBankBatchCtrlLogic.SelectedDetailEntity> FiteredIdList, int ModeId, int BankId, string EndDate, string Remarks)
        {
            return Json(sendToBankBatchCtrlLogic.ProcessTransActions(FiteredIdList, ModeId, BankId, EndDate, Remarks, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

    }
}