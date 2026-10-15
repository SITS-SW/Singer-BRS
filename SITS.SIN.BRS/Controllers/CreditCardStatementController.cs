using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using ExcelDataReader;
using System.IO;
using System.Globalization;
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.Controllers
{
    public class CreditCardStatementController : Controller
    {
        private SBRSEntities db = new SBRSEntities();
        CC_StatementUploadCtrlLogic _upload = new CC_StatementUploadCtrlLogic();
        public CC_StatementUpload CC_Upload = new CC_StatementUpload();
        // GET: CreditCardStatement
        [AuthorizeUser(AccessLevel = "CreditCardStatement")]
        public ActionResult CreditCardStatement()
        {
            return View();
        }

        public JsonResult UploadCreditCardStatement()
        {
            var errorList = new ErrorModel();
            decimal totalAmount = 0;
            try
            {
                var bankAccID = int.Parse(Request.Form["bankID"].ToString());
                var fromDate = Request.Form["fromDate"].ToString();
                var toDate = Request.Form["toDate"].ToString();
                decimal DocumentTotal = decimal.Parse(Request.Form["DocumentTotal"].ToString());

                //Int32 bankAccID = Convert.ToInt32(formCollection[0].ToString());
                DateTime from_Date =Convert.ToDateTime(fromDate);
                DateTime to_Date = Convert.ToDateTime(toDate);

                if (from_Date <= to_Date)
                {
                    var upload = Request.Files[0];
                    if (upload != null)
                    {
                        var GLCodeName = db.TBL_BANKMASTER.FirstOrDefault(x => x.ID == bankAccID);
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
                            var CreditCardStatmentlist = new List<CC_StatementUpload>();
                            for (int i = 1; i <= ds.Tables[0].Rows.Count - 1; i++)
                            {
                                var CC_statement = new CC_StatementUpload();
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][0].ToString()))
                                {
                                    DateTime postDate;
                                    if (DateTime.TryParse(ds.Tables[0].Rows[i][0].ToString(), out postDate))
                                    {
                                        if (postDate >= from_Date && postDate <= to_Date)
                                        {
                                            CC_statement.PostDate = postDate;
                                        }
                                        else
                                        {
                                            errorList.ErrorStatus = 101;
                                            errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Date range found.";
                                            return Json(errorList, JsonRequestBehavior.AllowGet);
                                        }
                                    }
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Post Date format submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Post Date format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][1].ToString().Trim()))
                                    CC_statement.Branch = ds.Tables[0].Rows[i][1].ToString().Trim();
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Branch format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }

                                CC_statement.Description = ds.Tables[0].Rows[i][2].ToString().Trim();

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][3].ToString().Trim()))
                                {
                                    CC_statement.MerchantID = ds.Tables[0].Rows[i][3].ToString().Trim();
                                }
                                else
                                {
                                    CC_statement.MerchantID = string.Empty;
                                    //errorList.ErrorStatus = 101;
                                    //errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Merchant ID submitted";
                                    //return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][4].ToString()))
                                {
                                    decimal debitAmt;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][4].ToString(), out debitAmt))
                                        CC_statement.Debit_Amount = debitAmt;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Debit Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    CC_statement.Debit_Amount = 0;
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][5].ToString()))
                                {
                                    decimal creditAmt;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][5].ToString(), out creditAmt))
                                        CC_statement.Credit_Amount = creditAmt;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Credit Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    CC_statement.Credit_Amount = 0;
                                }
                                if (CC_statement.Debit_Amount == 0 && CC_statement.Credit_Amount == 0)
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = "Invalid Credit and Debit Amount";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (CC_statement.Debit_Amount == 0 && CC_statement.Credit_Amount > 0)
                                {
                                    CC_statement.Dr_Cr_Type = 1;
                                    totalAmount += CC_statement.Credit_Amount;
                                }
                                else
                                {
                                    CC_statement.Dr_Cr_Type = 2;
                                    totalAmount += -(CC_statement.Debit_Amount);
                                }

                                CC_statement.Remarks_01 = ds.Tables[0].Rows[i][6].ToString().Trim();
                                CC_statement.Remarks_02 = ds.Tables[0].Rows[i][7].ToString().Trim();

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][8].ToString()))
                                {
                                    //string str_RunningBal = string.Empty;
                                    //string str_Dr_Cr_Type = string.Empty;
                                    //string str_Amount = string.Empty;

                                    //str_RunningBal = ds.Tables[0].Rows[i][8].ToString();
                                    //if (str_RunningBal.Length > 2)
                                    //{
                                    //    str_Dr_Cr_Type = str_RunningBal.Substring(str_RunningBal.Length - 2);
                                    //    if (str_Dr_Cr_Type == "Cr" || str_Dr_Cr_Type == "Dr")
                                    //    {
                                    //        str_Amount = str_RunningBal.Remove(str_RunningBal.Length - 2);
                                    //        decimal runningBalance;
                                    //        if (decimal.TryParse(str_Amount.ToString(), out runningBalance))
                                    //            CC_statement.RunningBalance = runningBalance;
                                    //        else
                                    //        {
                                    //            errorList.ErrorStatus = 101;
                                    //            errorList.ErrorDescription =$"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Running Balance submitted";
                                    //            return Json(errorList, JsonRequestBehavior.AllowGet);
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        CC_statement.RunningBalance = 0;
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    CC_statement.RunningBalance = 0;
                                    //}

                                    decimal runningBalance;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][8].ToString(), out runningBalance))
                                        CC_statement.RunningBalance = runningBalance;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Running Balance submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    CC_statement.DocumentTotal = 0;
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription =$"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Running Balance submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                CreditCardStatmentlist.Add(CC_statement);
                            }
                            reader.Close();
                            if (errorList.ErrorStatus == 101)
                            {
                                CreditCardStatmentlist = null;
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                if (CreditCardStatmentlist.Any())
                                {
                                    var CC_list_Period = CreditCardStatmentlist.Where(x => x.PostDate >= from_Date && x.PostDate <= to_Date).ToList();
                                    if (CC_list_Period.Any())
                                    {
                                        decimal lastRunningBal = CC_list_Period.Select(x => x.RunningBalance).LastOrDefault();
                                        if (lastRunningBal == 0)
                                        {
                                            lastRunningBal = CC_list_Period.Select(x => x.Debit_Amount).LastOrDefault();
                                        }
                                        if (totalAmount != DocumentTotal)
                                        {
                                            errorList.ErrorStatus = 101;
                                            errorList.ErrorDescription = "Document total amount is not match with upload statement";
                                            return Json(errorList, JsonRequestBehavior.AllowGet);
                                        }
                                        else
                                        {
                                            bool saveStatus = _upload.UploadCreditCardStatement(CC_list_Period, bankAccID, from_Date, to_Date, User.UserId(), User.Department(), totalAmount);
                                            if (saveStatus)
                                            {
                                                bool isSetoff = _upload.CCStatementSetOff(bankAccID);
                                                errorList.ErrorStatus = 100;
                                                errorList.ErrorDescription = "Data Successfully Uploaded";
                                                return Json(errorList, JsonRequestBehavior.AllowGet);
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
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", ex, "CreditCardStatementController", "UploadCreditCardStatement");
                errorList.ErrorStatus = 101;
                errorList.ErrorDescription = "Exception error occured :";
                return Json(errorList, JsonRequestBehavior.AllowGet);
            }

            return Json(errorList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBankMasterList()
        {
            return Json(_upload.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }

        public static DateTime FormatDate(string Date)
        {

            DateTime dat = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            return dat;

        }
    }

}