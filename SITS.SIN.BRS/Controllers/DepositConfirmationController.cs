using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class DepositConfirmationController : Controller
    {

        // GET: DepositConfirmation
       DepositConfirmationCtrlLogic TnXDepositConfirm = new DepositConfirmationCtrlLogic();

        [AuthorizeUser(AccessLevel = "DepositConfirmation")]
        public ActionResult DepositConfirmation()
        {
            return View();
        }
        public JsonResult GetDepositsList(int paymentType, int status, string fromDate, string toDate)
        {
            var esr = Json(TnXDepositConfirm.GetDepositsList(paymentType,status,fromDate,toDate), JsonRequestBehavior.AllowGet);
            esr.MaxJsonLength = Int32.MaxValue;
            return esr;
        }
        public JsonResult GetMsBsList(int paymentType, string date, decimal amount,string bankId)
        {
            var esr = Json(TnXDepositConfirm.GetMsBsList(paymentType, date, amount,bankId), JsonRequestBehavior.AllowGet);
            esr.MaxJsonLength = Int32.MaxValue;
            return esr;
        }
        public JsonResult GetPaymentModeList()
        {
            return Json(TnXDepositConfirm.GetPaymentModeList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetImage(string filename)
        {
            return Json(TnXDepositConfirm.GetImage(filename), JsonRequestBehavior.AllowGet);
        }
        public JsonResult RejectDeposit(int id, string remark)
        {

            var result = TnXDepositConfirm.RejectDeposit(id, remark).ConfigureAwait(false).GetAwaiter().GetResult();
            if (result == true)
            {
                return Json("Success", JsonRequestBehavior.AllowGet);
            }
            else
            {

                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult ApproveDeposit(int id, int brsrecordId, int type)
        {

            var result = TnXDepositConfirm.ApproveDeposit(id,brsrecordId, type, User.UserId(),User.Department()).ConfigureAwait(false).GetAwaiter().GetResult();
            if (result == true)
            {
                return Json("Success", JsonRequestBehavior.AllowGet);
            }
            else
            {

                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult SaveDepositConfirmations(DepositConfirmationModel model)
        {
            try
            {
                // Call the business logic to save the deposit confirmation
                var result = TnXDepositConfirm.SaveDepositConfirmation(
                    model.TransactionDate,
                    model.BankId,
                    model.Amount,
                    model.Reference,
                    model.AttachmentUrl,
                    model.FileName,
                    model.PaymentMethod,
                    model.UserId,
                    model.BranchCode,
                    model.Department
                );

                // Return the result as JSON
                return Json(result);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetDepositConfirmationsList()
        {
            return Json(TnXDepositConfirm.GetDepositConfirmationList(), JsonRequestBehavior.AllowGet);
        }

        public class DepositConfirmationModel
        {
            public DateTime TransactionDate { get; set; }
            public string BankId { get; set; }
            public decimal Amount { get; set; }
            public string Reference { get; set; }
            public string AttachmentUrl { get; set; }
            public string FileName { get; set; }
            public int PaymentMethod { get; set; }
            public string BranchCode { get; set; }
            public string UserId { get; set; }
            public string Department { get; set; }
        }

    }
}