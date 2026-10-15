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
    public class MerchantStatementController : Controller
    {
        private SBRSEntities db = new SBRSEntities();
        MerchantStatementCtrlLogic _upload = new MerchantStatementCtrlLogic();
        public MerchantStatementUpload _ms_Details = new MerchantStatementUpload();
        // GET: MerchantStatement
        [AuthorizeUser(AccessLevel = "MerchantStatement")]
        public ActionResult MerchantStatement()
        {
            return View();
        }

        public JsonResult UploadMerchantStatement()
        {
            var errorList = new ErrorModel();
            decimal totalAmount = 0;
            decimal totGrossAmt = 0;
            decimal totComAmt = 0;
            try
            {
                var bankAccID = int.Parse(Request.Form["bankID"]);
                var fromDate = Request.Form["fromDate"].ToString();
                var toDate = Request.Form["toDate"].ToString();
                decimal DocumentTotal = decimal.Parse(Request.Form["DocumentTotal"].ToString());
                DateTime from_Date = Convert.ToDateTime(fromDate);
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
                            var MerchantStatmentlist = new List<MerchantStatementUpload>();
                            for (int i = 1; i <= ds.Tables[0].Rows.Count - 1; i++)
                            {
                                var Merchant_statement = new MerchantStatementUpload();
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][0].ToString()))
                                {
                                    DateTime postDate;
                                    DateTime transDate;
                                    if (DateTime.TryParse(ds.Tables[0].Rows[i][0].ToString(), out postDate))
                                    {
                                        if (postDate >= from_Date && postDate <= to_Date)
                                        {
                                            Merchant_statement.PostDate = postDate;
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
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid PostDate format found.";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                    if (!DateTime.TryParse(ds.Tables[0].Rows[i][6].ToString(), out transDate))
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][6].ToString()} Row {(i + 1).ToString()}: Invalid Trans Date format found.";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                    else
                                    {
                                        if (transDate > postDate)
                                        {
                                            errorList.ErrorStatus = 101;
                                            errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][6].ToString()} Row {(i + 1).ToString()}: Invalid Trans Date found.";
                                            return Json(errorList, JsonRequestBehavior.AllowGet);
                                        }

                                    }
                                   
                                }

                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Post Date format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][1].ToString().Trim()))
                                    Merchant_statement.MerchantID = ds.Tables[0].Rows[i][1].ToString().Trim();
                                else
                                {
                                    Merchant_statement.MerchantID = string.Empty;
                                    //errorList.ErrorStatus = 101;
                                    //errorList.ErrorDescription =$"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Merchant ID format submitted";
                                    //return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                              
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][2].ToString().Trim()))
                                {
                                    Merchant_statement.Branch = ds.Tables[0].Rows[i][2].ToString().Trim();
                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Merchant Name submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][3].ToString().Trim()))
                                {
                                    Merchant_statement.Card_Suffix = ds.Tables[0].Rows[i][3].ToString().Trim();
                                    if (Merchant_statement.Card_Suffix.Length < 4)
                                    {
                                        Merchant_statement.Card_Suffix = Merchant_statement.Card_Suffix.PadLeft(4, '0');
                                    }
                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Card Suffix format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][4].ToString()))
                                {
                                    decimal grossAmt;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][4].ToString(), out grossAmt))
                                        Merchant_statement.GrossAmount = grossAmt;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Gross Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    Merchant_statement.GrossAmount = 0;
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Gross Amount submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][5].ToString()))
                                {
                                    Merchant_statement.AuthCode = ds.Tables[0].Rows[i][5].ToString().Trim();

                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid AuthCode submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][6].ToString()))
                                {
                                    DateTime tnxDate;
                                    if (DateTime.TryParse(ds.Tables[0].Rows[i][6].ToString(), out tnxDate))
                                        Merchant_statement.TransactionDate = tnxDate;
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
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][7].ToString()))
                                {
                                    Merchant_statement.Card_Number = ds.Tables[0].Rows[i][7].ToString().Trim();

                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Card Number submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][8].ToString()))
                                {
                                    decimal commistionAmt;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][8].ToString(), out commistionAmt))
                                        Merchant_statement.CommisionAmount = commistionAmt;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Commistion Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    Merchant_statement.CommisionAmount = 0;
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Commistion Amount submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }

                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][9].ToString()))
                                {
                                    decimal netAmount;
                                    if (decimal.TryParse(ds.Tables[0].Rows[i][9].ToString(), out netAmount))
                                        Merchant_statement.NetAmount = netAmount;
                                    else
                                    {
                                        errorList.ErrorStatus = 101;
                                        errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Net Amount submitted";
                                        return Json(errorList, JsonRequestBehavior.AllowGet);
                                    }
                                }
                                else
                                {
                                    Merchant_statement.NetAmount = 0;
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Net Amount submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][10].ToString()))
                                {
                                    Merchant_statement.Exp_Code = ds.Tables[0].Rows[i][10].ToString().Trim();
                                }
                                else
                                {
                                    Merchant_statement.Exp_Code = string.Empty;
                                    //errorList.ErrorStatus = 101;
                                    //errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][0].ToString()} Row {(i + 1).ToString()}: Invalid Expire Code submitted";
                                    //return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                Merchant_statement.BatchNo = ds.Tables[0].Rows[i][11].ToString().Trim();
                                Merchant_statement.Remarks = ds.Tables[0].Rows[i][12].ToString().Trim();

                                totalAmount += Merchant_statement.NetAmount;
                                totGrossAmt += Merchant_statement.GrossAmount;
                                totComAmt += Merchant_statement.CommisionAmount;

                                var TBL_MERCHANTIDMASTER = db.TBL_MERCHANTIDMASTER.FirstOrDefault(x => x.MERCHANTID == Merchant_statement.MerchantID);
                                if (TBL_MERCHANTIDMASTER != null)
                                {
                                    Merchant_statement.SiteID = Convert.ToInt32(TBL_MERCHANTIDMASTER.SITEID);
                                }
                                else
                                {
                                    Merchant_statement.SiteID = 0;
                                }

                                MerchantStatmentlist.Add(Merchant_statement);
                            }
                            reader.Close();
                            if (errorList.ErrorStatus == 101)
                            {
                                MerchantStatmentlist = null;
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                if (MerchantStatmentlist.Any())
                                {
                                    var MerchanrList_Period = MerchantStatmentlist.Where(x => x.PostDate >= from_Date && x.PostDate <= to_Date).ToList();
                                    if (MerchanrList_Period.Any())
                                    {
                                        //decimal totGrossAmt = MerchanrList_Period.Select(x => x.GrossAmount).LastOrDefault();
                                        //decimal toComAmt = MerchanrList_Period.Select(x => x.CommisionAmount).LastOrDefault();
                                        decimal totalNetAmt = MerchanrList_Period.Select(x => x.NetAmount).LastOrDefault();

                                        //totGrossAmt += Merchant_statement.GrossAmount;
                                        //totComAmt += Merchant_statement.CommisionAmount;

                                        decimal docTOt = totGrossAmt - totComAmt;
                                        if (docTOt != DocumentTotal)
                                        {
                                            errorList.ErrorStatus = 101;
                                            errorList.ErrorDescription = "Document total amount is not match with upload statement";
                                            return Json(errorList, JsonRequestBehavior.AllowGet);
                                        }
                                        else
                                        {
                                            bool saveStatus = _upload.UploadMechantStatement(MerchanrList_Period, bankAccID, from_Date, to_Date, User.UserId(), User.Department(), totalAmount);
                                            if (saveStatus)
                                            {
                                                bool isSetoff = _upload.MSStatementSetOff(bankAccID);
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
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", ex, "MerchantStatementController", "UploadMerchantStatement");
                errorList.ErrorStatus = 101;
                errorList.ErrorDescription = "Exception error occured :";
                return Json(errorList, JsonRequestBehavior.AllowGet);
            }

            return Json(errorList, JsonRequestBehavior.AllowGet);
        }

        public static DateTime FormatDate(string Date)
        {
            DateTime dat = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            return dat;
        }
    }
}