using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class BalanceTallyCtrlLogic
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BalanceTallyCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }

        public TBL_BALANCETALLY BankChange(int BankId,string Source)
        {


            var tBL_BALANCETALLY = new TBL_BALANCETALLY();
            try
            {
                // eKREntities.Configuration.ProxyCreationEnabled = false;
                var MaxIdRow = sBRSEntities.TBL_BALANCETALLY.FirstOrDefault(x => x.BANKMASTERID == BankId && x.STATEMENTTYPE == Source);

                if (MaxIdRow != null)
                {
                    var MaxId = sBRSEntities.TBL_BALANCETALLY.Where(x => x.BANKMASTERID == BankId && x.STATEMENTTYPE == Source).Max(x => x.ID);
                    tBL_BALANCETALLY = sBRSEntities.TBL_BALANCETALLY.Find(MaxId);
                }
               

              
                return tBL_BALANCETALLY;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetBankDetailById");
                return tBL_BALANCETALLY;
            }
        }

        public string CheckBalanceTally (string Source,string Year, string Month,  int BankId, decimal Amount, string currentUser, string currentLocation, string employeeType)

        {
            string TransStatus = "";
            //  IFSDataAccess iFSDataAccess = new IFSDataAccess();
            int ErrorItemId = 0;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                       // DateTime stDate = Convert.ToDateTime(StartDate);
                       
                        var month =Convert.ToInt32(Month);
                        var year = Convert.ToInt32(Year);
                        var balanceTally = sBRSEntities.TBL_BALANCETALLY.FirstOrDefault(x => x.STATEMENTTYPE == Source && x.MONTH == month && x.YEAR == year && x.ISACTIVE == 1 && x.BANKMASTERID == BankId);

                        if (balanceTally != null)
                        {
                            TransStatus = "allreadyallied";
                            return TransStatus;
                        }
                        else
                        {
                            var prevMonth = 0;
                            var prevYear = 0;
                            if (month == 1)
                            {
                                prevYear = year - 1;
                                prevMonth = 12;
                            }
                            else
                            {
                                prevMonth = month - 1;
                                prevYear = year;
                            }

                          
                            var balanceTallyPrev = sBRSEntities.TBL_BALANCETALLY.FirstOrDefault(x => x.STATEMENTTYPE == Source && x.MONTH == prevMonth && x.YEAR == prevYear && x.ISACTIVE == 1 && x.BANKMASTERID == BankId);

                            if (balanceTallyPrev == null)
                            {
                                TransStatus = "prevmonthnottallied";
                                return TransStatus;
                            }
                            else
                            {
                                var RslPeriods = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.STARTDATE.Value.Month == month && x.STARTDATE.Value.Year == year && x.STATUS != "300" && x.ISACTIVE ==1);

                                if (RslPeriods != null)
                                {
                                    TransStatus = "rslnotfreazed";
                                    return TransStatus;
                                }
                                else
                                {
                                    if (Source =="Cash Book")
                                    {
                                        var fDate = new DateTime(year, month, 1).ToShortDateString();
                                        var eDate = new DateTime(year, month, DateTime.DaysInMonth(year,month)).ToShortDateString();

                                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                                        var bankCode = bankMaster.BANKCODE;
                                        var glCode = bankMaster.GLCODE;

                                        DateTime Mstart = Convert.ToDateTime(fDate);
                                        DateTime Mend = Convert.ToDateTime(eDate);
                                        decimal OBal = 0;
                                        var openingBal = sBRSEntities.TBL_CASHBOOK_BALANCE.FirstOrDefault(x => x.BANKMASTERID == BankId && x.CREATEDBY == "SITS");

                                        if (openingBal != null)
                                        {
                                            OBal = Convert.ToDecimal(openingBal.TOTALAMOUNT);
                                        }
                                        else
                                        {
                                            OBal = 0;
                                        }

                                        DateTime STDate = Convert.ToDateTime("31/10/2018");
                                        var CbBalnce = sBRSEntities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE> STDate && x.TRANSACTION_DATE <= Mend && (x.CASH_BOOK_ID== bankCode || x.CASH_BOOK_ID == glCode) && x.ISACTIVE == 1 && x.ISDELETE == 0).Sum(X => X.AMOUNT);

                                        var CbBal = CbBalnce + OBal;
                                        if (CbBal == Amount)
                                        {
                                            var tBL_BALANCETALLY = new TBL_BALANCETALLY { BANKMASTERID = BankId, YEAR = year, MONTH = month, STATUS = 1, BALANCEAMOUNT = Amount, STATEMENTTYPE = "Cash Book", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_BALANCETALLY.Add(tBL_BALANCETALLY);

                                         
                                            sBRSEntities.SaveChanges();
                                            TransStatus = "success";
                                        }
                                        else
                                        {
                                            TransStatus = "baldiff";
                                            return TransStatus;
                                        }

                                      
                                    }
                                    else if (Source == "Bank Statement")
                                    {
                                        var fDate = new DateTime(year, month, 1).ToShortDateString();
                                        var eDate = new DateTime(year,month, DateTime.DaysInMonth(year, month)).ToShortDateString();

                                        var bankMaster = sBRSEntities.TBL_BANKMASTER.Find(BankId);
                                        var bankCode = bankMaster.BANKCODE;
                                        var glCode = bankMaster.GLCODE;
                                        decimal openingBalAmt = 0;

                                        var bsOpeBal = sBRSEntities.TBL_BS_OPENNINGBALANCE.FirstOrDefault(x => x.ISACTIVE == 1 && x.BANKMASTERID == BankId);

                                        if (bsOpeBal!= null)
                                        {
                                            openingBalAmt = Convert.ToDecimal(bsOpeBal.OPENNINGBALANCE);
                                        }
                                        else
                                        {
                                            openingBalAmt = 0;
                                        }

                                        DateTime Mstart = Convert.ToDateTime(fDate);
                                        DateTime Mend = Convert.ToDateTime(eDate);
                                        var BSBalCredit = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x =>  x.TRANSACTIONDATE <= Mend && x.BANKMASTERID == BankId && x.ISACTIVE == 1 && x.ISDELETE == 0).Sum(X => X.CREDITAMOUNT);

                                        var BSBalDebit = sBRSEntities.TBL_BSUPLOADDETAIL.Where(x =>  x.TRANSACTIONDATE <= Mend && x.BANKMASTERID == BankId && x.ISACTIVE == 1 && x.ISDELETE == 0).Sum(X => X.DEBITAMOUNT);

                                        var BsBal = BSBalCredit - BSBalDebit + openingBalAmt;

                                        if (BsBal == Amount)
                                        {
                                            var tBL_BALANCETALLY = new TBL_BALANCETALLY { BANKMASTERID = BankId, YEAR = year, MONTH = month, STATUS = 1, BALANCEAMOUNT = Amount, STATEMENTTYPE = "Bank Statement", CREATEDLOCATION = currentLocation, MODIFIEDBY = currentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = currentLocation, CREATEDBY = currentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                            sBRSEntities.TBL_BALANCETALLY.Add(tBL_BALANCETALLY);
                                            sBRSEntities.SaveChanges();
                                            TransStatus = "success";
                                        }
                                        else
                                        {
                                            TransStatus = "baldiff";
                                            return TransStatus;
                                        }

                                    }

                                }
                            }
                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return TransStatus;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        TransStatus = "Error";
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BalanceTallyCtrlLogic", "CheckBalanceTally-Transaction" + ErrorItemId);
                        return TransStatus;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BalanceTallyCtrlLogic", "CheckBalanceTally");
                TransStatus = "Error";
                return TransStatus;
            }
        }
    }
}
