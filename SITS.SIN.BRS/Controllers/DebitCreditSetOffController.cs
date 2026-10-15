using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class DebitCreditSetOffController : Controller
    {
        DebitCreditSetOffCntrlLogic debitCreditSetOffCntrlLogic = new DebitCreditSetOffCntrlLogic();
        // GET: DebitCreditSetOff

        [AuthorizeUser(AccessLevel = "DebitCreditSetOff")]
        public ActionResult DebitCreditSetOff()
        {
            return View();
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(debitCreditSetOffCntrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }


        public JsonResult RetrieveRGLTransActions(int BankId, int TypeId, string DocumentNo, string StartDate, string EndDate)
        {

            var ResTrans = Json(debitCreditSetOffCntrlLogic.RetrieveGLTransActions(BankId, TypeId, DocumentNo, StartDate, EndDate), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }



        public JsonResult ProcessTransActions(int TypeId,List<DebitCreditSetOffCntrlLogic.TransactionRecGLEntity> GLTransactioList)
        {
            return Json(debitCreditSetOffCntrlLogic.ProcessTransActions(TypeId,GLTransactioList), JsonRequestBehavior.AllowGet);
        }
    }
}