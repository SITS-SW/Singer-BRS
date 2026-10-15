using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.BL.Models;
using SITS.EKR.Logic.Utility;
using Oracle.DataAccess.Client;
using System.Data;
using SITS.SIN.BRS.Utility.Utility;
namespace SITS.SIN.BRS.BL.Controller
{
    public class BankStatementUploadCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public bool UploadBankStatement(List<BankStatementUpload> uploadList,int bankMasterID,int RSL_PeriodID, string currentUser, string currentLocation,decimal totalAmount,decimal CurrenttotalAmount)
        {
            var success = false;
            //bool isExist = false;
            using (var transaction = sBRSEntities.Database.BeginTransaction()) 
            {
                try
                {
                    var BS_UploadMaster = new TBL_BSUPLOAD_SUMMERY
                    {
                        BANK_ID = bankMasterID,
                        GL_ACCOUNT_CODE = "",
                        UPLOAD_DATE = DateTime.Now,
                        BALANCE_AMOUNT = totalAmount,
                        CREATED_BY = currentUser,
                        CREATED_DATETIME =DateTime.Now,
                        CREATED_LOCATION = currentLocation,
                        AMOUNT = CurrenttotalAmount
                    };

                    sBRSEntities.TBL_BSUPLOAD_SUMMERY.Add(BS_UploadMaster);
                    sBRSEntities.SaveChanges();


                    foreach (var item in uploadList)
                    {
                        //var bs_List = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.DOCUMENTNO == item.DocumentNo && x.DR_CR_TYPE == item.Dr_Cr_Type).ToList();
                        ////isExist = IsAlreadyExist(item.DocumentNo,item.Dr_Cr_Type);
                        //if (!bs_List.Any())
                        //{
                            var bsUploadList = new TBL_BSUPLOADDETAIL
                            {
                                BANKMASTERID = bankMasterID,
                                RSLPERIODID = RSL_PeriodID,
                                UPLOADDATE = DateTime.Now,
                                TRANSACTIONDATE = item.Transaction_Date,
                                DOCUMENTNO = item.DocumentNo,
                                BRANCH = item.Branch.ToString(),
                                DESCRIPTION = item.Description,
                                DEBITAMOUNT = decimal.Round(item.Debit_Amount, 2, MidpointRounding.AwayFromZero),
                                CREDITAMOUNT = decimal.Round(item.Credit_Amount, 2, MidpointRounding.AwayFromZero),
                                RUNNINGBALANCE = decimal.Round(item.Running_Balance, 2, MidpointRounding.AwayFromZero),
                                REMARKS01 = item.Remarks_01.ToString(),
                                REMARKS02 = item.Remarks_02.ToString(),
                                REMARKS03 = item.Remarks_03.ToString(),
                                STATUS = 0,
                                MERCHANTMATCHSTATUS = "M",
                                ISACTIVE = 1,
                                ISDELETE=0,
                                CREATEDBY = currentUser,
                                CREATEDDATETIME = DateTime.Now,
                                CREATEDLOCATION = currentLocation,
                                MODIFIEDBY = currentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = currentLocation,
                                DR_CR_TYPE = item.Dr_Cr_Type,
                                SITE_ID = item.Site_ID,
                                BMSTATUS = 0
                            };

                            sBRSEntities.TBL_BSUPLOADDETAIL.Add(bsUploadList);
                        //}
                        //else
                        //{
                        //    foreach (var updateList in bs_List)
                        //    {
                        //        updateList.TRANSACTIONDATE = item.Transaction_Date;
                        //        updateList.DOCUMENTNO = item.DocumentNo.ToString();
                        //        updateList.BRANCH = item.Branch.ToString();
                        //        updateList.DESCRIPTION = item.Description;
                        //        updateList.DEBITAMOUNT = decimal.Round(item.Debit_Amount, 2, MidpointRounding.AwayFromZero);
                        //        updateList.CREDITAMOUNT = decimal.Round(item.Credit_Amount, 2, MidpointRounding.AwayFromZero);
                        //        updateList.RUNNINGBALANCE = decimal.Round(item.Running_Balance, 2, MidpointRounding.AwayFromZero);
                        //        updateList.REMARKS01 = item.Remarks_01.ToString();
                        //        updateList.REMARKS02 = item.Remarks_02.ToString();
                        //        updateList.REMARKS03 = item.Remarks_03.ToString();
                        //        updateList.STATUS = 0;
                        //        updateList.ISACTIVE = 1;
                        //        updateList.MODIFIEDBY = currentUser;
                        //        updateList.MODIFIEDDATETIME = DateTime.Now;
                        //        updateList.MODIFIEDLOCATION = currentLocation;
                        //        updateList.DR_CR_TYPE = item.Dr_Cr_Type;
                        //    }
                        //}
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankStatementUploadCtrlLogic", "UploadBankStatement");
                    transaction.Rollback();
                    success = false;
                }
            }

            return success;
        }

