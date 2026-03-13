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
    public class BankMasterController : Controller
    {
        // GET: BankMaster

        BankMasterCtrlLogic bankMasterCtrlLogic = new BankMasterCtrlLogic();

       [AuthorizeUser(AccessLevel = "BankMaster")]
        public ActionResult BankMaster()
        {
            return View();
        }
        public JsonResult GetAllBankMaster()
        {
            return Json(bankMasterCtrlLogic.GetAllBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetMonthList()
        {
            return Json(bankMasterCtrlLogic.GetMonthList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetContactPersonList(int BankId)
        {
            return Json(bankMasterCtrlLogic.GetContactPersonList(BankId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetInfeeList(int BankId)
        {
            return Json(bankMasterCtrlLogic.GetInfeeList(BankId), JsonRequestBehavior.AllowGet);
        }


        public JsonResult SaveBankMaster(int ID, string BankCode, string BankName, string BShortCode, string BShortName, string GLCode, string AccountNo, string Branch, string Address, string Note, int IsActive, int IsHpAcc,List<TBL_BANKCONTACTPERSON> CPList, List<InsFeeList> INFEEList)
        {
            if (INFEEList== null)
            {
                INFEEList = new List<InsFeeList>();
            }
           
            return Json(bankMasterCtrlLogic.SaveBankMaster(ID, BankCode, BankName, BShortCode, BShortName, GLCode, AccountNo, Branch, Address, Note, User.UserId(), User.Department(), IsActive, IsHpAcc, CPList, INFEEList), JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckNSaveBankMaster(int ID, string BankCode, string GLCode, int IsActive,string AccNo)
        {
            return Json(bankMasterCtrlLogic.CheckNSaveBankMaster(ID, BankCode, GLCode, IsActive,AccNo), JsonRequestBehavior.AllowGet);
        }

        
        public JsonResult GetBankDetailById(int BankId)
        {
            return Json(bankMasterCtrlLogic.GetBankDetailById(BankId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemovePersonById(int CntcPId)
        {
            return Json(bankMasterCtrlLogic.RemovePersonById(CntcPId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult RemoveInFeeById(int INNFEID)
        {
            return Json(bankMasterCtrlLogic.RemoveInFeeById(INNFEID), JsonRequestBehavior.AllowGet);
        }
        public JsonResult InitializeContactPersonList()
        {
            return Json(bankMasterCtrlLogic.InitializeContactPersonList(), JsonRequestBehavior.AllowGet);
        }



    }
}