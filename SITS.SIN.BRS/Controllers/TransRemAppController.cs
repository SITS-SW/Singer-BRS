using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class TransRemAppController : Controller
    {
        // GET: TransRemApp
        TransRemAppCtrlLogic transRemAppCtrlLogic = new TransRemAppCtrlLogic();

        [AuthorizeUser(AccessLevel = "TransRemApp")]
        public ActionResult TransRemApp()
        {
            return View();
        }

       

        public JsonResult GetPendingApproval()
        {

            var ResTrans = Json(transRemAppCtrlLogic.GetPendingApproval(), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult CheckAuthorized()
        {
            return Json(transRemAppCtrlLogic.CheckAuthorized( User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

        
           
        public JsonResult GetDetailList(int ItemId,string Source)
        {

            var ResTrans = Json(transRemAppCtrlLogic.GetDetailList(ItemId, Source), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ApproveTransRemove(string Approval, List<TransRemAppCtrlLogic.TransactionApproveEntity> FilterdApprovalList, string Remarks)
        {
            return Json(transRemAppCtrlLogic.ApproveTransRemove(Approval,FilterdApprovalList, Remarks, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}