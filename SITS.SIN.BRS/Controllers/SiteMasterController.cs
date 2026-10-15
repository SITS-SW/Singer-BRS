using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class SiteMasterController : Controller
    {
        SiteMasterCtrlLogic siteMasterCtrlLogic = new SiteMasterCtrlLogic();
        // GET: SiteMaster

        [AuthorizeUser(AccessLevel = "SiteMaster")]
        public ActionResult SiteMaster()
        {
            return View();
        }

        public JsonResult GetActiveAreaMaster()
        {
            return Json(siteMasterCtrlLogic.GetActiveAreaMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveDistrictMaster()
        {
            return Json(siteMasterCtrlLogic.GetActiveDistrictMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllSites()
        {
            return Json(siteMasterCtrlLogic.GetAllSites(), JsonRequestBehavior.AllowGet);
        }
        

        public JsonResult SaveSiteMaster(int ID, string SiteCode, string SiteName, int AreaId, int DistrictId,string BMEmail,string AMEmail,string DMEmail,string Note,int IsActive)
        {

            return Json(siteMasterCtrlLogic.SaveSiteMaster(ID, SiteCode, SiteName, AreaId, DistrictId, BMEmail, AMEmail, DMEmail,Note, User.UserId(), User.Department(), IsActive), JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckNSaveSiteMaster(int ID, string SiteCode, int IsActive)
        {

            return Json(siteMasterCtrlLogic.CheckNSaveSiteMaster(ID, SiteCode,IsActive), JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult GetSiteDetailById(int siteId)
        {
            return Json(siteMasterCtrlLogic.GetSiteDetailById(siteId), JsonRequestBehavior.AllowGet);
        }
        

    }
}