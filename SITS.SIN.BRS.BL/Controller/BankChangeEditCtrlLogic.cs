using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class BankChangeEditCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public bool ProcessBankChangeEdit(string StatusNo)
        {
            var statusNum = Convert.ToDecimal(StatusNo);
            var success = false;
            List<TBL_RECONCILEGLDETAIL> reconcileDetail = new List<TBL_RECONCILEGLDETAIL>();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    var reconcileDetailList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x =>  x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == statusNum).ToList();
                    foreach (var item in reconcileDetailList)
                    {
                        if (item.TRANSACTIONPAYMENTMODE == 2 || item.TRANSACTIONPAYMENTMODE == 3 || item.TRANSACTIONPAYMENTMODE == 4)
                        {
                            var bsItem = sBRSEntities.TBL_BSUPLOADDETAIL.Find(item.STATEMENTID);
                            if (bsItem != null)
                            {
                                if (item.TRANSACTIONBANKID != bsItem.BANKMASTERID)
                                {
                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == item.ID && x.ISACTIVE == 1);

                                    if (tblReconcileBankChangeExist != null)
                                    {
                                        tblReconcileBankChangeExist.PREVBANKID = item.TRANSACTIONBANKID;
                                        tblReconcileBankChangeExist.CURRENTBANKID = bsItem.BANKMASTERID;
                                        tblReconcileBankChangeExist.MODIFIEDBY = "Admin1";
                                        tblReconcileBankChangeExist.MODIFIEDLOCATION = "Admin";
                                        tblReconcileBankChangeExist.MODIFIEDDATETIME = DateTime.Now;
                                    }
                                    else
                                    {
                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = item.ID, PREVBANKID = item.TRANSACTIONBANKID, CURRENTBANKID = bsItem.BANKMASTERID, AMOUNT = item.AMOUNT, CREATEDLOCATION = "Admin", MODIFIEDBY = "Admin1", MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = "Admin", CREATEDBY = "Admin1", CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                    }

                                  
                                }
                            }
                        }
                        else if (item.TRANSACTIONPAYMENTMODE == 1)
                        {
                            var MSItem = sBRSEntities.TBL_MSUPLOADDETAIL.Find(item.STATEMENTID);
                            if (MSItem != null)
                            {
                                if (item.TRANSACTIONBANKID != MSItem.BANKMASTERID)
                                {
                                    var tblReconcileBankChangeExist = sBRSEntities.TBL_RECONCILEGLBANKCHANGE.FirstOrDefault(x => x.RECONCILEGLDETAILID == item.ID && x.ISACTIVE == 1);

                                    if (tblReconcileBankChangeExist != null)
                                    {
                                        tblReconcileBankChangeExist.PREVBANKID = item.TRANSACTIONBANKID;
                                        tblReconcileBankChangeExist.CURRENTBANKID = MSItem.BANKMASTERID;
                                        tblReconcileBankChangeExist.MODIFIEDBY = "Admin1";
                                        tblReconcileBankChangeExist.MODIFIEDLOCATION = "Admin";
                                        tblReconcileBankChangeExist.MODIFIEDDATETIME = DateTime.Now;
                                    }
                                    else
                                    {
                                        var tblReconcileBankChange = new TBL_RECONCILEGLBANKCHANGE { RECONCILEGLDETAILID = item.ID, PREVBANKID = item.TRANSACTIONBANKID, CURRENTBANKID = MSItem.BANKMASTERID, AMOUNT = item.AMOUNT, CREATEDLOCATION = "Admin", MODIFIEDBY = "Admin1", MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = "Admin", CREATEDBY = "Admin1", CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                        sBRSEntities.TBL_RECONCILEGLBANKCHANGE.Add(tblReconcileBankChange);
                                    }
                                }
                            }
                        }
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                   
                }
            }

            return success;
        }
    }
}
