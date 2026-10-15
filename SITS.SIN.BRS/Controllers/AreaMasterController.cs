using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class AreaMasterController : Controller
    {
        AreaMasterCtrlLogic areaMasterCtrlLogic = new AreaMasterCtrlLogic();
        // GET: AreaMaster
        
        [AuthorizeUser(AccessLevel = "AreaMaster")]
        public ActionResult AreaMaster()
        {
            return View();
        }

        public JsonResult GetAllAraeMaster()
        {
            return Json(areaMasterCtrlLogic.GetAllAraeMaster(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemList(int Id)
        {
            return Json(areaMasterCtrlLogic.GetItemList(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAreaMasterByID(string HId, string ItemId)
        {

            return Json(areaMasterCtrlLogic.GetAreaMasterByID(Convert.ToInt32(HId), Convert.ToInt32(ItemId)), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveAreaMaster(int Hid, int ID, string AreaCode, string AreaName, string MangerName,string MangerEmail,string contactNo1,string contactNo2, string Note)
        {

            return Json(areaMasterCtrlLogic.SaveAreaMaster(Hid,ID, AreaCode, AreaName, MangerName, MangerEmail, contactNo1, contactNo2, Note, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckAreaCodeDuplicate(int ID, string AreaCode)
        {

            return Json(areaMasterCtrlLogic.CheckAreaCodeDuplicate(ID, AreaCode), JsonRequestBehavior.AllowGet);
        }


    }
}