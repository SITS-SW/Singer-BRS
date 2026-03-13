using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class UnderRemitenceRemoveController : Controller
    {
        UnderRemRemoveCtrlLogic underRemRemoveCtrlLogic = new UnderRemRemoveCtrlLogic();
        // GET: UnderRemitenceRemove

        [AuthorizeUser(AccessLevel = "UnderRemitenceRemove")]
        public ActionResult UnderRemRemove()
        {
            return View();
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(underRemRemoveCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActivePaymentTypeList()
        {
            return Json(underRemRemoveCtrlLogic.GetActivePaymentTypeList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RetrieveRGLTransActions(int BankId, int ModeId, string StartDate, string EndDate)
        {

            var ResTrans = Json(underRemRemoveCtrlLogic.RetrieveGLTransActions(BankId, ModeId, StartDate, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ProcessTransActions(List<UnderRemRemoveCtrlLogic.TransactionRecGLEntity> GLTransactioList, string Remarks)
        {
            return Json(underRemRemoveCtrlLogic.ProcessTransActions(GLTransactioList, Remarks, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}