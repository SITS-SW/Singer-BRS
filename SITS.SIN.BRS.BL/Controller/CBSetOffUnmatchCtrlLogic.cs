using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class CBSetOffUnmatchCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                BankList = tBL_BANKMASTERList.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                return BankList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CBSetOffUnmatchCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }



        public List<TransactionRecGLEntity> RetrieveGLTransActions(int BankId, int TypeId, string DocumentNo, string StartDate, string EndDate)
        {
            var TransactionRecGLEntityList = new List<TransactionRecGLEntity>();
            try
            {

                DateTime stDate;
                DateTime endDate;
                var RecGlList = new List<TBL_CASHBOOK_DETAILS>();
                var BankStatementList = new List<TBL_BSUPLOADDETAIL>();
                var MSDetailList = new List<TBL_MSUPLOADDETAIL>();
                var CCDetailList = new List<TBL_CCSUPLOADDETAIL>();
                stDate = Convert.ToDateTime(StartDate);
                endDate = Convert.ToDateTime(EndDate);
                var bankCode = "";
                var Glcode = "";
                var bankMster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                if (bankMster != null)
                {
                    bankCode = bankMster.BANKCODE;
                    Glcode = bankMster.GLCODE;
                }

                if (TypeId == 1)
                {
                    RecGlList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.AMOUNT > 0 && x.STATUS == 400 && x.TRANSACTION_DATE >= stDate && x.TRANSACTION_DATE <= endDate && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode)).ToList();


                    if (RecGlList.Count > 0)
                    {
                        foreach (var item in RecGlList)
                        {
                            var cashbookItem = new TransactionRecGLEntity();
                            cashbookItem.ID = Convert.ToInt32(item.ID);
                            cashbookItem.TransactionDate = item.TRANSACTION_DATE.ToString();
                            cashbookItem.DocumentNo = item.DOCUMENTNO;
                            cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            cashbookItem.Site = item.SITE_ID;
                            cashbookItem.Mode = item.DOCUMENT_TYPE;
                            cashbookItem.Status = Convert.ToInt32(item.STATUS);
                            cashbookItem.VoucherNo = item.VOUCHER_NO;
                            var setOffItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 400 && x.AMOUNT < 0 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                cashbookItem.SID = Convert.ToInt32(setOffItem.ID);
                                cashbookItem.STransactionDate = setOffItem.TRANSACTION_DATE.ToString();
                                cashbookItem.SDocumentNo = setOffItem.DOCUMENTNO;
                                cashbookItem.SAmount = Convert.ToDecimal(setOffItem.AMOUNT);
                                cashbookItem.SSite = setOffItem.SITE_ID;
                                cashbookItem.SMode = setOffItem.DOCUMENT_TYPE;
                                cashbookItem.SStatus = Convert.ToInt32(setOffItem.STATUS);
                                cashbookItem.SVoucherNo = setOffItem.VOUCHER_NO;
                            }
                            else
                            {
                                cashbookItem.SID = 0;
                                cashbookItem.STransactionDate = "";
                                cashbookItem.SDocumentNo = "";
                                cashbookItem.SAmount = 0;
                                cashbookItem.SSite = "";
                                cashbookItem.SMode = "";
                                cashbookItem.SStatus = 0;
                                cashbookItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(cashbookItem);
                        }
                    }
                }
                else if (TypeId == 2)
                {
                    RecGlList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.AMOUNT > 0 && x.STATUS == 475 && x.TRANSACTION_DATE >= stDate && x.TRANSACTION_DATE <= endDate && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode)).ToList();

                    if (RecGlList.Count > 0)
                    {
                        foreach (var item in RecGlList)
                        {
                            var cashbookItem = new TransactionRecGLEntity();
                            cashbookItem.ID = Convert.ToInt32(item.ID);
                            cashbookItem.TransactionDate = item.TRANSACTION_DATE.ToString();
                            cashbookItem.DocumentNo = item.DOCUMENTNO;
                            cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            cashbookItem.Site = item.SITE_ID;
                            cashbookItem.Mode = item.DOCUMENT_TYPE;
                            cashbookItem.Status = Convert.ToInt32(item.STATUS);
                            cashbookItem.VoucherNo = item.VOUCHER_NO;
                            var setOffItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 475 && x.AMOUNT < 0 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                cashbookItem.SID = Convert.ToInt32(setOffItem.ID);
                                cashbookItem.STransactionDate = setOffItem.TRANSACTION_DATE.ToString();
                                cashbookItem.SDocumentNo = setOffItem.DOCUMENTNO;
                                cashbookItem.SAmount = Convert.ToDecimal(setOffItem.AMOUNT);
                                cashbookItem.SSite = setOffItem.SITE_ID;
                                cashbookItem.SMode = setOffItem.DOCUMENT_TYPE;
                                cashbookItem.SStatus = Convert.ToInt32(setOffItem.STATUS);
                                cashbookItem.SVoucherNo = setOffItem.VOUCHER_NO;
                            }
                            else
                            {
                                cashbookItem.SID = 0;
                                cashbookItem.STransactionDate = "";
                                cashbookItem.SDocumentNo = "";
                                cashbookItem.SAmount = 0;
                                cashbookItem.SSite = "";
                                cashbookItem.SMode = "";
                                cashbookItem.SStatus = 0;
                                cashbookItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(cashbookItem);
                        }
                    }
                }
                else if (TypeId == 3)
                {
                    RecGlList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 450 && x.TRANSACTION_DATE >= stDate && x.TRANSACTION_DATE <= endDate && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode)).ToList();

                    if (RecGlList.Count > 0)
                    {
                        foreach (var item in RecGlList)
                        {
                            var cashbookItem = new TransactionRecGLEntity();
                            cashbookItem.ID = Convert.ToInt32(item.ID);
                            cashbookItem.TransactionDate = item.TRANSACTION_DATE.ToString();
                            cashbookItem.DocumentNo = item.DOCUMENTNO;
                            cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            cashbookItem.Site = item.SITE_ID;
                            cashbookItem.Mode = item.DOCUMENT_TYPE;
                            cashbookItem.Status = Convert.ToInt32(item.STATUS);
                            cashbookItem.VoucherNo = item.VOUCHER_NO;
                            TransactionRecGLEntityList.Add(cashbookItem);
                        }
                    }
                }
                else if (TypeId == 4)
                {
                    RecGlList = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.AMOUNT > 0 && x.STATUS == 401 && x.TRANSACTION_DATE >= stDate && x.TRANSACTION_DATE <= endDate && (x.CASH_BOOK_ID == bankCode || x.CASH_BOOK_ID == Glcode)).ToList();

                    if (RecGlList.Count > 0)
                    {
                        foreach (var item in RecGlList)
                        {
                            var cashbookItem = new TransactionRecGLEntity();
                            cashbookItem.ID = Convert.ToInt32(item.ID);
                            cashbookItem.TransactionDate = item.TRANSACTION_DATE.ToString();
                            cashbookItem.DocumentNo = item.DOCUMENTNO;
                            cashbookItem.Amount = Convert.ToDecimal(item.AMOUNT);
                            cashbookItem.Site = item.SITE_ID;
                            cashbookItem.Mode = item.DOCUMENT_TYPE;
                            cashbookItem.Status = Convert.ToInt32(item.STATUS);
                            cashbookItem.VoucherNo = item.VOUCHER_NO;
                            var setOffItem = sBRSEntities.TBL_CASHBOOK_DETAILS.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 401 && x.AMOUNT < 0 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                cashbookItem.SID = Convert.ToInt32(setOffItem.ID);
                                cashbookItem.STransactionDate = setOffItem.TRANSACTION_DATE.ToString();
                                cashbookItem.SDocumentNo = setOffItem.DOCUMENTNO;
                                cashbookItem.SAmount = Convert.ToDecimal(setOffItem.AMOUNT);
                                cashbookItem.SSite = setOffItem.SITE_ID;
                                cashbookItem.SMode = setOffItem.DOCUMENT_TYPE;
                                cashbookItem.SStatus = Convert.ToInt32(setOffItem.STATUS);
                                cashbookItem.SVoucherNo = setOffItem.VOUCHER_NO;
                            }
                            else
                            {
                                cashbookItem.SID = 0;
                                cashbookItem.STransactionDate = "";
                                cashbookItem.SDocumentNo = "";
                                cashbookItem.SAmount = 0;
                                cashbookItem.SSite = "";
                                cashbookItem.SMode = "";
                                cashbookItem.SStatus = 0;
                                cashbookItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(cashbookItem);
                        }
                    }
                }
                else if (TypeId == 5)
                {
                    BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 500 && x.DR_CR_TYPE == 1 && x.TRANSACTIONDATE >= stDate && x.TRANSACTIONDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (BankStatementList.Count > 0)
                    {
                        foreach (var item in BankStatementList)
                        {
                            var BSItem = new TransactionRecGLEntity();
                            BSItem.ID = Convert.ToInt32(item.ID);
                            BSItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            BSItem.DocumentNo = item.DOCUMENTNO;
                            if (item.DR_CR_TYPE == 1)
                            {
                                BSItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                            }
                            else if (item.DR_CR_TYPE == 2)
                            {
                                var drAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                BSItem.Amount = drAmount * -1;
                            }
                            if (!string.IsNullOrEmpty(item.SITE_ID))
                            {
                                var siteId = Convert.ToInt32(item.SITE_ID);
                                var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == siteId);
                                if (siteMaster != null)
                                {
                                    BSItem.Site = siteMaster.NAME;
                                }
                                else
                                {
                                    BSItem.Site = "";
                                }

                            }
                            else
                            {
                                BSItem.Site = "";
                            }

                            BSItem.Mode = "";
                            BSItem.Status = Convert.ToInt32(item.STATUS);
                            BSItem.VoucherNo = "";

                            var setOffItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 500 && x.DR_CR_TYPE == 2 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                BSItem.SID = Convert.ToInt32(setOffItem.ID);
                                BSItem.STransactionDate = setOffItem.TRANSACTIONDATE.ToString();
                                BSItem.SDocumentNo = setOffItem.DOCUMENTNO;
                                if (item.DR_CR_TYPE == 1)
                                {
                                    BSItem.SAmount = Convert.ToDecimal(setOffItem.CREDITAMOUNT);
                                }
                                else if (item.DR_CR_TYPE == 2)
                                {
                                    var drAmount = Convert.ToDecimal(setOffItem.DEBITAMOUNT);
                                    BSItem.SAmount = drAmount * -1;
                                }
                                if (!string.IsNullOrEmpty(setOffItem.SITE_ID))
                                {
                                    var siteId = Convert.ToInt32(setOffItem.SITE_ID);
                                    var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == siteId);
                                    if (siteMaster != null)
                                    {
                                        BSItem.SSite = siteMaster.NAME;
                                    }
                                    else
                                    {
                                        BSItem.SSite = "";
                                    }

                                }
                                else
                                {
                                    BSItem.SSite = "";
                                }
                                BSItem.SMode = "";
                                BSItem.SStatus = Convert.ToInt32(setOffItem.STATUS);
                                BSItem.SVoucherNo = "";
                            }
                            else
                            {
                                BSItem.SID = 0;
                                BSItem.STransactionDate = "";
                                BSItem.SDocumentNo = "";
                                BSItem.SAmount = 0;
                                BSItem.SSite = "";
                                BSItem.SMode = "";
                                BSItem.SStatus = 0;
                                BSItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(BSItem);
                        }
                    }
                }
                else if (TypeId == 6)
                {
                    BankStatementList = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x => x.DOCUMENTNO == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 402 && x.DR_CR_TYPE == 1 && x.TRANSACTIONDATE >= stDate && x.TRANSACTIONDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (BankStatementList.Count > 0)
                    {
                        foreach (var item in BankStatementList)
                        {
                            var BSItem = new TransactionRecGLEntity();
                            BSItem.ID = Convert.ToInt32(item.ID);
                            BSItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            BSItem.DocumentNo = item.DOCUMENTNO;
                            if (item.DR_CR_TYPE == 1)
                            {
                                BSItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                            }
                            else if (item.DR_CR_TYPE == 2)
                            {
                                var drAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                BSItem.Amount = drAmount * -1;
                            }
                            if (!string.IsNullOrEmpty(item.SITE_ID))
                            {
                                var siteId = Convert.ToInt32(item.SITE_ID);
                                var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == siteId);
                                if (siteMaster != null)
                                {
                                    BSItem.Site = siteMaster.NAME;
                                }
                                else
                                {
                                    BSItem.Site = "";
                                }

                            }
                            else
                            {
                                BSItem.Site = "";
                            }

                            BSItem.Mode = "";
                            BSItem.Status = Convert.ToInt32(item.STATUS);
                            BSItem.VoucherNo = "";

                            var setOffItem = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 402 && x.DR_CR_TYPE == 2 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                BSItem.SID = Convert.ToInt32(setOffItem.ID);
                                BSItem.STransactionDate = setOffItem.TRANSACTIONDATE.ToString();
                                BSItem.SDocumentNo = setOffItem.DOCUMENTNO;
                                if (item.DR_CR_TYPE == 1)
                                {
                                    BSItem.SAmount = Convert.ToDecimal(setOffItem.CREDITAMOUNT);
                                }
                                else if (item.DR_CR_TYPE == 2)
                                {
                                    var drAmount = Convert.ToDecimal(setOffItem.DEBITAMOUNT);
                                    BSItem.SAmount = drAmount * -1;
                                }
                                if (!string.IsNullOrEmpty(setOffItem.SITE_ID))
                                {
                                    var siteId = Convert.ToInt32(setOffItem.SITE_ID);
                                    var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == siteId);
                                    if (siteMaster != null)
                                    {
                                        BSItem.SSite = siteMaster.NAME;
                                    }
                                    else
                                    {
                                        BSItem.SSite = "";
                                    }

                                }
                                else
                                {
                                    BSItem.SSite = "";
                                }
                                BSItem.SMode = "";
                                BSItem.SStatus = Convert.ToInt32(setOffItem.STATUS);
                                BSItem.SVoucherNo = "";
                            }
                            else
                            {
                                BSItem.SID = 0;
                                BSItem.STransactionDate = "";
                                BSItem.SDocumentNo = "";
                                BSItem.SAmount = 0;
                                BSItem.SSite = "";
                                BSItem.SMode = "";
                                BSItem.SStatus = 0;
                                BSItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(BSItem);
                        }
                    }
                }
                else if (TypeId == 7)
                {
                    MSDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CARDSUFFIX == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 502 && x.GROSSAMOUNT > 0 && x.POSTDATE >= stDate && x.POSTDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (MSDetailList.Count > 0)
                    {
                        foreach (var item in MSDetailList)
                        {
                            var MSItem = new TransactionRecGLEntity();
                            MSItem.ID = Convert.ToInt32(item.ID);
                            MSItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            MSItem.DocumentNo = item.CARDSUFFIX;
                            MSItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);

                            var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.SITEID);
                            if (siteMaster != null)
                            {
                                MSItem.Site = siteMaster.NAME;
                            }
                            else
                            {
                                MSItem.Site = "";
                            }


                            MSItem.Mode = "";
                            MSItem.Status = Convert.ToInt32(item.STATUS);
                            MSItem.VoucherNo = "";
                            var setOffItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 502 && x.GROSSAMOUNT < 0 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                MSItem.SID = Convert.ToInt32(setOffItem.ID);
                                MSItem.STransactionDate = setOffItem.POSTDATE.ToString();
                                MSItem.SDocumentNo = setOffItem.CARDSUFFIX;
                                MSItem.SAmount = Convert.ToDecimal(setOffItem.GROSSAMOUNT);
                                var siteMaster1 = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == setOffItem.SITEID);
                                if (siteMaster1 != null)
                                {
                                    MSItem.SSite = siteMaster1.NAME;
                                }
                                else
                                {
                                    MSItem.SSite = "";
                                }


                                MSItem.SMode = "";
                                MSItem.SStatus = Convert.ToInt32(item.STATUS);
                                MSItem.SVoucherNo = "";
                            }
                            else
                            {
                                MSItem.SID = 0;
                                MSItem.STransactionDate = "";
                                MSItem.SDocumentNo = "";
                                MSItem.SAmount = 0;
                                MSItem.SSite = "";
                                MSItem.SMode = "";
                                MSItem.SStatus = 0;
                                MSItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(MSItem);
                        }

                    }
                }
                else if (TypeId == 8)
                {
                    MSDetailList = sBRSEntities.TBL_MSUPLOADDETAIL.Where(x => x.CARDSUFFIX == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 403 && x.POSTDATE >= stDate && x.POSTDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (MSDetailList.Count > 0)
                    {
                        foreach (var item in MSDetailList)
                        {
                            var MSItem = new TransactionRecGLEntity();
                            MSItem.ID = Convert.ToInt32(item.ID);
                            MSItem.TransactionDate = item.TRANSACTIONDATE.ToString();
                            MSItem.DocumentNo = item.CARDSUFFIX;
                            MSItem.Amount = Convert.ToDecimal(item.GROSSAMOUNT);

                            var siteMaster = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == item.SITEID);
                            if (siteMaster != null)
                            {
                                MSItem.Site = siteMaster.NAME;
                            }
                            else
                            {
                                MSItem.Site = "";
                            }


                            MSItem.Mode = "";
                            MSItem.Status = Convert.ToInt32(item.STATUS);
                            MSItem.VoucherNo = "";

                            var setOffItem = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 403 && x.GROSSAMOUNT < 0 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                MSItem.SID = Convert.ToInt32(setOffItem.ID);
                                MSItem.STransactionDate = setOffItem.POSTDATE.ToString();
                                MSItem.SDocumentNo = setOffItem.CARDSUFFIX;
                                MSItem.SAmount = Convert.ToDecimal(setOffItem.GROSSAMOUNT);
                                var siteMaster1 = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x => x.ISACTIVE == 1 && x.ID == setOffItem.SITEID);
                                if (siteMaster1 != null)
                                {
                                    MSItem.SSite = siteMaster1.NAME;
                                }
                                else
                                {
                                    MSItem.SSite = "";
                                }


                                MSItem.SMode = "";
                                MSItem.SStatus = Convert.ToInt32(item.STATUS);
                                MSItem.SVoucherNo = "";
                            }
                            else
                            {
                                MSItem.SID = 0;
                                MSItem.STransactionDate = "";
                                MSItem.SDocumentNo = "";
                                MSItem.SAmount = 0;
                                MSItem.SSite = "";
                                MSItem.SMode = "";
                                MSItem.SStatus = 0;
                                MSItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(MSItem);
                        }

                    }
                }
                else if (TypeId == 9)
                {
                    CCDetailList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.MERCHANTID == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 501 && x.DR_CR_TYPE ==1 && x.POSTDATE >= stDate && x.POSTDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (CCDetailList.Count > 0)
                    {
                        foreach (var item in CCDetailList)
                        {
                            var CCItem = new TransactionRecGLEntity();
                            CCItem.ID = Convert.ToInt32(item.ID);
                            CCItem.TransactionDate = item.POSTDATE.ToString();
                            CCItem.DocumentNo = item.MERCHANTID;
                            if (item.DR_CR_TYPE == 1)
                            {
                                CCItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                            }
                            else if (item.DR_CR_TYPE == 2)
                            {
                                var drAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                CCItem.Amount = drAmount * -1;
                            }

                            CCItem.Site = "";
                            CCItem.Mode = "";
                            CCItem.Status = Convert.ToInt32(item.STATUS);
                            CCItem.VoucherNo = "";
                            var setOffItem = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 501 && x.DR_CR_TYPE == 2 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                CCItem.SID = Convert.ToInt32(setOffItem.ID);
                                CCItem.STransactionDate = setOffItem.POSTDATE.ToString();
                                CCItem.SDocumentNo = setOffItem.MERCHANTID;
                                if (item.DR_CR_TYPE == 1)
                                {
                                    CCItem.SAmount = Convert.ToDecimal(setOffItem.CREDITAMOUNT);
                                }
                                else if (item.DR_CR_TYPE == 2)
                                {
                                    var drAmount = Convert.ToDecimal(setOffItem.DEBITAMOUNT);
                                    CCItem.SAmount = drAmount * -1;
                                }
                            }
                            else
                            {
                                CCItem.SID = 0;
                                CCItem.STransactionDate = "";
                                CCItem.SDocumentNo = "";
                                CCItem.SAmount = 0;
                                CCItem.SSite = "";
                                CCItem.SMode = "";
                                CCItem.SStatus = 0;
                                CCItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(CCItem);
                        }

                    }
                }
                else if (TypeId == 10)
                {
                    CCDetailList = sBRSEntities.TBL_CCSUPLOADDETAIL.Where(x => x.MERCHANTID == DocumentNo && x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 404 && x.POSTDATE >= stDate && x.POSTDATE <= endDate && x.BANKMASTERID == BankId).ToList();

                    if (CCDetailList.Count > 0)
                    {
                        foreach (var item in CCDetailList)
                        {
                            var CCItem = new TransactionRecGLEntity();
                            CCItem.ID = Convert.ToInt32(item.ID);
                            CCItem.TransactionDate = item.POSTDATE.ToString();
                            CCItem.DocumentNo = item.MERCHANTID;
                            if (item.DR_CR_TYPE == 1)
                            {
                                CCItem.Amount = Convert.ToDecimal(item.CREDITAMOUNT);
                            }
                            else if (item.DR_CR_TYPE == 2)
                            {
                                var drAmount = Convert.ToDecimal(item.DEBITAMOUNT);
                                CCItem.Amount = drAmount * -1;
                            }

                            CCItem.Site = "";
                            CCItem.Mode = "";
                            CCItem.Status = Convert.ToInt32(item.STATUS);
                            CCItem.VoucherNo = "";

                            var setOffItem = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.STATUS == 404 && x.DR_CR_TYPE == 2 && x.SETOFFID == item.ID);
                            if (setOffItem != null)
                            {
                                CCItem.SID = Convert.ToInt32(setOffItem.ID);
                                CCItem.STransactionDate = setOffItem.POSTDATE.ToString();
                                CCItem.SDocumentNo = setOffItem.MERCHANTID;
                                if (item.DR_CR_TYPE == 1)
                                {
                                    CCItem.SAmount = Convert.ToDecimal(setOffItem.CREDITAMOUNT);
                                }
                                else if (item.DR_CR_TYPE == 2)
                                {
                                    var drAmount = Convert.ToDecimal(setOffItem.DEBITAMOUNT);
                                    CCItem.SAmount = drAmount * -1;
                                }
                            }
                            else
                            {
                                CCItem.SID = 0;
                                CCItem.STransactionDate = "";
                                CCItem.SDocumentNo = "";
                                CCItem.SAmount = 0;
                                CCItem.SSite = "";
                                CCItem.SMode = "";
                                CCItem.SStatus = 0;
                                CCItem.SVoucherNo = "";
                            }
                            TransactionRecGLEntityList.Add(CCItem);
                        }

                    }
                }


                return TransactionRecGLEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "CBSetOffUnmatchCtrlLogic", "ReserveTransActions");
                return TransactionRecGLEntityList;
            }
        }

        public bool ClearReservation(string currentUser)
        {
            try
            {
                var AllReserveList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.RESERVEDBY == currentUser && x.RESSTATUS == 1).ToList();

                if (AllReserveList != null)
                {
                    if (AllReserveList.Count > 0)
                    {
                        foreach (var Ritem in AllReserveList)
                        {
                            Ritem.RESSTATUS = 0;
                            Ritem.RESERVEDBY = "";
                        }
                    }
                }
                sBRSEntities.SaveChanges();

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "CBSetOffUnmatchCtrlLogic", "ClearReservation");
                return false;
            }
            return true;
        }


        public bool ProcessTransActions(int TypeId, List<TransactionRecGLEntity> GLTransactioList)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (TypeId == 1 || TypeId == 2 || TypeId == 3 || TypeId == 4)
                        {
                            if (GLTransactioList.Count > 0)
                            {
                                foreach (var item in GLTransactioList)
                                {

                                    var recGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.ID);
                                    var cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.ID);
                                    if (recGlDetail != null)
                                    {
                                        recGlDetail.STATUS = 290;
                                        cbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.ID);
                                        cbItem.STATUS = 290;
                                    }
                                    else
                                    {
                                        cbItem.STATUS = 0;
                                    }

                                    var SrecGlDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.FirstOrDefault(x => x.CASHBOOKID == item.SID);
                                    var ScbItem = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.SID);
                                    if (SrecGlDetail != null)
                                    {
                                        SrecGlDetail.STATUS = 290;
                                        ScbItem.STATUS = 290;
                                        ScbItem.SETOFFID = 0;
                                    }
                                    else
                                    {
                                        if (ScbItem != null)
                                        {
                                            ScbItem.STATUS = 0;
                                            ScbItem.SETOFFID = 0;
                                        }
                                      
                                    }
                                }
                            }
                        }
                        else if (TypeId == 5 || TypeId == 6)
                        {

                            if (GLTransactioList.Count > 0)
                            {
                                foreach (var item in GLTransactioList)
                                {

                                    var BsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ID);
                                    var SBsDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.SID);
                                    if (BsDetail != null)
                                    {
                                        BsDetail.STATUS = 0;
                                    }
                                    if (SBsDetail != null)
                                    {
                                        SBsDetail.STATUS = 0;
                                        SBsDetail.SETOFFID = 0;
                                    }
                                }
                            }
                        }
                        else if (TypeId == 7 || TypeId == 8)
                        {
                            if (GLTransactioList.Count > 0)
                            {
                                foreach (var item in GLTransactioList)
                                {

                                    var MSDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ID);
                                    if (MSDetail != null)
                                    {
                                        MSDetail.STATUS = 0;
                                    }
                                    var SMSDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.SID);
                                    if (SMSDetail != null)
                                    {
                                        SMSDetail.STATUS = 0;
                                        SMSDetail.SETOFFID = 0;
                                    }
                                }
                            }
                        }
                        else if (TypeId == 9 || TypeId == 10)
                        {
                            if (GLTransactioList.Count > 0)
                            {
                                foreach (var item in GLTransactioList)
                                {

                                    var recCCDetail = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.ID);
                                    var BMItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == item.ID);
                                    var MCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == item.ID);
                                    recCCDetail.STATUS = 0;
                                    recCCDetail.BMSTATUS = 0;
                                    recCCDetail.MCCSTATUS = 0;
                                    if (BMItem != null)
                                    {
                                        BMItem.STATUS = 0;
                                    }
                                    if (MCCItem != null)
                                    {
                                        MCCItem.STATUS = 0;
                                    }

                                    var SrecCCDetail = sBRSEntities.TBL_CCSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.SID);
                                    var SBMItem = sBRSEntities.TBL_BANKMERCHANTSTATEMENT.FirstOrDefault(x => x.MARCHANTSTATEMENTID == item.SID);
                                    var SMCCItem = sBRSEntities.TBL_MERCHANTCCSTATEMENT.FirstOrDefault(x => x.CCUPLOADDETAILID == item.SID);
                                    SrecCCDetail.STATUS = 0;
                                    SrecCCDetail.BMSTATUS = 0;
                                    SrecCCDetail.MCCSTATUS = 0;
                                    SrecCCDetail.SETOFFID = 0;
                                    if (SBMItem != null)
                                    {
                                        SBMItem.STATUS = 0;
                                    }
                                    if (SMCCItem != null)
                                    {
                                        SMCCItem.STATUS = 0;
                                    }

                                }
                            }
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "CBSetOffUnmatchCtrlLogic", "ProcessTransActions-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "CBSetOffUnmatchCtrlLogic", "ProcessTransActions");
                return false;
            }
        }
        public struct TransactionRecGLEntity
        {
            public int ID { get; set; }
            public bool IsSelected { get; set; }
            public string TransactionDate { get; set; }
            public string DocumentNo { get; set; }
            public decimal Amount { get; set; }
            public string Site { get; set; }
            public string Mode { get; set; }
            public int Status { get; set; }
            public string VoucherNo { get; set; }

            public int SID { get; set; }
            public string STransactionDate { get; set; }
            public string SDocumentNo { get; set; }
            public decimal SAmount { get; set; }
            public string SSite { get; set; }
            public string SMode { get; set; }
            public int SStatus { get; set; }
            public string SVoucherNo { get; set; }
        }

    }
}
