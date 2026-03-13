using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class CBSetOffUnmatchController : Controller
    {
        CBSetOffUnmatchCtrlLogic cBSetOffUnmatchCtrlLogic = new CBSetOffUnmatchCtrlLogic();
        // GET: CBSetOffUnmatch

       
        [AuthorizeUser(AccessLevel = "DebitCreditSetOffUnmatch")]
        public ActionResult CBSetOffUnmatch()
        {
            return View();
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(cBSetOffUnmatchCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
       

        public JsonResult RetrieveRGLTransActions(int BankId, int TypeId, string DocumentNo, string StartDate, string EndDate)
        {

            var ResTrans = Json(cBSetOffUnmatchCtrlLogic.RetrieveGLTransActions(BankId, TypeId, DocumentNo, StartDate, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }

     

        public JsonResult ProcessTransActions(int TypeId,List<CBSetOffUnmatchCtrlLogic.TransactionRecGLEntity> GLTransactioList)
        {
            return Json(cBSetOffUnmatchCtrlLogic.ProcessTransActions(TypeId,GLTransactioList), JsonRequestBehavior.AllowGet);
        }
    }
}