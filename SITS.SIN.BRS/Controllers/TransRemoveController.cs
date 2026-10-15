using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class TransRemoveController : Controller
    {
        TransRemoveCtrlLogic transRemoveCtrlLogic = new TransRemoveCtrlLogic();
        // GET: TransRemove
        [AuthorizeUser(AccessLevel = "TransRemove")]
        public ActionResult TransRemove()
        {
            return View();
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(transRemoveCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveRslByTypeBank(int SourceId,int BankId)
        {
            return Json(transRemoveCtrlLogic.GetActiveRslByTypeBank(SourceId, BankId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateTransReserve(int BankId, int RSLId)
        {
            return Json(transRemoveCtrlLogic.ValidateTransReserve(BankId, RSLId), JsonRequestBehavior.AllowGet);
        }
       

        public JsonResult RetrieveTransActions(int TypeId, int BankId, int RSLId, string DocNo , string VoucherNo)
        {

            var ResTrans = Json(transRemoveCtrlLogic.RetrieveTransActions(TypeId, BankId, RSLId, DocNo, VoucherNo), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ProcessTransActions(List<TransRemoveCtrlLogic.SelectedDetailEntity> FiteredIdList, int TypeId, int BankId, int RSLId, string DocNo, string VoucherNo, string Remarks)
        {
            return Json(transRemoveCtrlLogic.UpdateTransRemove(FiteredIdList, TypeId, BankId, RSLId, DocNo, VoucherNo, Remarks, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}