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
    public class HolidaySetupController : Controller
    {
        // GET: HolidaySetup
        HolidayMasterCtrlLogic holidayMasterCtrlLogic = new HolidayMasterCtrlLogic();

        [AuthorizeUser(AccessLevel = "HolidaySetup")]
        public ActionResult AssignHoliday()
        {
            return View();
        }
        public JsonResult SaveHolidayMaster(List<TBL_HOLIDAYMASTER> HolidayList)
        {


            return Json(holidayMasterCtrlLogic.SaveHolidayMaster(HolidayList, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllHolidays()
        {
            return Json(holidayMasterCtrlLogic.GetAllHolidays(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult RemoveHolidayById(int HId)
        {
            return Json(holidayMasterCtrlLogic.RemoveHolidayById(HId, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
    }
}