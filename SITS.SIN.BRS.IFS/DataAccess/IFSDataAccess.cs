using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using System.IO;
using SITS.SIN.BRS.IFS.Model;
using SITS.EKR.Logic.Utility;
using System.Web;

namespace SITS.SIN.BRS.IFS.DataAccess
{
   public class IFSDataAccess :IFS_DataConnection
    {
        public List<IFS_GL> GetIFSGL_Details(string GL_ACC_ID,string paymentMode, DateTime From_Date,DateTime To_Date)
        {
            List<IFS_GL> listGL = new List<IFS_GL>();
            var tempGl = new IFS_GL();
            try
            {
                //string sqlQuery = System.IO.File.ReadAllText(@"F:\Development\Singer_Working\Singer\SITS.SIN.BRS\SITS.SIN.BRS.IFS\IFS_Query\Get_IFS_GL_Details.txt");
                //string dd = System.IO.File.ReadAllText(HttpContext.Current.Request.MapPath());
                var path = HttpContext.Current.Request.MapPath("/IFS_Query/Get_IFS_GL_Details.txt");
                string sqlQuery = System.IO.File.ReadAllText(path);
               // string fDate = String.Format("{ 0:d}", From_Date); 
               // string tDate = String.Format("{0:d}", To_Date);
                if (!string.IsNullOrEmpty(sqlQuery))
                {
                    sqlQuery = sqlQuery.Replace("@GL_ACC_ID", GL_ACC_ID);
                    sqlQuery = sqlQuery.Replace("@PAYMENT_MODE", paymentMode);
                    sqlQuery = sqlQuery.Replace("@FROM_DATE", From_Date.ToShortDateString());
                    sqlQuery = sqlQuery.Replace("@TO_DATE", To_Date.ToShortDateString());
                }
                using (var conn = IFS_DataConnection.OracleConnectionString)
                {
                    conn.Open();
                    using (var comm = new OracleCommand(sqlQuery, conn))
                    {
                        using (var rdr = comm.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                object CASH_BOOK_ID = !DBNull.Value.Equals(rdr["Cash_Book"]) ? rdr["Cash_Book"].ToString() : string.Empty;
                                object FROM_DATE = !DBNull.Value.Equals(rdr["From_Date"]) ? rdr["From_Date"].ToString() : string.Empty;
                                object TO_DATE = !DBNull.Value.Equals(rdr["To_Date"]) ? rdr["To_Date"].ToString() : string.Empty;
                                object TRANSACTION_TYPE = !DBNull.Value.Equals(rdr["Transaction_Type"]) ? rdr["Transaction_Type"].ToString() : string.Empty;
                                object VOUCHER_NO = !DBNull.Value.Equals(rdr["Voucher_No"]) ? rdr["Voucher_No"].ToString() : string.Empty;
                                object VOUCHER_TYPE = !DBNull.Value.Equals(rdr["Voucher_Type"]) ? rdr["Voucher_Type"].ToString() : string.Empty;
                                object SERIES_ID = !DBNull.Value.Equals(rdr["Series_ID"]) ? rdr["Series_ID"].ToString() : string.Empty;
                                object DOCUMENT_TYPE = !DBNull.Value.Equals(rdr["Document_Type"]) ? rdr["Document_Type"].ToString() : string.Empty;
                                object DOCUMENTNO = !DBNull.Value.Equals(rdr["Document_N0"]) ? rdr["Document_N0"].ToString() : string.Empty;
                                object AMOUNT = !DBNull.Value.Equals(rdr["Amount"]) ? rdr["Amount"].ToString() : string.Empty;
                                object TRANSACTION_DATE = !DBNull.Value.Equals(rdr["Transaction_Date"]) ? rdr["Transaction_Date"].ToString() : string.Empty;
                                object CUSTOMER_ID = !DBNull.Value.Equals(rdr["Customer_ID"]) ? rdr["Customer_ID"].ToString() : string.Empty;
                                object SITE_ID = !DBNull.Value.Equals(rdr["Site_ID"]) ? rdr["Site_ID"].ToString() : string.Empty;
                                object SITE_NAME = !DBNull.Value.Equals(rdr["Site_Name"]) ? rdr["Site_Name"].ToString() : string.Empty;
                                object REFERENCE = !DBNull.Value.Equals(rdr["Referance"]) ? rdr["Referance"].ToString() : string.Empty;
                                object REMARKS = !DBNull.Value.Equals(rdr["Remarks"]) ? rdr["Remarks"].ToString() : string.Empty;
                                object BANK_ID = !DBNull.Value.Equals(rdr["Bank_ID"]) ? rdr["Bank_ID"].ToString() : string.Empty;
                                object BRANCH_ID = !DBNull.Value.Equals(rdr["Branch_ID"]) ? rdr["Branch_ID"].ToString() : string.Empty;


                                tempGl = new IFS_GL { CASH_BOOK_ID = CASH_BOOK_ID.ToString(),FROM_DATE =FROM_DATE.ToString(),TO_DATE=TO_DATE.ToString(),
                                                    TRANSACTION_TYPE =TRANSACTION_TYPE.ToString(),VOUCHER_NO =VOUCHER_NO.ToString(),VOUCHER_TYPE =VOUCHER_TYPE.ToString(),
                                                    SERIES_ID =SERIES_ID.ToString(),DOCUMENT_TYPE =DOCUMENT_TYPE.ToString(),DOCUMENTNO =DOCUMENTNO.ToString(),AMOUNT =Convert.ToDouble(AMOUNT),
                                                    TRANSACTION_DATE =Convert.ToDateTime(TRANSACTION_DATE),CUSTOMER_ID =CUSTOMER_ID.ToString(),SITE_ID =SITE_ID.ToString(),SITE_NAME =SITE_NAME.ToString(),
                                                    REFERENCE =REFERENCE.ToString(),REMARKS =REMARKS.ToString(),BANK_ID =BANK_ID.ToString(),BRANCH_ID =BRANCH_ID.ToString()};

                                listGL.Add(tempGl);
                            }
                            rdr.Close();
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.IFS.DataAccess", ex, "IFSDataAccess", "GetIFSGL_Details");
            }
            return listGL;
        }
    }
}
