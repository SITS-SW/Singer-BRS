using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class EFUnmatchController : Controller
    {
        EFUnmatchCtrolLogic eFUnmatchCtrolLogic = new EFUnmatchCtrolLogic();
        // GET: EFUnmatch
        [AuthorizeUser(AccessLevel = "ManyToManyUnmatch")]
        public ActionResult ManyToManyUnmatch()
        {
            return View();
        }

        public JsonResult RetrieveRGLTransActions( string EFMatchId)
        {

            var ResTrans = Json(eFUnmatchCtrolLogic.RetrieveGLTransActions(EFMatchId), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult RetrieveStatementTrans(string EFMatchId)
        {

            var ResTrans = Json(eFUnmatchCtrolLogic.RetrieveSTMTTransActions(EFMatchId), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

        public JsonResult ProcessUnmatch(string efMatchId)
        {
            return Json(eFUnmatchCtrolLogic.ProcessUnmatch(efMatchId, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}