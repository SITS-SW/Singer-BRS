using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.HPIFSSentCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class HPIFSSentController : Controller
    {
        // GET: HPIFSSent

        
        [AuthorizeUser(AccessLevel = "HPSenttoIFS")]
        public ActionResult HPIFSSent()
        {
            return View();
        }

        HPIFSSentCtrlLogic hPIFSSentCtrlLogic = new HPIFSSentCtrlLogic();
        // GET: TransactionMatching

        public JsonResult GetActiveBankMaster()
        {
            return Json(hPIFSSentCtrlLogic.GetActiveHPBankMaster(), JsonRequestBehavior.AllowGet);
        }


        public JsonResult ReserveTransActions(int BankId, string StartDate, string EndDate)
        {


            var ResTrans = Json(hPIFSSentCtrlLogic.ReserveTransActions(BankId, StartDate, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult GetSuggestedTransList(int ID)
        {
            return Json(hPIFSSentCtrlLogic.GetSuggestedTransList(ID), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SentToIFS(List<SelectedDetailEntity> FilteredPendinList)
        {
            return Json(hPIFSSentCtrlLogic.SentToIFS(FilteredPendinList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}