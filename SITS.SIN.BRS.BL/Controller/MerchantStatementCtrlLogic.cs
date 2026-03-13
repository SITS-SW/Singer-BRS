using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.BL.Models;
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.BL.Controller
{
    public class MerchantStatementCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public bool UploadMechantStatement(List<MerchantStatementUpload> uploadList, int bankMasterID, DateTime? from_Date,DateTime?To_Date, string currentUser, string currentLocation, decimal totalAmount)
        {
            var success = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction()) 
            {
                try
                {
                    var MS_UploadMaster = new TBL_MSUPLOAD_SUMMERY
                    {
                        BANK_ID = bankMasterID,
                        GL_ACCOUNT_CODE = "",
                        UPLOAD_DATE = DateTime.Now,
                        BALANCE_AMOUNT = 0,
                        AMOUNT = totalAmount,
                        CREATED_BY = currentUser,
                        CREATED_DATETIME = DateTime.Now,
                        CREATED_LOCATION = currentLocation

                    };

                    sBRSEntities.TBL_MSUPLOAD_SUMMERY.Add(MS_UploadMaster);
                    sBRSEntities.SaveChanges();

                    foreach (var item in uploadList)
                    {

                        //var merchantList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.AUTHCODE == item.AuthCode).ToList();
                        //if (!merchantList.Any())
                        //{
                            var merchanUploadList = new TBL_MSUPLOADDETAIL
                            {
                                BANKMASTERID = bankMasterID,
                                FROMDATE = from_Date,
                                TODATE = To_Date,
                                POSTDATE = item.PostDate,
                                MERCHANTID = item.MerchantID,
                                BRANCH = item.Branch.ToString(),
                                CARDNUMBER = item.Card_Number,
                                AUTHCODE = item.AuthCode,
                                CARDSUFFIX = item.Card_Suffix.ToString(),
                                EXPCODE = item.Exp_Code.ToString(),
                                TRANSACTIONDATE = item.TransactionDate,
                                GROSSAMOUNT = decimal.Round(item.GrossAmount, 2, MidpointRounding.AwayFromZero),
                                COMMISIONAMOUNT = decimal.Round(item.CommisionAmount, 2, MidpointRounding.AwayFromZero),
                                NETAMOUNT = decimal.Round(item.NetAmount, 2, MidpointRounding.AwayFromZero),
                                BATCHNO = item.BatchNo.ToString(),
                                REMARKS = item.Remarks.ToString(),
                                STATUS = 0,
                                CREDITCARDMATCHSTATUS = "M",
                                ISACTIVE = 1,
                                ISDELETE= 0,
                                CREATEDBY = currentUser,
                                CREATEDDATETIME = DateTime.Now,
                                CREATEDLOCATION = currentLocation,
                                MODIFIEDBY = currentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = currentLocation,
                                SITEID = item.SiteID,
                                MCCSTATUS = 0



                            };

                            sBRSEntities.TBL_MSUPLOADDETAIL.Add(merchanUploadList);

                        //}
                        //else
                        //{
                        //    foreach (var updateList in merchantList)
                        //    {
                        //        updateList.BANKMASTERID = bankMasterID;
                        //        updateList.FROMDATE = from_Date;
                        //        updateList.TODATE = To_Date;
                        //        updateList.POSTDATE = item.PostDate;
                        //        updateList.MERCHANTID = item.MerchantID;
                        //        updateList.BRANCH = item.Branch.ToString();
                        //        updateList.CARDNUMBER = item.Card_Number;
                        //        updateList.AUTHCODE = item.AuthCode;
                        //        updateList.CARDSUFFIX = item.Card_Suffix.ToString();
                        //        updateList.EXPCODE = item.Exp_Code.ToString();
                        //        updateList.TRANSACTIONDATE = item.TransactionDate;
                        //        updateList.GROSSAMOUNT = decimal.Round(item.GrossAmount, 2, MidpointRounding.AwayFromZero);
                        //        updateList.COMMISIONAMOUNT = decimal.Round(item.CommisionAmount, 2, MidpointRounding.AwayFromZero);
                        //        updateList.NETAMOUNT = decimal.Round(item.NetAmount, 2, MidpointRounding.AwayFromZero);
                        //        updateList.BATCHNO = item.BatchNo.ToString();
                        //        updateList.REMARKS = item.Remarks.ToString();
                        //        updateList.STATUS = 0;
                        //        updateList.CREDITCARDMATCHSTATUS = "MS";
                        //        updateList.ISACTIVE = 1;
                        //        updateList.MODIFIEDBY = currentUser;
                        //        updateList.MODIFIEDDATETIME = DateTime.Now;
                        //        updateList.MODIFIEDLOCATION = currentLocation;
                        //    }
                        //}


                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantStatementCtrlLogic", "UploadMechantStatement");
                    transaction.Rollback();
                    success = false;
                }
            }

            return success;
        }

        public bool MSStatementSetOff(int bankID)
        {
            bool isSetoff = false;
            List<TBL_MSUPLOADDETAIL> listMSUpload = new List<TBL_MSUPLOADDETAIL>();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    //listBSUpload = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.STATUS == 0 && x.CREDITAMOUNT > 0 && x.BANKMASTERID == bankID && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.DOCUMENTNO != null && x.DOCUMENTNO !="")).ToList();

                    listMSUpload = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 0 && x.GROSSAMOUNT < 0 && x.BANKMASTERID == bankID  && !string.IsNullOrEmpty(x.CARDSUFFIX)).OrderByDescending(x=> x.POSTDATE).ToList();
                    foreach (var item in listMSUpload)
                    {
                        var gAmount = item.GROSSAMOUNT * -1;
                        var nAmount = item.NETAMOUNT * -1;
                        var listmatch = new TBL_MSUPLOADDETAIL();
                        listmatch = sBRSEntities.TBL_MSUPLOADDETAIL.OrderByDescending(x=> x.POSTDATE).FirstOrDefault(x => x.CARDSUFFIX == item.CARDSUFFIX && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.MERCHANTID == item.MERCHANTID && x.GROSSAMOUNT == gAmount && x.NETAMOUNT == nAmount && x.STATUS == 0 && x.BANKMASTERID == bankID && x.POSTDATE <= item.POSTDATE);
                        if (listmatch != null)
                        {
                            listmatch.STATUS = 502;
                            item.STATUS = 502;
                            item.SETOFFID = listmatch.ID;
                            sBRSEntities.SaveChanges();

                        }
                    }
                    transaction.Commit();
                    isSetoff = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "MerchantStatementCtrlLogic", "MSStatementSetOff");
                    return isSetoff;
                }
            }
            return isSetoff;
        }
    }
}
