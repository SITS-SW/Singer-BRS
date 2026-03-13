using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class RefEditCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveHPBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.ISHPACC == 1).ToList();




                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "RefEditCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }






        public bool ProcessTransActions(List<TransactionEntity> TransactioList, int bankId, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        foreach (var item in TransactioList)
                        {

                            var bsdetail = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.ID);
                            if (bsdetail != null)
                            {

                                bsdetail.MODIFIEDBY = currentUser;
                                bsdetail.MODIFIEDLOCATION = currentLocation;
                                bsdetail.MODIFIEDDATETIME = DateTime.Now;
                                bsdetail.NEWDOCNO = item.NEWDOCUMENTNO;

                            }

                        }



                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RefEditCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "RefEditCtrlLogic", "ProcessTransActions");

                return false;
            }
        }

        public List<TransactionEntity> ReserveTransActions(int BankId, string FStartDate, string FEndDate, string DocumentNo)
        {
            var BsUploadList = new List<TBL_BSUPLOADDETAIL>();
            var transactionEntityList = new List<TransactionEntity>();
            
            try
            {
                CultureInfo provider = CultureInfo.InvariantCulture;
                DateTime FStartDt = DateTime.ParseExact(FStartDate, "yyyy-MM-dd", provider);
                DateTime FEndDt = DateTime.ParseExact(FEndDate, "yyyy-MM-dd", provider);
                if (DocumentNo == "")
                {
                    BsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.STATUS == 0 && x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt).ToList();
                }
                else if (DocumentNo != "")
                {
                    BsUploadList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.BANKMASTERID == BankId && x.STATUS == 0 && x.TRANSACTIONDATE <= FEndDt && x.TRANSACTIONDATE >= FStartDt &&  x.DOCUMENTNO.Contains(DocumentNo)).ToList();
                }


                if (BsUploadList.Count > 0)
                {
                    foreach (var item in BsUploadList)
                    {
                        var transEntity = new TransactionEntity();
                        transEntity.ID = Convert.ToInt32(item.ID);
                        transEntity.DOCUMENTNO = item.DOCUMENTNO;
                        if (item.SITE_ID != "" && item.SITE_ID != null && item.SITE_ID != "0")
                        {
                            var siteId = Convert.ToInt32(item.SITE_ID);
                            var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ID == siteId);
                            transEntity.SITENAME = siteMaster.NAME;
                        }
                        else
                        {
                            transEntity.SITENAME = "";
                        }
                        transEntity.CREDITAMOUNT = Convert.ToDecimal(item.CREDITAMOUNT);
                        transEntity.DEBITAMOUNT = Convert.ToDecimal(item.DEBITAMOUNT);
                        transEntity.TRANSACTIONDATE = Convert.ToDateTime(item.TRANSACTIONDATE);
                        transEntity.NEWDOCUMENTNO = item.NEWDOCNO;
                        transactionEntityList.Add(transEntity);
                    }
                }
                return transactionEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "RefEditCtrlLogic", "ReserveTransActions");
                return transactionEntityList;
            }
        }


        public struct TransactionEntity
        {
            public int ID { get; set; }
            public string DOCUMENTNO { get; set; }
            public string NEWDOCUMENTNO { get; set; }
            public decimal CREDITAMOUNT { get; set; }
            public decimal DEBITAMOUNT { get; set; }
            public bool IsSelected { get; set; }
            public string SITENAME { get; set; }
            public DateTime TRANSACTIONDATE { get; set; }
        }



    }
}
