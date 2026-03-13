using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class BankSlipMaintainController : Controller
    {
        // GET: BankSlipMaintain

        BankSlipMaintainCtrlLogic bankSlipMaintainCtrlLogic = new BankSlipMaintainCtrlLogic();

        [AuthorizeUser(AccessLevel = "BankSlipMaintain")]
        public ActionResult BankSlipMaintain()
        {
            return View();
        }
        public JsonResult GetActiveSites()
        {
            return Json(bankSlipMaintainCtrlLogic.GetActiveSites(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(bankSlipMaintainCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllBankSlipDetail()
        {
            var allSlips= Json(bankSlipMaintainCtrlLogic.GetAllBankSlipDetail(), JsonRequestBehavior.AllowGet);
            allSlips.MaxJsonLength = Int32.MaxValue;
            return allSlips;
        }
        public JsonResult GetSlipDetailById(int SlipMasterId)
        {
            return Json(bankSlipMaintainCtrlLogic.GetSlipDetailById(SlipMasterId), JsonRequestBehavior.AllowGet);
        }

        
        public JsonResult CheckAndSaveBankSlip(int ID,int BankId, string StartNo, string EndNo,int IsActive)
        {
            return Json(bankSlipMaintainCtrlLogic.CheckAndSaveBankSlip(ID, BankId,StartNo, EndNo, IsActive), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBankSlipMaster(int ID, int SiteId,int BankId, string StartNo, string EndNo,string Note,int IsActive)
        {
            return Json(bankSlipMaintainCtrlLogic.SaveBankSlipMaster(ID, SiteId, BankId, StartNo, EndNo, Note, User.UserId(), User.Department(), IsActive), JsonRequestBehavior.AllowGet);
        }




    }
}