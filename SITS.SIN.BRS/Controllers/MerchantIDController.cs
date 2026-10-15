using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class MerchantIDController : Controller
    {

        // GET: MerchantID
        MerchantIdCtrlLogic merchantIdCtrlLogic = new MerchantIdCtrlLogic();

        [AuthorizeUser(AccessLevel = "MerchantId")]
        public ActionResult MerchantId()
        {
            return View();
        }

        public JsonResult GetSiteMasterList()
        {
            return Json(merchantIdCtrlLogic.GetSiteMasterList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBankMasterList()
        {
            return Json(merchantIdCtrlLogic.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetMachineTypeList()
        {
            return Json(merchantIdCtrlLogic.GetMachineTypeList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetInfeeMonths(int bankId)
        {
            return Json(merchantIdCtrlLogic.GetInfeeMonths(bankId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllMerchants()
        {
            var AllMerchants = Json(merchantIdCtrlLogic.GetAllMerchants(), JsonRequestBehavior.AllowGet);
            AllMerchants.MaxJsonLength = Int32.MaxValue;
            return AllMerchants;
        }
        public JsonResult GetMerchantIdDetailById(int SelectedId)
        {
            return Json(merchantIdCtrlLogic.GetMerchantIdDetailById(SelectedId), JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult SaveMerchantId(int ID, int SiteId, int BankID, int TypeID, string MerchantID, string MercahantName, decimal CommisionPercentage, string Note, int IsActive, int InFreeStatus, int InfreeMonths)
        {

            return Json(merchantIdCtrlLogic.SaveMerchantId(ID, SiteId, BankID, TypeID, MerchantID, MercahantName, CommisionPercentage, Note, User.UserId(), User.Department(), IsActive, InFreeStatus, InfreeMonths), JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckMerchantID(int ID,int IsActive,string MerchantID)
        {
            return Json(merchantIdCtrlLogic.CheckMerchantID(ID,IsActive, MerchantID), JsonRequestBehavior.AllowGet);
        }


    }
}