using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.HPBookRemoCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class RemoveHPBookingController : Controller
    {
        // GET: RemoveHPBooking

        [AuthorizeUser(AccessLevel = "RemoveHPBooking")]
        public ActionResult RemoveHPBooking()
        {
            return View();
        }
        HPBookRemoCtrlLogic hPBookRemoCtrlLogic = new HPBookRemoCtrlLogic();
        
        // GET: TransactionMatching

        public JsonResult GetActiveBankMaster()
        {
            return Json(hPBookRemoCtrlLogic.GetActiveHPBankMaster(), JsonRequestBehavior.AllowGet);
        }


        public JsonResult ReserveTransActions(int BankId, string StartDate, string EndDate)
        {


            var ResTrans = Json(hPBookRemoCtrlLogic.ReserveTransActions(BankId, StartDate, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult GetSuggestedTransList(int ID)
        {
            return Json(hPBookRemoCtrlLogic.GetSuggestedTransList(ID), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveHpBook(List<SelectedDetailEntity> FilteredPendinList)
        {
            return Json(hPBookRemoCtrlLogic.RemoveHpBook(FilteredPendinList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}