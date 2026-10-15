using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class HPBookingController : Controller
    {
        // GET: HPBooking
        [AuthorizeUser(AccessLevel = "HPBooking")]
        public ActionResult HPBooking()
        {
            return View();
        }
        HPBookinCtrlLogic hPBookinCtrlLogic = new HPBookinCtrlLogic();
        // GET: TransactionMatching

        public JsonResult GetActiveBankMaster()
        {
          //string path =  Server.MapPath("~/Images/emailsign.png");
            return Json(hPBookinCtrlLogic.GetActiveHPBankMaster(), JsonRequestBehavior.AllowGet);
        }



        public JsonResult ProcessTransActions(int bankId)
        {
            return Json(hPBookinCtrlLogic.ProcessTransActions(bankId, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

    }
}