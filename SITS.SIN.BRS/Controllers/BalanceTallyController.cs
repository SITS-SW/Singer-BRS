using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class BalanceTallyController : Controller
    {

        BalanceTallyCtrlLogic balanceTallyCtrlLogic = new BalanceTallyCtrlLogic();
        // GET: BalanceTally

        [AuthorizeUser(AccessLevel = "BalanceTally")]
        public ActionResult BalanceTally()
        {
            return View();
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(balanceTallyCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult BankChange( int BankId, string Source)
        {
            return Json(balanceTallyCtrlLogic.BankChange(BankId, Source), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateAndProcess(string Source, string Syear,string Smonth,int BankId, decimal Amount)
        {

            return Json(balanceTallyCtrlLogic.CheckBalanceTally(Source, Syear, Smonth, BankId, Amount, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}