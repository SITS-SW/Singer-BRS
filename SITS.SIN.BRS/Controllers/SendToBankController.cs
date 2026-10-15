using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class SendToBankController : Controller
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        SendToBankCtrlLogic sendToBankCtrlLogic = new SendToBankCtrlLogic();
        // GET: SendToBank
        [AuthorizeUser(AccessLevel = "SendToBank")]
        public ActionResult SendToBank()
        {
            return View();
        }

        public JsonResult GetPendingApproval(int ModeId)
        {

            var ResTrans = Json(sendToBankCtrlLogic.GetPendingApproval(ModeId), JsonRequestBehavior.AllowGet);
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult RetrieveApprovedTrans(string StartDate, string EndDate)
        {

            var ResTrans = Json(sendToBankCtrlLogic.RetrieveApprovedTrans(StartDate, EndDate));
            ResTrans.MaxJsonLength = Int32.MaxValue;
            return ResTrans;
        }
        public JsonResult ProcessTransActions()
        {

           
            try
            {
                var BatchId = int.Parse(Request.Form["BatchId"].ToString());
                var BatchNo = Request.Form["BatchNo"].ToString();
                var BankDate = Request.Form["BankDate"].ToString();
                var Remarks = Request.Form["Remarks"].ToString();

                var tblBatchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(BatchId);

                if (tblBatchMaster != null)
                {
                    tblBatchMaster.STATUS = 3005;
                    tblBatchMaster.NOTE = Remarks;
                }
                sBRSEntities.SaveChanges();
                var upload = Request.Files[0];
                if (upload != null)
                {
                    

                    if (upload != null && upload.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(upload.FileName);
                        if (fileName != null)
                        {
                            var Filepath = @"C:\SendToBankDocuments";

                            if (!Directory.Exists(Filepath))
                            {
                                DirectoryInfo DocFolder = Directory.CreateDirectory(Filepath);

                            }
                            DirectoryInfo subDir = Directory.CreateDirectory(Filepath + @"\" + BatchNo);
                            var path = Path.Combine(Filepath + @"\" + BatchNo, fileName);
                            upload.SaveAs(path);


                        }


                    }
                }


            }
            catch (Exception ex)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", ex, "SendToBankController", "ProcessTransActions");
                return Json(false, JsonRequestBehavior.AllowGet);
            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CancelBatch(int BatchId, string Remarks)
        {
            return Json(sendToBankCtrlLogic.CancelBatch(BatchId, Remarks, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }
    }
}