using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using ExcelDataReader;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.Controllers
{
    public class BankStatementUploadController : Controller
    {
        private SBRSEntities db = new SBRSEntities();
        BankStatementUploadCtrlLogic _upload = new BankStatementUploadCtrlLogic();
        public BankStatementUpload _bs_Details = new BankStatementUpload();
        [AuthorizeUser(AccessLevel = "BankStatementUpload")]
        // GET: BankStatementUpload
        public ActionResult BankStatementUpload()
        {
            return View();
        }

        public JsonResult UploadStatement()
        {
            var errorList = new ErrorModel();
            decimal totalAmount = 0;
            try
            {
                var bankAccID = int.Parse(Request.Form["bankID"].ToString());
                Int32 RSLID = Convert.ToInt32(Request.Form["RSL_PeriodID"].ToString());
                decimal running_Balance = decimal.Parse(Request.Form["RunningBalance"].ToString());

                var listRSL = _upload.GetRSLDatePeriod(RSLID);
                DateTime fromDate = Convert.ToDateTime(listRSL.STARTDATE.ToString());
                DateTime toDate = Convert.ToDateTime(listRSL.ENDDATE.ToString());

                if (fromDate <= toDate)
                {
                    var upload = Request.Files[0];
                    if (upload != null)
                    {
                        var GLCodeName = db.TBL_BANKMASTER.FirstOrDefault(x=> x.ID == bankAccID);

                        if (upload != null && upload.ContentLength > 0)
                        {
                            var fileName = Path.GetFileName(upload.FileName);
                            if (fileName != null)
                            {
                                    var fileDesc = fileName.Substring(0, fileName.IndexOf("."));
                                    if (fileDesc.Trim() != GLCodeName.GLCODE.Trim())
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = "File name should match with GL Code";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                var path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                                ViewBag.FileName = fileName;
                                upload.SaveAs(path);
                            }
                            // ExcelDataReader works with the binary Excel file, so it needs a FileStream
                            // to get started. This is how we avoid dependencies on ACE or Interop:
                            var stream = upload.InputStream;
                            // We return the interface, so that
                            IExcelDataReader reader = null;
                            if (upload.FileName.EndsWith(".xls"))
                            {
                                reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            }
                            else if (upload.FileName.EndsWith(".xlsx"))
                            {
                                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            }
                            else if (upload.FileName.EndsWith(".csv"))
                            {
                                reader = ExcelReaderFactory.CreateCsvReader(stream);
                            }
                            else
                            {
                                errorList.ErrorStatus = 101;
                                errorList.ErrorDescription = "This file format is not supported";
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }

                            var ds = reader.AsDataSet();
                            var value = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                {
                                    UseHeaderRow = false

                                }
                            });
                            var listBankSlip = db.TBL_BANKSLIPMASTER.Where(x => x.BANKMASTERID == bankAccID).ToList();
                            var bankStatmentlist = new List<BankStatementUpload>();
                            for (int i = 1; i <= ds.Tables[0].Rows.Count - 1; i++)
                            {
                                var bank_statement = new BankStatementUpload();
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][0].ToString()))
                                {
                                    DateTime TnxDate;
                                    if (DateTime.TryParse(ds.Tables[0].Rows[i][0].ToString(), out TnxDate))
                                        bank_statement.Transaction_Date = TnxDate;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                    
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Transaction Date format submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Transaction Date format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][1].ToString().Trim()))
                                    bank_statement.Branch = ds.Tables[0].Rows[i][1].ToString().Trim();
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][1].ToString()} Row {(i + 1).ToString()}: Invalid Branch format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][2].ToString().Trim()))
                                {
                                    bank_statement.Description = ds.Tables[0].Rows[i][2].ToString().Trim();
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][3].ToString().Trim()))
                                    bank_statement.DocumentNo = ds.Tables[0].Rows[i][3].ToString().Trim();
                                else
                                {
                                    bank_statement.DocumentNo = string.Empty;
                                    //errorList.ErrorStatus = 101;
                                    //errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][3].ToString()} Row {(i + 1).ToString()}: Invalid Document No format submitted";
                                    //return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][4].ToString()))
                                {
                                    decimal debitAmt;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][4].ToString(), out debitAmt))
                                        bank_statement.Debit_Amount = debitAmt;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][4].ToString()} Row {(i + 1).ToString()}: Invalid Debit Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    bank_statement.Debit_Amount = 0;
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][5].ToString()))
                                {
                                    decimal creditAmt;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][5].ToString(), out creditAmt))
                                        bank_statement.Credit_Amount = creditAmt;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][5].ToString()} Row {(i + 1).ToString()}: Invalid Credit Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    bank_statement.Credit_Amount = 0;
                                }
                                if (bank_statement.Debit_Amount == 0 && bank_statement.Credit_Amount == 0)
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = "Invalid Credit and Debit Amount";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (bank_statement.Debit_Amount == 0 && bank_statement.Credit_Amount > 0)
                                {
                                    bank_statement.Dr_Cr_Type = 1;
                                    totalAmount += bank_statement.Credit_Amount;
                                }
                                else
                                {
                                    bank_statement.Dr_Cr_Type = 2;
                                    totalAmount += -(bank_statement.Debit_Amount);
                                }

                                bank_statement.Remarks_01 = ds.Tables[0].Rows[i][6].ToString().Trim();
                                bank_statement.Remarks_02 = ds.Tables[0].Rows[i][7].ToString().Trim();
                                bank_statement.Remarks_03 = ds.Tables[0].Rows[i][8].ToString().Trim();
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][9].ToString()))
                                {
                                    decimal runningBalance;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][9].ToString(), out runningBalance))
                                        bank_statement.Running_Balance = runningBalance;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][9].ToString()} Row {(i + 1).ToString()}: Invalid Running Balance submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    bank_statement.Running_Balance = 0;
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][9].ToString()} Row {(i + 1).ToString()}: Invalid Running Balance submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                bank_statement.Site_ID = "0";
                                if (bank_statement.DocumentNo != "")
                                {
                                    foreach (var item in listBankSlip)
                                    {
                                        int start_No =0, end_No = 0,document_No =0, startNo =0, endNo =0, documentNo = 0;
                                        if (int.TryParse(item.STARTNO.ToString(), out start_No))
                                        {
                                            startNo = start_No;
                                        }
                                        if (int.TryParse(item.ENDNO.ToString(), out end_No))
                                        {
                                            endNo = end_No;
                                        }

                                        if (int.TryParse(bank_statement.DocumentNo.ToString(), out documentNo))
                                        {
                                            document_No = documentNo;
                                        }

                                        if (startNo > 0 && endNo > 0)
                                        {
                                            if (startNo <= document_No && endNo >= document_No)
                                            {

                                                //bank_statement.Site_ID = db.TBL_BANKSLIPMASTER.FirstOrDefault(x => Convert.ToInt32(x.STARTNO) >= startNo && Convert.ToInt32(x.ENDNO) <= endNo).SITEMASTERID.ToString();
                                                bank_statement.Site_ID = item.SITEMASTERID.ToString();
                                                break;
                                            }
                                        }
                                    }
                                }

                                bankStatmentlist.Add(bank_statement);
                            }
                            reader.Close();
                            if (errorList.ErrorStatus == 101)
                            {
                                bankStatmentlist = null;
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                if (bankStatmentlist.Any())
                                {
                                    var islessRSLPeriod = bankStatmentlist.Where(x => x.Transaction_Date < fromDate);
                                    if (islessRSLPeriod.Any())
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = "Invalid Date range found against RSL Period";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                    var isgreaterRSLPeriod = bankStatmentlist.Where(x => x.Transaction_Date > toDate);
                                    if (isgreaterRSLPeriod.Any())
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = "Invalid Date range found against RSL Period";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                    var BsListRSL_Period = bankStatmentlist.Where(x => x.Transaction_Date >= fromDate && x.Transaction_Date <= toDate).ToList();
                                    if (BsListRSL_Period.Any())
                                    {
                                        decimal lastRunningValue = BsListRSL_Period.Select(x => x.Running_Balance).LastOrDefault();
                                        decimal amt = 0;
                                        var listLstUpload = _upload.GetLastStatementUploadDtlls(bankAccID);
                                        if (listLstUpload != null)
                                        {
                                            amt = Convert.ToDecimal(listLstUpload.BALANCE_AMOUNT.ToString());
                                        }
                                        else
                                        {
                                            amt = 0;
                                        }
                                        var totalBalanceAmount = amt + totalAmount;
                                        if (totalBalanceAmount != running_Balance)
                                        {
                                            errorList.ErrorStatus = 101 ;
                                            errorList.ErrorDescription = "Running Balance is not match with upload statement" + totalBalanceAmount + " "+ running_Balance;
                                            return Json(errorList, JsonRequestBehavior.AllowGet);
                                        }
                                        else
                                        {
                                            bool saveStatus = _upload.UploadBankStatement(BsListRSL_Period, bankAccID, RSLID, User.UserId(), User.Department(), totalBalanceAmount, totalAmount);
                                            if (saveStatus)
                                            {
                                                bool isSetoff = _upload.BankStatementSetOff(bankAccID);
                                                if (isSetoff)
                                                {
                                                    errorList.ErrorStatus = 100;
                                                    errorList.ErrorDescription = "Data Successfully Uploaded";
                                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                                }
                                                else
                                                {
                                                    errorList.ErrorStatus = 100;
                                                    errorList.ErrorDescription = "Data Successfully Uploaded";
                                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                                }
                                                //Audit Log
                                            }
                                            else
                                            {
                                                errorList.ErrorStatus = 101;
                                                errorList.ErrorDescription = "Data Upload Failed !";
                                                return Json(errorList, JsonRequestBehavior.AllowGet);
                                                //Audit Log
                                            }

                                        }

                                    }
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = "No records found for relevent date period.";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                            }
                        }
                        else
                        {
                            errorList.ErrorStatus = 101;
                            errorList.ErrorDescription = "Please Upload Your file";
                            return Json(errorList, JsonRequestBehavior.AllowGet);

                        }
                    }
                    else
                    {
                        errorList.ErrorStatus = 101;
                        errorList.ErrorDescription = "Please Upload Your file";
                        return Json(errorList, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    errorList.ErrorStatus = 101;
                    errorList.ErrorDescription = "From Date should be greater than or equal ToDate.";
                    return Json(errorList, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", ex, "BankStatementUploadController", "UploadStatement");
                errorList.ErrorStatus = 101;
                errorList.ErrorDescription = "Exception error occured :";
                return Json(errorList, JsonRequestBehavior.AllowGet);
            }

            return Json(errorList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBankMasterList()
        {
            return Json(_upload.GetBankAccount(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRSLPeriodList()
        {
            return Json(_upload.GetRSLPeriod(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLastStatementUploadDtlls(string ID)
        {
            return Json(_upload.GetLastStatementUploadDtlls(Convert.ToInt32(ID)), JsonRequestBehavior.AllowGet);
        }
    }
}