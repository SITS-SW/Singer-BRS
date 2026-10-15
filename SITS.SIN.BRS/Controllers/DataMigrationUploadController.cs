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
    public class DataMigrationUploadController : Controller
    {
        private SBRSEntities db = new SBRSEntities();
        DataMigrationUploadLogicCtrl _upload = new DataMigrationUploadLogicCtrl();
        // GET: DataMigrationUpload
        [AuthorizeUser(AccessLevel = "CashBookUpload")]
        public ActionResult DataMigrationUpload()
        {
            return View();

        }
        public JsonResult UploadStatement()
        {
            var errorList = new ErrorModel();
            try
            {
                var upload = Request.Files[0];
                if (upload != null)
                {
                    if (upload != null && upload.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(upload.FileName);
                        if (fileName != null)
                        {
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
                        var DataMigrationlist = new List<DataMigrationUploadList>();
                        for (int i = 1; i <= ds.Tables[0].Rows.Count - 1; i++)
                        {
                            var DM_statement = new DataMigrationUploadList();
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][2].ToString().Trim()))
                            {
                                DM_statement.Cashbook_ID = ds.Tables[0].Rows[i][2].ToString().Trim();
                                //string TnxType = string.Empty;
                                //TnxType = ds.Tables[0].Rows[i][2].ToString().Trim();
                                //if (TnxType == "BS")
                                //{
                                //    DM_statement.TransactionTypeID = 3;
                                //}
                                //else if (TnxType == "CREDIT CARD")
                                //{
                                //    DM_statement.TransactionTypeID = 1;
                                //}
                                //else if (TnxType == "CHECK")
                                //{
                                //    DM_statement.TransactionTypeID = 2;
                                //}
                                //else
                                //{
                                //    DM_statement.TransactionTypeID = 4;
                                //}
                            }
                            else
                            {
                                errorList.ErrorStatus = 101;
                                errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][2].ToString()} Row {i.ToString()}: Invalid CashBook id ";
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][3].ToString().Trim()))
                                DM_statement.From_Date = ds.Tables[0].Rows[i][3].ToString().Trim();
                            else
                            {
                                DM_statement.From_Date = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][4].ToString().Trim()))
                                DM_statement.To_Date = ds.Tables[0].Rows[i][4].ToString().Trim();
                            else
                            {
                                DM_statement.To_Date = string.Empty;
                            }


                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][5].ToString().Trim()))
                            {
                                DM_statement.Transaction_Type = ds.Tables[0].Rows[i][5].ToString().Trim();
                            }
                            else
                            {
                                DM_statement.Transaction_Type = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][6].ToString().Trim()))
                                DM_statement.VoucherNo = ds.Tables[0].Rows[i][6].ToString().Trim();
                            else
                            {
                                DM_statement.VoucherNo = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][7].ToString().Trim()))
                                DM_statement.Voucher_Type = ds.Tables[0].Rows[i][7].ToString().Trim();
                            else
                            {
                                DM_statement.Voucher_Type = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][8].ToString().Trim()))
                                DM_statement.Seriesid = ds.Tables[0].Rows[i][8].ToString().Trim();
                            else
                            {
                                DM_statement.Seriesid = string.Empty;
                            }

                            //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][6].ToString().Trim()))
                            //{
                            //    string DocType = string.Empty;
                            //    DocType = ds.Tables[0].Rows[i][6].ToString().Trim();
                            //    if (DocType == "BS")
                            //    {
                            //        DM_statement.TransactionTypeID = 3;
                            //    }
                            //    else if (DocType == "CREDIT CARD")
                            //    {
                            //        DM_statement.TransactionTypeID = 1;
                            //    }
                            //    else if (DocType == "CHECK")
                            //    {
                            //        DM_statement.TransactionTypeID = 2;
                            //    }
                            //    else
                            //    {
                            //        DM_statement.TransactionTypeID = 4;
                            //    }
                            //}
                            //else
                            //{
                            //    errorList.ErrorStatus = 101;
                            //    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][6].ToString()} Row {i.ToString()}: Invalid Document Type format ";
                            //    return Json(errorList, JsonRequestBehavior.AllowGet);
                            //}



                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][9].ToString().Trim()))
                                DM_statement.DocumentType = ds.Tables[0].Rows[i][9].ToString().Trim();
                            else
                            {
                                errorList.ErrorStatus = 101;
                                errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][9].ToString()} Row {i.ToString()}: Invalid Document Type format submitted";
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][10].ToString().Trim()))
                                DM_statement.DocumentNo = ds.Tables[0].Rows[i][10].ToString().Trim();
                            else
                            {
                                errorList.ErrorStatus = 101;
                                errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][10].ToString()} Row {i.ToString()}: Invalid Document No format submitted";
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][11].ToString()))
                            {
                                decimal amount;
                                if (decimal.TryParse(ds.Tables[0].Rows[i][11].ToString(), out amount))
                                    DM_statement.Amount = amount;
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][11].ToString()} Row {i.ToString()}: Invalid Amount submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                            }
                            else
                            {
                                DM_statement.Amount = 0;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][12].ToString()))
                            {
                                DateTime TnxDate;
                                if (DateTime.TryParse(ds.Tables[0].Rows[i][12].ToString(), out TnxDate))
                                    DM_statement.TransActionDate = TnxDate;
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][12].ToString()} Row {i.ToString()}: Invalid Transaction Date format submitted";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                            }
                            else
                            {
                                errorList.ErrorStatus = 101;
                                errorList.ErrorDescription = $"Field:{ds.Tables[0].Rows[0][12].ToString()} Row {i.ToString()}: Invalid Transaction Date format submitted";
                                return Json(errorList, JsonRequestBehavior.AllowGet);
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][13].ToString().Trim()))
                                DM_statement.Customer_ID = ds.Tables[0].Rows[i][13].ToString().Trim();
                            else
                            {
                                DM_statement.Customer_ID = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][14].ToString().Trim()))
                            {
                                string siteCode = string.Empty;
                                siteCode = ds.Tables[0].Rows[i][14].ToString().Trim();
                                DM_statement.Site_ID = siteCode.ToString();
                            }
                            else
                            {
                                DM_statement.Site_ID = string.Empty;
                            }

                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][15].ToString().Trim()))
                                DM_statement.Site_Name = ds.Tables[0].Rows[i][15].ToString().Trim();
                            else
                            {
                                DM_statement.Site_Name = string.Empty;
                            }
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][16].ToString().Trim()))
                                DM_statement.Referance = ds.Tables[0].Rows[i][16].ToString().Trim();
                            else
                            {
                                DM_statement.Referance = string.Empty;
                            }
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i][17].ToString().Trim()))
                                DM_statement.Remarks = ds.Tables[0].Rows[i][17].ToString().Trim();
                            else
                            {
                                DM_statement.Remarks = string.Empty;
                            }

                            DataMigrationlist.Add(DM_statement);
                        }
                        reader.Close();
                        if (errorList.ErrorStatus == 101)
                        {
                            DataMigrationlist = null;
                            return Json(errorList, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            if (DataMigrationlist.Any())
                            {
                                bool saveStatus = _upload.UploadDataMigrationsStatement(DataMigrationlist, User.UserId(), User.Department());
                                if (saveStatus)
                                {
                                    errorList.ErrorStatus = 100;
                                    errorList.ErrorDescription = "Data Successfully Uploaded";
                                    return Json(errorList, JsonRequestBehavior.AllowGet);
                                }
                                else
                                {
                                    errorList.ErrorStatus = 101;
                                    errorList.ErrorDescription = "Data Upload Failed !";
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
            catch (Exception ex)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", ex, "DataMigrationUpload", "UploadStatement");
                errorList.ErrorStatus = 101;
                errorList.ErrorDescription = "Exception error occured :";
                return Json(errorList, JsonRequestBehavior.AllowGet);
            }

            return Json(errorList, JsonRequestBehavior.AllowGet);
        }
    }
}