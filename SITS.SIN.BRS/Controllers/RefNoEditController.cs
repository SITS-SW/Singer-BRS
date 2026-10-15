using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class RefNoEditController : Controller
    {
        // GET: RefNoEdit
        public ActionResult RefNoEdit()
        {
            return View();
        }
        RefEditCtrlLogic refEditCtrlLogic = new RefEditCtrlLogic();
        // GET: TransactionMatching
    
        public JsonResult GetActiveBankMaster()
        {
            return Json(refEditCtrlLogic.GetActiveHPBankMaster(), JsonRequestBehavior.AllowGet);
        }
        

        public JsonResult ReserveTransActions(int BankId, string StartDate, string EndDate, string DocumentNo)
        {
           

            var ResTrans = Json(refEditCtrlLogic.ReserveTransActions(BankId, StartDate, EndDate, DocumentNo), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }


     


    
        public JsonResult ProcessTransActions(List<RefEditCtrlLogic.TransactionEntity> TransactioList, int bankId)
        {
            return Json(refEditCtrlLogic.ProcessTransActions(TransactioList,bankId, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }

    }
}