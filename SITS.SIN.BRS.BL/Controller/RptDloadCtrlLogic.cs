using Oracle.DataAccess.Client;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class RptDloadCtrlLogic
    {

        SBRSEntities entities = new SBRSEntities();

        public IQueryable<object> GetRecDetailData(DateTime? toDate, int? type, int? bank, string user, int recId)

        {
            int? status = type;
            IQueryable<object> result = null;



            try
            {
                if (toDate != null && type != null && bank != null)
                {
                    var bankCode = entities.TBL_BANKMASTER.FirstOrDefault(x => x.ID == bank).BANKCODE;
                    var glCode = entities.TBL_BANKMASTER.FirstOrDefault(x => x.ID == bank).GLCODE;
                    var bankName = entities.TBL_BANKMASTER.Where(x => x.ID == bank).FirstOrDefault().NAME;

                    var rYear = Convert.ToDecimal(toDate.Value.ToString("yy"));
                    var rMonth = Convert.ToDecimal(toDate.Value.Month);
                    var bankId = Convert.ToDecimal(bank);

                    bool Success = false;
                    RecDataAccess dataAccess = new RecDataAccess();
                    OracleParameter[] paramArray = new OracleParameter[4];

                    paramArray[0] = new OracleParameter("p_todate", OracleDbType.Date);
                    paramArray[0].Value = toDate;
                    paramArray[1] = new OracleParameter("p_bank_id", OracleDbType.Int32);
                    paramArray[1].Value = bank;
                    paramArray[2] = new OracleParameter("P_user", OracleDbType.Varchar2);
                    paramArray[2].Value = user;
                    paramArray[3] = new OracleParameter("p_RecId", OracleDbType.Int32);
                    paramArray[3].Value = recId;



                    if (status == 0)//DNR
                    {
                        Success = dataAccess.dbUpdateBySP(paramArray, "SP_GETDNRDETAIL");

                        if (Success)
                        {
                            result = entities.TBL_DNRDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId && x.YEAR == rYear && x.MONTH == rMonth && x.REPORTTYPE == "DNR" && x.RECID == recId).Select(g => new
                            {
                                CREATEDDATETIME = g.TRANSACTIONDATE,
                                SITECODE = g.SITECODE,
                                NAME = g.SITENAME,
                                NOTE = g.NOTE,
                                DOCUMENTNO = g.DOCUMENTNO,
                                VOUCHERNO = g.VOUCHERNO,
                                AMOUNT = g.AMOUNT,
                                BANK_NAME = g.BANKNAME,
                                PAYMENTMODE = g.PAYMENTMODE,
                                RECSTATUS = g.RECSTATUS,
                                REPORTTYPE = g.REPORTTYPE
                            }).AsQueryable();

                            return result;
                        }
                        else
                        {
                            return result;
                        }

                    }
                    else if (status == 1)//DNR CC
                    {


                        Success = dataAccess.dbUpdateBySP(paramArray, "SP_GETDNRCCDETAIL");

                        if (Success)
                        {
                            result = entities.TBL_DNRCCDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId && x.YEAR == rYear && x.MONTH == rMonth && x.RECID == recId).Select(g => new
                            {
                                TRANSACTIONDATE = g.TRANSACTIONDATE,
                                SITECODE = g.SITECODE,
                                NAME = g.SITENAME,
                                NOTE = g.NOTE,
                                DOCUMENTNO = g.DOCUMENTNO,
                                VOUCHERNO = g.VOUCHERNO,
                                AMOUNT = g.AMOUNT,
                                BANK_NAME = g.BANKNAME,
                                CARDNUMBER = g.CARDNUMBER,
                                PAYMENTMODE = g.PAYMENTMODE,
                                RECSTATUS = g.RECSTATUS,
                                REPORTTYPE = g.REPORTTYPE
                            }).AsQueryable();

                            return result;
                        }
                        else
                        {
                            return result;
                        }
                    }
                    else if (status == 2)//CNP
                    {
                        Success = dataAccess.dbUpdateBySP(paramArray, "SP_GETCNPDETAIL");

                        if (Success)
                        {
                            result = entities.TBL_DNRDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId && x.YEAR == rYear && x.MONTH == rMonth && x.REPORTTYPE == "CNP" && x.RECID == recId).Select(g => new
                            {
                                CREATEDDATETIME = g.TRANSACTIONDATE,
                                SITECODE = g.SITECODE,
                                NAME = g.SITENAME,
                                NOTE = g.NOTE,
                                DOCUMENTNO = g.DOCUMENTNO,
                                VOUCHERNO = g.VOUCHERNO,
                                AMOUNT = g.AMOUNT,
                                BANK_NAME = g.BANKNAME,
                                PAYMENTMODE = g.PAYMENTMODE,
                                RECSTATUS = g.RECSTATUS,
                                REPORTTYPE = g.REPORTTYPE


                            }).AsQueryable();

                            return result;
                        }
                        else
                        {
                            return result;
                        }


                    }
                    else if (status == 3)//UP
                    {
                        Success = dataAccess.dbUpdateBySP(paramArray, "SP_GETUPDETAIL");

                        if (Success)
                        {
                            result = entities.TBL_DNRDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId && x.YEAR == rYear && x.MONTH == rMonth && x.REPORTTYPE == "UP" && x.RECID == recId).Select(g => new
                            {
                                CREATEDDATETIME = g.TRANSACTIONDATE,
                                SITECODE = g.SITECODE,
                                NAME = g.SITENAME,
                                NOTE = g.NOTE,
                                DOCUMENTNO = g.DOCUMENTNO,
                                VOUCHERNO = g.VOUCHERNO,
                                AMOUNT = g.AMOUNT,
                                BANK_NAME = g.BANKNAME,
                                PAYMENTMODE = g.PAYMENTMODE,
                                RECSTATUS = g.RECSTATUS,
                                REPORTTYPE = g.REPORTTYPE
                            }).AsQueryable();

                            return result;
                        }
                        else
                        {
                            return result;
                        }

                    }
                    else if (status == 4)//UR
                    {
                        Success = dataAccess.dbUpdateBySP(paramArray, "SP_GETURDETAIL");

                        if (Success)
                        {
                            result = entities.TBL_DNRDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId && x.YEAR == rYear && x.MONTH == rMonth && x.REPORTTYPE == "UR" && x.RECID == recId).Select(g => new
                            {
                                CREATEDDATETIME = g.TRANSACTIONDATE,
                                SITECODE = g.SITECODE,
                                NAME = g.SITENAME,
                                NOTE = g.NOTE,
                                DOCUMENTNO = g.DOCUMENTNO,
                                VOUCHERNO = g.VOUCHERNO,
                                AMOUNT = g.AMOUNT,
                                BANK_NAME = g.BANKNAME,
                                PAYMENTMODE = g.PAYMENTMODE,
                                RECSTATUS = g.RECSTATUS,
                                REPORTTYPE = g.REPORTTYPE
                            }).AsQueryable();

                            return result;
                        }
                        else
                        {
                            return result;
                        }

                    }
                    else if (status == 5)//UR CC
                    {


                        Success = dataAccess.dbUpdateBySP(paramArray, "SP_GETURCCDETAIL");

                        if (Success)
                        {
                            result = entities.TBL_URCCDETAIL.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId && x.YEAR == rYear && x.MONTH == rMonth && x.RECID == recId).Select(g => new
                            {
                                POSTDATE = g.TRANSACTIONDATE,
                                DOCUMENT_NO = g.DOCUMENTNO,
                                BANK_NAME = g.BANKNAME,
                                MERCHANTID = g.MERCHANTID,
                                NAME = g.MERCHANTNAME,
                                CARDNUMBER = g.CARDNUMBER,
                                GROSS_AMOUNT = g.AMOUNT,
                                AUTHCODE = g.AUTHCODE,
                                PAYMENTMODE = g.PAYMENTMODE,
                                RECSTATUS = g.RECSTATUS,
                                REPORTTYPE = g.REPORTTYPE
                            }).AsQueryable();

                            return result;
                        }
                        else
                        {
                            return result;
                        }

                    }
                    else
                    {
                        //
                    }
                    return null;

                }


                else
                {

                    //Filteration not provided

                    return result;
                }
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "ReportLogic", "GetFilterByDates");
                return result;
            }
        }

        public List<RecSummaryModel> GetRecSummary(DateTime? toDate, int? bank)
        {
            var result = new List<RecSummaryModel>();
            var result2 = new RecSummaryModel();

            try
            {
                if (toDate != null && bank != null)
                {
                    bool Success = false;
                    RecDataAccess dataAccess = new RecDataAccess();
                    OracleParameter[] paramArray = new OracleParameter[3];

                    paramArray[0] = new OracleParameter("p_todate", OracleDbType.Date);
                    paramArray[0].Value = toDate;
                    paramArray[1] = new OracleParameter("p_bank_id", OracleDbType.Int32);
                    paramArray[1].Value = bank;
                    paramArray[2] = new OracleParameter("p_status", OracleDbType.Int32);
                    paramArray[2].Value = 5;
                    Success = dataAccess.dbUpdateBySP(paramArray, "SP_GET_REC_SUMMARY");

                    var rYear = Convert.ToDecimal(toDate.Value.ToString("yy"));
                    var rMonth = Convert.ToDecimal(toDate.Value.Month);
                    var bankId = Convert.ToDecimal(bank);
                    if (Success == true)
                    {

                        var RecSuumeryData = entities.TBL_RECSUMMERYDATA
     .Where(x => x.YEAR == rYear && x.MONTH == rMonth && x.BANKMASTERID == bankId && x.STATUS == 5)
     .OrderByDescending(x => x.ID)
     .FirstOrDefault();

                        result2 =
                  new RecSummaryModel

                  {
                      ItemId = RecSuumeryData.ID,
                      LE_BAL = RecSuumeryData.LE_BAL,
                      URAMOUNT = RecSuumeryData.URAMOUNT,
                      CNPAMOUNT = RecSuumeryData.CNPAMOUNT,

                      INTER_BANK_ADJ_BANK = RecSuumeryData.INTER_BANK_ADJ_BANK,

                      PLUSTOTAL = RecSuumeryData.PLUSTOTAL,

                      DNRAMOUNT = RecSuumeryData.DNRAMOUNT,
                      UPAMOUNT = RecSuumeryData.UPAMOUNT,

                      INTER_BANK_ADJ_CASHBOOK = RecSuumeryData.INTER_BANK_ADJ_CASHBOOK,

                      COMMISIONAMOUNT = RecSuumeryData.COMMISIONAMOUNT,

                      VALUECHANGTOT = RecSuumeryData.VALUECHANGTOT,

                      MINUSTOTAL = RecSuumeryData.MINUSTOTAL,

                      LESSMINADDPLUSBALANCE = RecSuumeryData.LESSMINADDPLUSBALANCE,

                      BANKBALANCE = RecSuumeryData.BANKBALANCE,
                      DIFFERENCE = RecSuumeryData.DIFFERENCE

                  };
                    }


                    result.Add(result2);

                    return result;
                }
                else
                {
                    //Filteration not provided
                    return result;


                }

            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "ReportLogic", "GetRecSummary");
                return result;
            }

        }

        public string GetBankById(int? id)
        {
            string bank = entities.TBL_BANKMASTER.Where(x => x.ID == id && x.ISACTIVE == 1).FirstOrDefault().NAME;
            return bank;
        }
    }


}
