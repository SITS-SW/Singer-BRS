using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SITS.SIN.BRS.BL.Controller
{
    public class DepositConfirmationCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TBL_PAYMENTMODE> GetPaymentModeList()
        {
            var list = new List<TBL_PAYMENTMODE>();

            try
            {
                list = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                return list;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DepositConfirmationCtrlLogic", "GetPaymentModeList");
                return list;
            }
        }
        public List<DepositConfirmDTO> GetDepositsList(int paymentType, int status, string fromDate, string toDate)
        {
           

            try
            {
                DateTime fromDateTime = DateTime.Parse(fromDate);
                DateTime toDateTime = DateTime.Parse(toDate);

                // LINQ with safe join on BANKID (converted to int)
                var query = sBRSEntities.TBL_DEPOSIT_CONFIRM
                    .AsEnumerable() // switch to in-memory so we can use C# functions like int.TryParse
                    .Where(d => int.TryParse(d.BANKID, out _)) // ensure BANKID is a valid number
                    .Join(sBRSEntities.TBL_BANKMASTER,
                          d => Convert.ToInt32(d.BANKID),
                          b => b.ID,
                          (d, b) => new DepositConfirmDTO
                          {
                              ID = d.ID,
                              TRANSACTIONDATE = d.TRANSACTIONDATE,
                              BANKID = d.BANKID,
                              AMOUNT = d.AMOUNT,
                              REFERENCE = d.REFERENCE,
                              ATTACHMENTURL = d.ATTACHMENTURL,
                              ISACTIVE = d.ISACTIVE,
                              APPROVALSTATUS = d.APPROVALSTATUS,
                              APPROVALREMARK = d.APPROVALREMARK,
                              STATUS = d.STATUS,
                              BRANCHCODE = d.BRANCHCODE,
                              DOCTYPE = d.DOCTYPE,
                              CREATEDBY = d.CREATEDBY,
                              CREATEDDATETIME = d.CREATEDDATETIME,
                              CREATEDLOCATION = d.CREATEDLOCATION,
                              PAYMENTMODE = d.PAYMENTMODE,
                              BANKNAME = b.NAME
                          })
                    .Where(d =>
                        d.ISACTIVE == 1 &&
                        d.PAYMENTMODE == paymentType &&
                        d.TRANSACTIONDATE >= fromDateTime &&
                        d.TRANSACTIONDATE <= toDateTime &&
                        (status == 1 || d.STATUS == status))
                    .ToList();

                return query;

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DepositConfirmationCtrlLogic", "GetDepositsList");
                return null;
            }
        }
        public object GetMsBsList(int paymentType, string date,  decimal amount, string bankId)
        {
            try
            {
                // Parse the input date string to DateTime
                DateTime baseDate = DateTime.Parse(date);

                // Adjust fromDateTime by subtracting 15 days
                DateTime fromDateTime = baseDate.AddDays(-15).Date;

                // Adjust toDateTime by adding 15 days
                DateTime toDateTime = baseDate.AddDays(15).Date.AddDays(1).AddSeconds(-1);
                var bsUploadList = new List<TBL_BSUPLOADDETAIL>();
                decimal BankId = Convert.ToDecimal( bankId);
                if (paymentType == 1)
                {
                    // Return strongly typed list of TBL_MSUPLOADDETAIL for MSUPLOAD
                    var msUploadList = sBRSEntities.TBL_MSUPLOADDETAIL
                        .Where(x => x.GROSSAMOUNT == amount && x.STATUS == 0 && (x.MCCSTATUS == null || x.MCCSTATUS == 1020 || x.MCCSTATUS == 0)
                        && x.POSTDATE >= fromDateTime && x.POSTDATE <= toDateTime)
                        .ToList(); // Get the results as a strongly typed list


                    return msUploadList; // Return the MSUPLOAD list
                }
                else
                {
                 
                    if (amount>0)
                    {
                        bsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL
                       .Where(x => x.CREDITAMOUNT == amount && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005)
                                   && x.TRANSACTIONDATE >= fromDateTime
                                   && x.TRANSACTIONDATE <= toDateTime).ToList(); // Get the results as a dynamic list
                    }
                    else
                    {
                        bsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL
                      .Where(x => x.DEBITAMOUNT == amount && x.BANKMASTERID == BankId && x.STATUS == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005)
                                  && x.TRANSACTIONDATE >= fromDateTime
                                  && x.TRANSACTIONDATE <= toDateTime).ToList(); // Get the results as a dynamic list
                    }
                    // Return dynamic list for BSUPLOAD (with selected fields)
                   

                    return bsUploadList; // Return the dynamic list
                }
            }
            catch (Exception ex)
            {
                // Log the error for debugging purposes
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "DepositConfirmationCtrlLogic", "GetDepositsList");
                return null; // Return null in case of an error
            }
        }
        public string GetImage(string filename)
        {


            //if (string.IsNullOrEmpty(filename))
            //    return null;

            //var path = ConfigurationManager.AppSettings["DepositConfirmImagePath"];
            //if (string.IsNullOrEmpty(path))
            //    throw new InvalidOperationException("Image path is not configured.");

            //if (filename.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            //{
            //    filename = filename.Substring(0, filename.LastIndexOf(".jpeg", StringComparison.OrdinalIgnoreCase)) + ".jpg";
            //}

            //string basePath = HttpContext.Current.Server.MapPath("~");
            //string physicalPath = Path.Combine(basePath, path, filename);

            //// ✅ Do NOT replace slashes here — keep it as Windows path
            //if (File.Exists(physicalPath))
            //{
            //    // ✅ Now return the virtual path (relative for <img src>)
            //    string virtualPath = "/" + path.Trim('/').Replace("\\", "/") + "/" + filename;
            //    return virtualPath.Replace("//", "/");
            //}
            //else
            //{
            //    return null;
            //}


            if (string.IsNullOrEmpty(filename))
                return null;

            var path = ConfigurationManager.AppSettings["DepositConfirmImagePath"];
            if (string.IsNullOrEmpty(path))
                throw new InvalidOperationException("Image path is not configured.");

            if (filename.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                filename = filename.Substring(0, filename.LastIndexOf(".jpeg", StringComparison.OrdinalIgnoreCase)) + ".jpg";
            }

            string basePath = HttpContext.Current.Server.MapPath("~");
            string physicalPath = Path.Combine(basePath, path, filename);

            if (File.Exists(physicalPath))
            {
                string appPath = HttpRuntime.AppDomainAppVirtualPath;
                if (!appPath.EndsWith("/")) appPath += "/";

                string virtualPath = appPath + path.Trim('/').Replace("\\", "/") + "/" + filename;
                return virtualPath.Replace("//", "/");
            }
            else
            {
                return null;
            }
            // Get the base path from the configuration
            //var path = ConfigurationManager.AppSettings["DepositConfirmImagePath"];
            //if (string.IsNullOrEmpty(path))
            //{
            //    // Handle missing path configuration (optional)
            //    throw new InvalidOperationException("Image path is not configured.");
            //}
            //// Only replace if the filename ends with .jpeg
            //if (filename.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            //{
            //    // Replace .jpeg with .jpg
            //    filename = filename.Substring(0, filename.LastIndexOf(".jpeg", StringComparison.OrdinalIgnoreCase)) + ".jpg";
            //}

            //// Build the full file path
            //// Get the base path of the server without the controller and action
            //string basePath = HttpContext.Current.Server.MapPath("~");
            //string imagePath = Path.Combine(basePath, path, filename);
            //string formattedImagePath = imagePath.Replace("\\", "/");
            //bool isExist = (File.Exists(formattedImagePath));
            //// Check if the file exists
            //if (isExist)
            //{
            //    string Path = "/" + path +"/"+ filename;
            //    return Path.Replace("\\", "/");
            //}
            //else
            //{
            //    // Return null or some other indication that the file was not found
            //    return null;
            //}


        }



        public async Task<bool> RejectDeposit(int id, string remark)
        {

            // Access the connection string from SBRSEntities context
            using (var context = new SBRSEntities()) // Your custom DbContext
            {
                try
                {
                    // Fetch the record to update from the TBL_APIREQUESTRECORDS table using LINQ
                    var recordToUpdate = context.TBL_DEPOSIT_CONFIRM
                                                .FirstOrDefault(record => record.ID == id);

                    // If record exists, update its status and message
                    if (recordToUpdate != null)
                    {
                        // Update the fields
                        recordToUpdate.APPROVALSTATUS = 50;
                        recordToUpdate.STATUS = 50;
                        recordToUpdate.APPROVALREMARK = remark;

                        // Asynchronously save changes to the database
                        await context.SaveChangesAsync();


                        Logger.LogWriter2("RejectDeposit", $"Record {id} status and message rejected successfully.", "RejectDeposit", "RejectDeposit");
                        return true;
                    }
                    else
                    {
                        
                        Logger.LogWriter2("RejectDeposit", $"Record with ID {id} not found.", "RejectDeposit", "RejectDeposit");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    // Log the error (optional)
                    Logger.LogWriter2("RejectDeposit", $"Error occurred: {ex.Message}", "RejectDeposit", "RejectDeposit");
                   return false; // Rethrow the exception to be handled elsewhere
                }
            }
        }
        public bool SaveDepositConfirmation(DateTime TransactionDate, string BankId, decimal Amount, string Reference, string AttachmentUrl, string FileName, int paymentMethod, string UserId, string BranchCode, string Department)
        {
            try
            {
                /*
                var folderPath  = ConfigurationManager.AppSettings["DepositFilePath"]; //local folder storage location get from webconfig key\

                // Save the image to the local folder
                string imagePath = Path.Combine(folderPath, FileName);
                SaveImageToFolder(AttachmentUrl, imagePath);  // Call helper method to save image
                */

                var folderPath = HttpContext.Current.Server.MapPath("~/Uploads/DepositConfirmImages"); // Get the absolute path

                // Ensure the directory exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Detect file extension from Base64 and set the correct extension
                string fileExtension = GetImageExtension(AttachmentUrl); // Get file extension dynamically
                if (string.IsNullOrEmpty(fileExtension))
                {
                    throw new Exception("Invalid image format"); // Handle unsupported formats
                }

                // Generate a unique file name with the correct extension
                string fileName = Guid.NewGuid().ToString() + fileExtension;
                string imagePath = Path.Combine(folderPath, fileName);

                // Save the image
                SaveImageToFolder(AttachmentUrl, imagePath);

                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var tblDepositConfirm = new TBL_DEPOSIT_CONFIRM
                        {
                            TRANSACTIONDATE = TransactionDate,
                            BANKID = BankId,
                            AMOUNT = Amount,
                            REFERENCE = Reference,
                            ATTACHMENTURL = fileName,//FileName,
                            ISACTIVE = 1,
                            STATUS = 0,
                            APPROVALSTATUS = 0,
                            BRANCHCODE = BranchCode,
                            DOCTYPE = Path.GetExtension(fileName)?.TrimStart('.'),
                            REQUESTDATE = DateTime.Now,
                            CREATEDBY = UserId,
                            CREATEDDATETIME = DateTime.Now,
                            CREATEDLOCATION = Department,
                            MODIFIEDBY = UserId,
                            MODIFIEDDATETIME = DateTime.Now,
                            MODIFIEDLOCATION = Department,
                            PAYMENTMODE = paymentMethod
                        };

                        sBRSEntities.TBL_DEPOSIT_CONFIRM.Add(tblDepositConfirm);
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    //catch (DbEntityValidationException dbEx)
                    //{
                    //    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    //    {
                    //        foreach (var validationError in validationErrors.ValidationErrors)
                    //        {
                    //            Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers",
                    //                            new Exception($"Validation error on Property: {validationError.PropertyName} - Error: {validationError.ErrorMessage}"),
                    //                            "DepositConfirmationCtrlLogic",
                    //                            "SaveDepositConfirmation");
                    //        }
                    //    }

                    //    transaction.Rollback();
                    //    return false;
                    //}
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "DepositConfirmationCtrlLogic", "SaveDepositConfirmation");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "DepositConfirmationCtrlLogic", "SaveDepositConfirmation");
                return false;
            }
        }
        private void SaveImageToFolder(string base64Image, string filePath)
        {
            // Remove the "data:image/png;base64," prefix if it exists
            if (base64Image.Contains(","))
            {
                base64Image = base64Image.Split(',')[1];
            }

            // Convert the remaining Base64 string to byte array
            byte[] imageBytes = Convert.FromBase64String(base64Image);

            // Save the byte array as an image to the specified file path
            File.WriteAllBytes(filePath, imageBytes);
        }

        // Function to get image file extension from Base64
        private string GetImageExtension(string base64Image)
        {
            if (base64Image.StartsWith("data:image/jpeg") || base64Image.StartsWith("data:image/jpg"))
                return ".jpg";
            if (base64Image.StartsWith("data:image/png"))
                return ".png";

            return string.Empty; // Reject unsupported formats
        }
        public List<TBL_DEPOSIT_CONFIRM> GetDepositConfirmationList()
        {
            var tblDepositConfirmList = new List<TBL_DEPOSIT_CONFIRM>();

            try
            {
                tblDepositConfirmList = sBRSEntities.TBL_DEPOSIT_CONFIRM.Where(x => x.ISACTIVE == 1).OrderByDescending(x => x.ID).ToList();
                return tblDepositConfirmList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "DepositConfirmationCtrlLogic", "GetDepositConfirmationList");
                return tblDepositConfirmList;
            }
        }
        public async Task<bool> ApproveDeposit(int id, int brsrecordId, int type,string currentUser, string currentLocation)
        {

            // Access the connection string from SBRSEntities context
            using (var context = new SBRSEntities()) // Your custom DbContext
            {
                try
                {
                   
                  

                    var statementType = "";
                    var bankid = 0;
                    DateTime transDate = DateTime.Now;
                    var docno = "";
                    decimal statenetId = 0;
                    decimal DRCRType = 0;

                    var recordToUpdate = context.TBL_DEPOSIT_CONFIRM
                                              .FirstOrDefault(record => record.ID == brsrecordId);
                    // If record exists, update its status and message
                    if (recordToUpdate != null)
                    {
                        int bank = Convert.ToInt32(recordToUpdate.BANKID);
                        var bankCode = context.TBL_BANKMASTER.Find(bank).BANKCODE;
                        var curMonth = DateTime.Now.Month;
                        var tabSerSeq = context.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == bankCode);
                        if (tabSerSeq != null)
                        {
                            if (tabSerSeq.CURMONTH == curMonth)
                            {

                            }
                            else
                            {
                                tabSerSeq.CURMONTH = curMonth;
                                tabSerSeq.SEQUENCE = 1;
                            }
                        }
                        else
                        {
                            var tBL_SERIALSEQUENCE = new TBL_SERIALSEQUENCE
                            {
                                TYPE = "TB",
                                PREFIX = bankCode,
                                SEQUENCE = 1,
                                CURMONTH = curMonth
                            };
                            context.TBL_SERIALSEQUENCE.Add(tBL_SERIALSEQUENCE);
                            context.SaveChanges();
                        }

                        var serialSeq = context.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == bankCode);


                        var POINo = bankCode + DateTime.Now.ToString("yy") + DateTime.Now.Month + serialSeq.SEQUENCE;
                        serialSeq.SEQUENCE = serialSeq.SEQUENCE + 1;
                        if (recordToUpdate.AMOUNT>0)
                        {
                            DRCRType = 1;
                        }
                        else
                        {
                            DRCRType = 2;
                        }
                        // Update the fields
                        recordToUpdate.APPROVALSTATUS = 100;
                        recordToUpdate.STATUS = 100;

                        if (type == 1)
                        {
                            statementType = "CC";
                            var msUpdate = context.TBL_MSUPLOADDETAIL
                                                    .FirstOrDefault(record => record.ID == id);
                            if (msUpdate != null)
                            {
                                statenetId = msUpdate.ID;
                                msUpdate.STATUS = 100;
                                bankid = (int)msUpdate.BANKMASTERID;
                                transDate = (DateTime)msUpdate.POSTDATE;
                                docno = msUpdate.CARDSUFFIX;
                            }
                        }
                        if (type == 2)
                        {
                            statementType = "BS";
                            var bsUpdate = context.TBL_BSUPLOADDETAIL
                                                    .FirstOrDefault(record => record.ID == id);

                            if (bsUpdate != null)
                            {
                                bsUpdate.STATUS = 100;
                                bankid = (int)bsUpdate.BANKMASTERID;
                                transDate = (DateTime)bsUpdate.TRANSACTIONDATE;
                                docno = bsUpdate.DOCUMENTNO;
                                statenetId = bsUpdate.ID;
                            }
                        }


                        var TnxBookedList = new TBL_TRANSACTIONBOOKING
                        {
                            BANKID = bankid,
                            TRANSACTIONDATE = transDate,
                            DOCUMENTNO = docno,
                            REMARK ="DC",
                            AMOUNT = recordToUpdate.AMOUNT,
                            NOTE = "DC",
                            POINO = POINo,
                            STATUS = 100,
                            ISACTIVE = 1,
                            CREATEDBY = currentUser,
                            CREATEDDATETIME = DateTime.Now,
                            CREATEDLOCATION = currentLocation,
                            MODIFIEDBY = currentUser,
                            MODIFIEDDATETIME = DateTime.Now,
                            MODIFIEDLOCATION = currentLocation,
                            DR_CR_TYPE = DRCRType,
                            STATEMENTID = statenetId,
                            STATEMENTTYPE = statementType,
                            HPBOOKINGID = recordToUpdate.ID

                        };
                        context.TBL_TRANSACTIONBOOKING.Add(TnxBookedList);

                    }
                   

                    await context.SaveChangesAsync();
                    
                    return true;

                    // Fetch the record to update from the TBL_APIREQUESTRECORDS table using LINQ
                  
                }
                catch (Exception ex)
                {
                    // Log the error (optional)
                    Logger.LogWriter2("ApproveDeposit", $"Error occurred: {ex.Message}", "ApproveDeposit", "ApproveDeposit");
                    return false; // Rethrow the exception to be handled elsewhere
                }
            }
        }
    }
    }

