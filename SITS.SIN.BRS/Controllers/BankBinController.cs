using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class BankBinController : Controller
    {
        BankBinCtrlLogic bankBinCtrlLogic = new BankBinCtrlLogic();
        // GET: BankBin

        [AuthorizeUser(AccessLevel = "BankBin")]
        public ActionResult BankBin()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(bankBinCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult RemoveBinById(int HId)
        {
            return Json(bankBinCtrlLogic.RemoveBinById(HId, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

          public JsonResult SaveBinMaster(List<TBL_BANKBINMASTER> BankBinList, int bankId)
        {


            return Json(bankBinCtrlLogic.SaveBinMaster(BankBinList, bankId, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBankBinsById( int BankId)
        {
            return Json(bankBinCtrlLogic.GetBinsByBank(BankId), JsonRequestBehavior.AllowGet);
        }
    }
}