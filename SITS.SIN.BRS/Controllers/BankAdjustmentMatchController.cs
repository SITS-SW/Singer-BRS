using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class BankAdjustmentMatchController : Controller
    {
        BankAdjustmentCtrlLogic bankAdjustmentCtrlLogic = new BankAdjustmentCtrlLogic();
        // GET: BankAdjustmentMatch
        [AuthorizeUser(AccessLevel = "BankAdjustmentMatch")]
        public ActionResult BankAdjustmentMatch()
        {
            return View();
        }

        public JsonResult RetrieveAdjustmentTrans(int ModeId, string  BatchNo)
        {

            var ResTrans = Json(bankAdjustmentCtrlLogic.RetrieveAdjustmentTrans( ModeId, BatchNo, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult RetrieveRGLTransActions(int ModeId, string BatchNo)
        {

            var ResTrans = Json(bankAdjustmentCtrlLogic.RetrieveRGLTransActions(ModeId, BatchNo, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ProcessTransActions(List<BankAdjustmentCtrlLogic.BatchReferenceEntity> GLTransactioList, List<BankAdjustmentCtrlLogic.BatchReferenceEntity> STMTTransactioList,string Remarks, int selectedMode)
        {
            return Json(bankAdjustmentCtrlLogic.ProcessTransActions(GLTransactioList, STMTTransactioList, Remarks, selectedMode,User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}