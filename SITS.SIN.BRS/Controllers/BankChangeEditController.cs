using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class BankChangeEditController : Controller
    {
        BankChangeEditCtrlLogic bankChangeEditCtrlLogic = new BankChangeEditCtrlLogic();
        // GET: BankChangeEdit
        [AuthorizeUser(AccessLevel = "BankChangeEdit")]
        public ActionResult BankChangeEdit()
        {
            return View();
        }

        public JsonResult ProcessBankChangeEdit(string SatausNo)
        {
            return Json(bankChangeEditCtrlLogic.ProcessBankChangeEdit(SatausNo), JsonRequestBehavior.AllowGet);
        }
    }
}