        public bool  BankStatementSetOff(int bankID)
        {
            bool isSetoff = false;
            List<TBL_BSUPLOADDETAIL> listBSUpload = new List<TBL_BSUPLOADDETAIL>();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    //listBSUpload = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.STATUS == 0 && x.CREDITAMOUNT > 0 && x.BANKMASTERID == bankID && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && (x.DOCUMENTNO != null && x.DOCUMENTNO !="")).ToList();

                    listBSUpload = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 0 && x.CREDITAMOUNT > 0 && x.BANKMASTERID == bankID && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010) && !string.IsNullOrEmpty(x.DOCUMENTNO)).ToList();
                    foreach (var item in listBSUpload)
                    {
                        var listmatch = new TBL_BSUPLOADDETAIL();
                        listmatch = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.DOCUMENTNO == item.DOCUMENTNO && x.DEBITAMOUNT == item.CREDITAMOUNT & x.STATUS == 0 && x.BANKMASTERID == bankID && x.ISACTIVE == 1 && x.ISDELETE == 0 && (x.BMSTATUS == null || x.BMSTATUS == 0 || x.BMSTATUS == 1005 || x.BMSTATUS == 1010));
                        if (listmatch != null)
                        {
                            listmatch.STATUS = 500;
                            listmatch.SETOFFID = item.ID;
                            item.STATUS = 500;
                            sBRSEntities.SaveChanges();

                        }
                    }
                    transaction.Commit();
                    isSetoff = true;
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankStatementUploadCtrlLogic", "BankStatementSetOff");
                    return isSetoff;
                }
            }
            return isSetoff;
        }

        public List<TBL_RSLPERIODMASTER> GetRSLPeriod()
        {
           
            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var tBL_RSLPERIODMASTERListRet = new List<TBL_RSLPERIODMASTER>();

            try
            {

                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.TBL_PHYSICALYEARMASTER.ISACTIVE == 1).ToList();
                tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                return tBL_RSLPERIODMASTERListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankStatementUploadCtrlLogic", "GetRSLPeriod");
                return tBL_RSLPERIODMASTERListRet;
            }
        }

        public List<TBL_BANKMASTER> GetBankAccount()
        {
            List<TBL_BANKMASTER> listbankAccount = new List<TBL_BANKMASTER>();
            try
            {
                listbankAccount = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                //foreach (var item in BankAccountList.ToList())
                //{
                //    var tempBankAccount = new BankStatementUpload();
                //    tempBankAccount.Bank_Account_ID = int.Parse(item.ID.ToString());
                //    tempBankAccount.Bank_Account_Name = item.GLCODE.ToString() + " - " + item.BANKCODE.ToString();
                //    listbankAccount.Add(tempBankAccount);
                //}
                return listbankAccount;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankStatementUploadCtrlLogic", "GetBankAccount");
                return listbankAccount;
            }
        }

        public TBL_RSLPERIODMASTER GetRSLDatePeriod(int RSL_ID)
        {
            TBL_RSLPERIODMASTER listRSLPeriod = new  TBL_RSLPERIODMASTER();
            try
            {
                listRSLPeriod = sBRSEntities.TBL_RSLPERIODMASTER.Find(RSL_ID);
                return listRSLPeriod;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankStatementUploadCtrlLogic", "GetRSLDatePeriod");
                return listRSLPeriod;
            }
            
        }

        public TBL_BSUPLOAD_SUMMERY GetLastStatementUploadDtlls(decimal bankID)
        {
           TBL_BSUPLOAD_SUMMERY listLastStmtUpload = new TBL_BSUPLOAD_SUMMERY();
            try
            {
                listLastStmtUpload = sBRSEntities.TBL_BSUPLOAD_SUMMERY.OrderByDescending(x => x.ID).Where(x => x.BANK_ID == bankID).FirstOrDefault();
                return listLastStmtUpload;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "GetLastStatementUploadDtlls", "GetLastStatementUploadDtlls");
                return listLastStmtUpload;
            }

        }



        public bool IsAlreadyExist(string DocumentNo,decimal Dr_Cr_type)
        {
            bool IsExists = false;
            try
            {
                RecDataAccess dataAccess = new RecDataAccess();

                OracleParameter[] paramArray = new OracleParameter[3];
                paramArray[0] = new OracleParameter("P_DOCUMENT_NO", OracleDbType.Varchar2, 50);
                paramArray[0].Value = DocumentNo;
                paramArray[1] = new OracleParameter("P_DR_CR_TYPE", OracleDbType.Decimal);
                paramArray[1].Value = Dr_Cr_type;
                paramArray[2] = new OracleParameter("P_RESULTSET", OracleDbType.RefCursor);
                paramArray[2].Direction = ParameterDirection.Output;
                DataSet ds = dataAccess.ReadDataBySP(paramArray, "");
                if (ds.Tables[0].Rows.Count > 0)
                    IsExists = true;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return IsExists;
        }
    }

    
}
