using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class ModeChangeController : Controller
    {
        ModeChangeCtrlLogic modeChangeCtrlLogic = new ModeChangeCtrlLogic();
        // GET: ModeChange

        [AuthorizeUser(AccessLevel = "PaymentModeChange")]
        public ActionResult ModeChange()
        {
            return View();
        }

        public JsonResult GetPaymentModeList()
        {
            return Json(modeChangeCtrlLogic.GetPaymentMode(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveRecItems(int ModeId, string DocumentNo, string VoucherNo)
        {

            var ResTrans = Json(modeChangeCtrlLogic.RetrieveRecItems(ModeId, DocumentNo, VoucherNo, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult SaveModeChange(List<ModeChangeCtrlLogic.ModeChangeEntity> ModeChangeList,int CurrentModeId,int NewModeId)
        {
            return Json(modeChangeCtrlLogic.SaveModeChange(ModeChangeList, CurrentModeId, NewModeId, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
        
    }
}