using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class CompanyMasterController : Controller
    {
        CompanyMasterCtrlLogic companyMasterCtrlLogic = new CompanyMasterCtrlLogic();
        // GET: CompanyMaster
        [AuthorizeUser(AccessLevel = "MasterFiles")]
        public ActionResult CompanyMaster()
        {
            return View();
        }

        public JsonResult SaveCompany(int ID, string CompanyName, string BRNumber, string TelephoneNo, string Email, string Address, string Note, int IsActive)
        {

            return Json(companyMasterCtrlLogic.SaveCompany(ID, CompanyName, BRNumber, TelephoneNo, Email, Address, Note,User.UserId(), User.Department(), IsActive), JsonRequestBehavior.AllowGet);
        }



        public JsonResult GetCompanyDetail()
        {
           
            return Json(companyMasterCtrlLogic.GetCompanyDetail(), JsonRequestBehavior.AllowGet);

        }
    }
}