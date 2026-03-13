using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class CompanyHierachyController : Controller
    {
        CompanyHierachyCtrlLogic companyHierachyCtrlLogic = new CompanyHierachyCtrlLogic();

        // GET: CompanyHierachy

        [AuthorizeUser(AccessLevel = "CompanyHierachy")]
        public ActionResult Index()
        {
            return View();
        }
        //public JsonResult Permission()
        //{
        //    //return Json(companyHierachyCtrlLogic.CheckUserPermission(User.UserId()), JsonRequestBehavior.AllowGet);
        //}
        public JsonResult BranchMasterList()
        {
            return Json(companyHierachyCtrlLogic.GetAllBranchMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateBranch(int id, string Address, string telephone1, string telephone2, string email, string manger, string remarks)
        {
            return Json(companyHierachyCtrlLogic.UpdateBranchDetails(id, Address, telephone1, telephone2, email, manger, remarks, User.FirstName(), User.Department()), JsonRequestBehavior.AllowGet);

        }
        //public JsonResult AssignedUsersList(string text)
        //{
        //    //return Json(companyHierachyCtrlLogic.GetAllUsersList(text), JsonRequestBehavior.AllowGet);
        //}
    }
}