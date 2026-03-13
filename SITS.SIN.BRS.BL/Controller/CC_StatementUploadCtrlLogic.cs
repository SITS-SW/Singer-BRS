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
   public class CC_StatementUploadCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public bool UploadCreditCardStatement(List<CC_StatementUpload> uploadList, int bankMasterID, DateTime? from_Date, DateTime? To_Date, string currentUser, string currentLocation,decimal totalAmount)
        {
            var success = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    var CC_UploadMaster = new TBL_CCUPLOAD_SUMMERY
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

                    sBRSEntities.TBL_CCUPLOAD_SUMMERY.Add(CC_UploadMaster);
                    sBRSEntities.SaveChanges();


                    var CC_List = new List<TBL_CCSUPLOADDETAIL>();
                    foreach (var item in uploadList)
                    {
                        if (item.Dr_Cr_Type == 1 )
                        {
                            CC_List = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.POSTDATE == item.PostDate && x.ISACTIVE ==1 && x.ISDELETE == 0 && x.MERCHANTID == item.MerchantID && x.CREDITAMOUNT == item.Credit_Amount).ToList();
                        }
                        else
                        {
                            CC_List = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.POSTDATE == item.PostDate && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.MERCHANTID == item.MerchantID && x.DEBITAMOUNT == item.Debit_Amount).ToList();
                        }
                        
                        if (!CC_List.Any())
                        {
                            var CreditCardUploadList = new TBL_CCSUPLOADDETAIL
                            {
                                BANKMASTERID = bankMasterID,
                                FROMDATE = from_Date,
                                TODATE = To_Date,
                                POSTDATE = item.PostDate,
                                MERCHANTID = item.MerchantID,
                                BRANCH = item.Branch.ToString(),
                                DESCRIPTION = item.Description,
                                DEBITAMOUNT = decimal.Round(item.Debit_Amount, 2, MidpointRounding.AwayFromZero),
                                CREDITAMOUNT = decimal.Round(item.Credit_Amount, 2, MidpointRounding.AwayFromZero),
                                RUNNING_BALANCE = decimal.Round(item.RunningBalance, 2, MidpointRounding.AwayFromZero),
                                REMARK1 = item.Remarks_01.ToString(),
                                REMARK2 = item.Remarks_02.ToString(),
                                STATUS = 0,
                                ISACTIVE = 1,
                                ISDELETE = 0,
                                CREATEDBY = currentUser,
                                CREATEDDATETIME = DateTime.Now,
                                CREATEDLOCATION = currentLocation,
                                MODIFIEDBY = currentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = currentLocation,
                                DR_CR_TYPE = item.Dr_Cr_Type,
                                MCCSTATUS = 0,
                                BMSTATUS = 0


                            };

                            sBRSEntities.TBL_CCSUPLOADDETAIL.Add(CreditCardUploadList);
                        }
                        else
                        {
                            foreach (var updateList in CC_List)
                            {
                                updateList.BRANCH = item.Branch.ToString();
                                updateList.DESCRIPTION = item.Description.ToString();
                                updateList.RUNNING_BALANCE = decimal.Round(item.RunningBalance, 2, MidpointRounding.AwayFromZero);
                                updateList.REMARK1 = item.Remarks_01.ToString();
                                updateList.REMARK2 = item.Remarks_02.ToString();
                                updateList.ISACTIVE = 1;
                                updateList.MODIFIEDBY = currentUser;
                                updateList.MODIFIEDDATETIME = DateTime.Now;
                                updateList.MODIFIEDLOCATION = currentLocation;
                            }

                        }
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CC_StatementUploadCtrlLogic", "UploadCreditCardStatement");
                    transaction.Rollback();
                    success = false;
                }
            }

            return success;
        }
        public bool CCStatementSetOff(int bankID)
        {
            bool isSetoff = false;
            List<TBL_CCSUPLOADDETAIL> listCCUpload = new List<TBL_CCSUPLOADDETAIL>();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    //listBSUpload = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.STATUS == 0 && x.CREDITAMOUNT > 0 && x.BANKMASTERID == bankID && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.DOCUMENTNO != null && x.DOCUMENTNO !="")).ToList();

                    listCCUpload = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 0 && x.CREDITAMOUNT > 0 && x.BANKMASTERID == bankID && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025) && !string.IsNullOrEmpty(x.MERCHANTID)).ToList();
                    foreach (var item in listCCUpload)
                    {
                        var listmatch = new TBL_CCSUPLOADDETAIL();
                        listmatch = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.MERCHANTID == item.MERCHANTID && x.DEBITAMOUNT == item.CREDITAMOUNT & x.STATUS == 0 && x.BANKMASTERID == bankID && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.MCCSTATUS == null || x.MCCSTATUS == 0 || x.MCCSTATUS == 1020 || x.MCCSTATUS == 1025));
                        if (listmatch != null)
                        {
                            listmatch.STATUS = 501;
                            listmatch.SETOFFID = item.ID;
                            item.STATUS = 501;
                            listmatch.BMSTATUS = 501;
                            item.BMSTATUS = 501;
                            listmatch.MCCSTATUS = 501;
                            item.MCCSTATUS = 501;
                            var BMItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == item.ID);
                            var MCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == item.ID);
                          
                            if (BMItem != null)
                            {
                                BMItem.STATUS = 501;
                            }
                            if (MCCItem != null)
                            {
                                MCCItem.STATUS = 501;
                            }
                            var NegBMItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == listmatch.ID);
                            var NegMCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == listmatch.ID);
                            if (NegBMItem != null)
                            {
                                NegBMItem.STATUS = 501;
                            }
                            if (NegMCCItem != null)
                            {
                                NegMCCItem.STATUS = 501;
                            }
                            sBRSEntities.SaveChanges();

                        }
                    }
                    transaction.Commit();
                    isSetoff = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankStatementUploadCtrlLogic", "CCStatementSetOff");
                    return isSetoff;
                }
            }
            return isSetoff;
        }
        public List<TBL_BANKMASTER> GetBankMasterList()
        {
            var tbl_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {
                tbl_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tbl_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CC_StatementUploadCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }
    }
}
