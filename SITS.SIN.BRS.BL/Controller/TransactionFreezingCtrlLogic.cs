using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.EKR.Logic.Utility;
using System.Net.Mail;
using System.Net;
using System.Configuration;
using System.IO;
using System.Web;

namespace SITS.SIN.BRS.BL.Controller
{
    public class TransactionFreezingCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TBL_BANKMASTER> GetBankMasterList(string department)
        {
            var tbl_BANKMASTERList = new List<TBL_BANKMASTER>();
            try
            {
                if (department != "Finance")
                {
                    tbl_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                    tbl_BANKMASTERList.Add(new TBL_BANKMASTER() { ID = 0, BANKCODE = "-ALL", NAME = "" });
                    tbl_BANKMASTERList = tbl_BANKMASTERList.OrderBy(x => x.ID).ToList();
                }
                else
                {
                    tbl_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                }
                return tbl_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }

        public List<TBL_PAYMENTMODE> GetPaymentMode()
        {
            var tblPaymentModeList = new List<TBL_PAYMENTMODE>();

            try
            {
                tblPaymentModeList = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ISACTIVE == 1).ToList();

                return tblPaymentModeList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "GetPaymentMode");
                return tblPaymentModeList;
            }
        }

        public List<TBL_USERROLE> GetRoles()
        {
            var tblRolesList = new List<TBL_USERROLE>();

            try
            {
                tblRolesList = sBRSEntities.TBL_USERROLE.Where(x => x.ISACTIVE == 1).ToList();

                return tblRolesList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "GetRoles");
                return tblRolesList;
            }
        }

        public List<TBL_RSLPERIODMASTER> GetActiveRslPeriodList()
        {
            var tBL_RSLPERIODMASTERList = new List<TBL_RSLPERIODMASTER>();
            var tBL_RSLPERIODMASTERListRet = new List<TBL_RSLPERIODMASTER>();

            try
            {
                tBL_RSLPERIODMASTERList = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ISACTIVE == 1 && x.STATUS != "300").ToList();
                tBL_RSLPERIODMASTERListRet = tBL_RSLPERIODMASTERList.OrderByDescending(x => x.STARTDATE).ToList();
                return tBL_RSLPERIODMASTERListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "GetActiveRslPeriodList");
                return tBL_RSLPERIODMASTERListRet;
            }
        }

        public bool UpdateTransactionFreezing(int bankID, int payementMode, int rslPeriodID, string department, string currentUser, string currentLocation)
        {
            var success = false;
            var listfreezeMatchTresury = new List<TBL_RECONCILEGLDETAIL>();
            var listfreezeURTresury = new List<TBL_RECONCILEGLDETAIL>();
            var listfreezeNotFoundTresury = new List<TBL_RECONCILEGLDETAIL>();
            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
            var tBL_FREEZEDETAIL = new TBL_SYSTEMFREEZINGDETAIL();
            var countMatchAttained = 0;
            var countTotalrecords = 0;
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    if (rslPeriodID != 0)
                    {
                        var listRSL = GetRSLDatePeriod(rslPeriodID);
                        DateTime fromDate = Convert.ToDateTime(listRSL.STARTDATE.ToString());
                        DateTime toDate = Convert.ToDateTime(listRSL.ENDDATE.ToString());


                        if (department == "Tresury")
                        {

                            //----Matched Freeze-------------------------------
                            if (bankID != 0)
                            {
                                listfreezeMatchTresury = sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                                .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && z.STATUS != 0 && z.STATUS != 5 && z.STATUS != 25 && z.STATUS != 45 && z.STATUS != 60 && z.TRANSACTIONBANKID == bankID && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID != 1 && z.ACCOUNTTYPE == "Credit").ToList();
                            }
                            else
                            {
                                listfreezeMatchTresury = sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                                .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && z.STATUS != 0 && z.STATUS != 5 && z.STATUS != 25 && z.STATUS != 45 && z.STATUS != 60 && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID != 1 && z.ACCOUNTTYPE == "Credit").ToList();
                            }

                            foreach (var itemMatchHistory in listfreezeMatchTresury)
                            {

                             

                                tBL_FREEZEDETAIL = new TBL_SYSTEMFREEZINGDETAIL
                                {
                                    REC_DETAIL_ID = itemMatchHistory.ID,
                                    FREEZEDATE = DateTime.Now,
                                    FREEZETYPE = 1,
                                    DEPARTMENT = currentLocation,
                                    ISACTIVE = 1,
                                    CREATEDBY = currentUser,
                                    CREATEDDATETIME = DateTime.Now,
                                    CREATEDLOCATION = currentLocation

                                };
                                sBRSEntities.TBL_SYSTEMFREEZINGDETAIL.Add(tBL_FREEZEDETAIL);
                            }
                            sBRSEntities.SaveChanges();

                            foreach (var itemMatch in listfreezeMatchTresury)
                            {
                                //itemMatch.STATUS = 105;
                              
                                itemMatch.TRS_FRZ_ID = 1;
                            }
                            sBRSEntities.SaveChanges();
                            //--------------------------------------------------------------- ------------------
                            //----Send Email to Under remmitence-------------------------------
                            //if (bankID != 0)
                            //{
                            //    listfreezeURTresury = sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                            //    .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && (z.STATUS == 450 || z.STATUS == 475) && z.TRANSACTIONBANKID == bankID && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID == 1 && z.ACCOUNTTYPE == "Credit").ToList();
                            //}
                            //else
                            //{
                            //    listfreezeURTresury = sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                            //    .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && (z.STATUS == 450 || z.STATUS == 475) && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID == 1 && z.ACCOUNTTYPE == "Credit").ToList();
                            //}


                        }
                        success = true;
                        if (success)
                        {
                            countMatchAttained = Convert.ToInt32(sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                            .Where(z => (z.ISACTIVE == 1 && z.ISDELETE == 0 && z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && (z.TRS_FRZ_ID == 1) && (z.ACCOUNTTYPE == "Credit")).Select(z => z.ID).Count().ToString());

                            countTotalrecords = Convert.ToInt32(sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                            .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && (z.ACCOUNTTYPE == "Credit")).Select(z => z.ID).Count().ToString());

                            if (countMatchAttained == countTotalrecords)
                            {
                                var listItem = sBRSEntities.TBL_RSLPERIODMASTER.Where(x => x.ID == rslPeriodID);
                                foreach (var rslItem in listItem)
                                {
                                    rslItem.STATUS = "300";
                                    rslItem.MODIFIEDBY = currentUser;
                                    rslItem.MODIFIEDDATETIME = DateTime.Now;
                                    rslItem.MODIFIEDLOCATION = currentLocation;
                                }
                                sBRSEntities.SaveChanges();

                            }
                        }
                        transaction.Commit();
                        //SendEmailNotifications(listfreezeURTresury);
                    }

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "UpdateTransactionFreezing");
                }
            }
            return success;
        }

        public TBL_RSLPERIODMASTER GetRSLDatePeriod(int RSL_ID)
        {
            TBL_RSLPERIODMASTER listRSLPeriod = new TBL_RSLPERIODMASTER();
            try
            {
                listRSLPeriod = sBRSEntities.TBL_RSLPERIODMASTER.Find(RSL_ID);
                return listRSLPeriod;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "TransactionFreezingCtrlLogic", "GetRSLDatePeriod");
                return listRSLPeriod;
            }

        }

        public string ValidateFreezingByRSLPeriod(int bankID, int payementMode, int rslPeriodID, string department, string currentUser, string currentLocation)
        {
            var statusDesc = "";
            var countMatchAttained = 0;
            var countTotalrecords = 0;
            var listAttainHOTresury = new List<TBL_RECONCILEGLDETAIL>();
            try
            {
                if (rslPeriodID != 0)
                {
                    var listRSL = GetRSLDatePeriod(rslPeriodID);
                    DateTime fromDate = Convert.ToDateTime(listRSL.STARTDATE.ToString());
                    DateTime toDate = Convert.ToDateTime(listRSL.ENDDATE.ToString());
                    int SiteID = 0;

                    // Attain HAA001 ----------------------
                    //var listSite = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1 && x.SITECODE == "HAA01").ToList();
                    //SiteID = Convert.ToInt32(listSite.Select(x => x.ID).LastOrDefault());
                    //if (SiteID > 0)
                    //{
                    //    listAttainHOTresury = sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                    //    .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate)
                    //     && (z.STATUS == 5 || z.STATUS == 25 || z.STATUS == 45 || z.STATUS == 60 || z.STATUS == 305 || z.STATUS == 310 || z.STATUS == 315 || z.STATUS == 320 || z.STATUS == 505)
                    //     && z.ACCOUNTTYPE == "Credit" && z.SITEID == SiteID).ToList();

                    //    if (listAttainHOTresury.Any())
                    //    {
                    //        foreach (var item in listAttainHOTresury)
                    //        {
                    //            item.STATUS = 290;
                    //            item.MODIFIEDBY = currentUser;
                    //            item.MODIFIEDDATETIME = DateTime.Now;
                    //            item.MODIFIEDLOCATION = currentLocation;

                    //            var tBL_CASHBOOK_DETAILS = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(item.CASHBOOKID);

                    //            if(tBL_CASHBOOK_DETAILS != null)
                    //            {
                    //                tBL_CASHBOOK_DETAILS.STATUS = 290;

                    //            }
                    //        }
                    //        sBRSEntities.SaveChanges();
                    //    }

                    //}

                    //  -----------------------------------------------------------------
                    if (bankID != 0)
                    {
                        countMatchAttained = Convert.ToInt32(sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                        .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && z.STATUS != 0 && z.STATUS != 5 && z.STATUS != 25 && z.STATUS != 45 && z.STATUS != 60
                        && z.TRANSACTIONBANKID == bankID && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID != 1 && z.ACCOUNTTYPE == "Credit" && z.ISACTIVE == 1).Select(z => z.ID).Count().ToString());

                        countTotalrecords = Convert.ToInt32(sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                        .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && z.TRANSACTIONBANKID == bankID && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID != 1 && z.ACCOUNTTYPE == "Credit" && z.ISACTIVE == 1).Select(z => z.ID).Count().ToString());
                    }
                    else
                    {
                        countMatchAttained = Convert.ToInt32(sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                        .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && z.STATUS != 0 && z.STATUS != 5 && z.STATUS != 25 && z.STATUS != 45 && z.STATUS != 60
                        && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID != 1 && z.ACCOUNTTYPE == "Credit" && z.ISACTIVE == 1).Select(z => z.ID).Count().ToString());

                        countTotalrecords = Convert.ToInt32(sBRSEntities.TBL_RECONCILEGLSUMMARY.Join(sBRSEntities.TBL_RECONCILEGLDETAIL, x => x.ID, y => y.RECONCILEGLSUMMARYID, (x, y) => y)
                        .Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && (z.TRANSACTIONDATE >= fromDate && z.TRANSACTIONDATE <= toDate) && z.TRANSACTIONPAYMENTMODE == payementMode && z.TRS_FRZ_ID != 1 && z.ACCOUNTTYPE == "Credit" && z.ISACTIVE == 1).Select(z => z.ID).Count().ToString());
                    }
                    if (countMatchAttained != countTotalrecords)
                    {
                        statusDesc = "NOTMCHCOUNT";
                    }
                    else
                    {
                        statusDesc = "";
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "ValidateFreezingByRSLPeriod");
            }
            return statusDesc;
        }

        private void SendEmailNotifications(List<TBL_RECONCILEGLDETAIL> listfreezeAttainedTresury)
        {

            string emailBody = string.Empty;
            try
            {
                if (listfreezeAttainedTresury.Any())
                {
                    var listNotFoundTresuryEmail = listfreezeAttainedTresury.Where(x => x.UNDERREMITANCESTATUS == 1 && x.EMAIL_STATUS == 1);
                    if (listNotFoundTresuryEmail.Any())
                    {
                        var listAttainedTresuryGroupBy = listNotFoundTresuryEmail.GroupBy(x => x.SITEID).Select(x => x.First()).Distinct();
                        foreach (var itemUnderREM in listAttainedTresuryGroupBy)
                        {
                            List<Email> listTemp = new List<Email>();
                            var listEmail = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1 && x.ID == itemUnderREM.SITEID).FirstOrDefault(); ;
                            foreach (var item in listNotFoundTresuryEmail.Where(x => x.SITEID == itemUnderREM.SITEID))
                            {
                                Email tempEmailBody = new Email();
                                tempEmailBody.DocumentNo = item.DOCUMENTNO;
                                tempEmailBody.Amount = Convert.ToDecimal(item.AMOUNT);
                                tempEmailBody.Bank = item.TBL_BANKMASTER.NAME;
                                listTemp.Add(tempEmailBody);
                            }

                            if (listTemp.Any())
                            {
                                MailMessage mm = new MailMessage();
                                MailAddress fromMail = new MailAddress(ConfigurationManager.AppSettings["SMTP-EMAIL"].ToString());
                                mm.From = fromMail;
                                mm.To.Add(listEmail.BRANCHMEMAIL);
                                mm.CC.Add(listEmail.DISTRICTMEMAIL);
                                mm.CC.Add(listEmail.AREAMEMAIL);

                                mm.Subject = "Email For " + ConfigurationManager.AppSettings["EMAIL_HEADER"].ToString() + ".";
                                mm.Body = ReferenceEmail(listTemp);

                                mm.IsBodyHtml = true;
                                SmtpClient smtp = new SmtpClient();
                                smtp.Host = ConfigurationManager.AppSettings["SMTP"].ToString(); ;// "smtp.gmail.com";
                                NetworkCredential credential = new System.Net.NetworkCredential();
                                credential.UserName = ConfigurationManager.AppSettings["SMTP-EMAIL"].ToString();
                                credential.Password = ConfigurationManager.AppSettings["SMTP-PASSWORD"].ToString(); ;
                                smtp.UseDefaultCredentials = true;
                                smtp.Credentials = credential;
                                smtp.Port = int.Parse(ConfigurationManager.AppSettings["SMTP-PORT"].ToString());
                                smtp.EnableSsl = true;
                                //smtp.ClientCertificates.Add()
                                try
                                {
                                    smtp.Send(mm);
                                }
                                catch (SmtpFailedRecipientsException em)
                                {
                                    for (int i = 0; i < em.InnerExceptions.Length; i++)
                                    {
                                        SmtpStatusCode status = em.InnerExceptions[i].StatusCode;
                                        if (status == SmtpStatusCode.MailboxBusy ||
                                            status == SmtpStatusCode.MailboxUnavailable)
                                        {
                                            System.Threading.Thread.Sleep(5000);
                                            smtp.Send(mm);
                                        }
                                    }
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "SendEmailNotifications");
            }
        }

        public struct Email
        {
            public string DocumentNo { get; set; }
            public Decimal Amount { get; set; }
            public string Comment { get; set; }
            public string Bank { get; set; }
        }

        public static string ReferenceEmail(List<Email> emailBody)
        {
            string body = string.Empty;
            StringBuilder sb = new StringBuilder();
            try
            {
                using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/Email/NotFound.html")))
                {
                    body = reader.ReadToEnd();
                }
                sb.Append("<table border='1'>");

                sb.Append("<tr>");
                sb.Append("<th>Bank </th>");
                sb.Append("<th bgcolor='red' font-family='Times New Roman', Times, serif; font-style=italic;>Document No </th>");
                sb.Append("<th>Amount </th>");
                sb.Append("</tr>");
                foreach (var fxn in emailBody)
                {
                    sb.Append("<tr>");
                    sb.Append("<td >");
                    sb.Append(fxn.Bank);
                    sb.Append("</td>");
                    sb.Append("<td >");
                    sb.Append(fxn.DocumentNo);
                    sb.Append("</td>");
                    sb.Append("<td >");
                    sb.Append(fxn.Amount);
                    sb.Append("</td>");
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                body = body.Replace("{#RefNo}", sb.ToString());

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ReferenceEmail", "ReferenceEmail");
            }
            return body;
        }

        public bool UpdateTransactionFreezingFinance(int bankID, int payementMode, DateTime? FreezeDate, string department, string currentUser, string currentLocation)
        {
            var success = false;
            var listMatchfreezeFinance = new List<TBL_RECONCILEGLDETAIL>();
            var listUnMatchfreezeFinance = new List<TBL_RECONCILEGLDETAIL>();
            var tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY();
            var tBL_FREEZEDETAIL_FIN = new TBL_SYSTEMFREEZINGDETAIL();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    if (department == "Finance")
                    {
                        //----Matched Freeze-------------------------------
                        if (bankID != 0)
                        {
                            listMatchfreezeFinance = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && z.TRANSACTIONDATE <= FreezeDate && (z.STATUS == 140) && z.TRANSACTIONBANKID == bankID && z.TRANSACTIONPAYMENTMODE == payementMode).ToList();
                        }
                        foreach (var itemMatchHistory in listMatchfreezeFinance)
                        {

                            tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY
                            {
                                RECONCILEGLDETAILID = itemMatchHistory.RECONCILEGLSUMMARYID,
                                DOCUMENTNO = itemMatchHistory.DOCUMENTNO,
                                AMOUNT = Convert.ToDecimal(itemMatchHistory.AMOUNT),
                                MATCHEDSTATUS = itemMatchHistory.MATCHEDSTATUS,
                                UNDERREMITANCESTATUS = itemMatchHistory.UNDERREMITANCESTATUS,
                                TRANSACTIONBANKID = itemMatchHistory.TRANSACTIONBANKID,
                                REASONID = itemMatchHistory.REASONID,
                                TRANSACTIONPAYMENTMODE = itemMatchHistory.TRANSACTIONPAYMENTMODE.ToString(),
                                MANUALPUNCHSTATUS = itemMatchHistory.MNUALPUNCHSTATUS,
                                CCOFFLINESTATUS = itemMatchHistory.CCOFFLINESTATUS,
                                ACCOUNTTYPE = itemMatchHistory.ACCOUNTTYPE,
                                ISSUEDCHEQUESTATUS = itemMatchHistory.ISSUEDCHEQUESTATUS,
                                HEADOFFICEDEPOSITSTATUS = itemMatchHistory.HEADOFFICEDEPOSITSTATUS,
                                NOTE = itemMatchHistory.NOTE,
                                STATUS = itemMatchHistory.STATUS,
                                CREATEDLOCATION = itemMatchHistory.CREATEDLOCATION,
                                MODIFIEDBY = currentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = currentLocation,
                                CREATEDBY = itemMatchHistory.CREATEDBY,
                                CREATEDDATETIME = itemMatchHistory.CREATEDDATETIME,
                                ISACTIVE = itemMatchHistory.ISACTIVE
                            };
                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                        }
                        sBRSEntities.SaveChanges();

                        tBL_FREEZEDETAIL_FIN = new TBL_SYSTEMFREEZINGDETAIL
                        {
                            FREEZEDATE = DateTime.Now,
                            FREEZETYPE = 2,
                            DEPARTMENT = currentLocation,
                            ISACTIVE = 1,
                            CREATEDBY = currentUser,
                            CREATEDDATETIME = DateTime.Now,
                            CREATEDLOCATION = currentLocation

                        };
                        sBRSEntities.SaveChanges();
                        foreach (var itemMatch in listMatchfreezeFinance)
                        {
                            itemMatch.STATUS = 115;
                            itemMatch.MODIFIEDBY = currentUser;
                            itemMatch.MODIFIEDDATETIME = DateTime.Now;
                            itemMatch.MODIFIEDLOCATION = currentLocation;
                            itemMatch.FIN_FRZ_ID = tBL_FREEZEDETAIL_FIN.ID;
                        }
                        sBRSEntities.SaveChanges();
                        // --------------------------------------------------------------------------------------------------------------
                        //----UnMatched Freeze-------------------------------
                        if (bankID != 0)
                        {
                            listUnMatchfreezeFinance = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(z => z.ISACTIVE == 1 && z.ISDELETE == 0 && z.TRANSACTIONDATE <= FreezeDate && (z.STATUS == 145) && z.TRANSACTIONBANKID == bankID && z.TRANSACTIONPAYMENTMODE == payementMode).ToList();
                        }

                        foreach (var itemUnMatchHistory in listUnMatchfreezeFinance)
                        {
                            tBL_RECONCILEGLHISTORY = new TBL_RECONCILEGLHISTORY
                            {
                                RECONCILEGLDETAILID = itemUnMatchHistory.RECONCILEGLSUMMARYID,
                                DOCUMENTNO = itemUnMatchHistory.DOCUMENTNO,
                                AMOUNT = Convert.ToDecimal(itemUnMatchHistory.AMOUNT),
                                MATCHEDSTATUS = itemUnMatchHistory.MATCHEDSTATUS,
                                UNDERREMITANCESTATUS = itemUnMatchHistory.UNDERREMITANCESTATUS,
                                TRANSACTIONBANKID = itemUnMatchHistory.TRANSACTIONBANKID,
                                REASONID = itemUnMatchHistory.REASONID,
                                TRANSACTIONPAYMENTMODE = itemUnMatchHistory.TRANSACTIONPAYMENTMODE.ToString(),
                                MANUALPUNCHSTATUS = itemUnMatchHistory.MNUALPUNCHSTATUS,
                                CCOFFLINESTATUS = itemUnMatchHistory.CCOFFLINESTATUS,
                                ACCOUNTTYPE = itemUnMatchHistory.ACCOUNTTYPE,
                                ISSUEDCHEQUESTATUS = itemUnMatchHistory.ISSUEDCHEQUESTATUS,
                                HEADOFFICEDEPOSITSTATUS = itemUnMatchHistory.HEADOFFICEDEPOSITSTATUS,
                                NOTE = itemUnMatchHistory.NOTE,
                                STATUS = itemUnMatchHistory.STATUS,
                                CREATEDLOCATION = itemUnMatchHistory.CREATEDLOCATION,
                                MODIFIEDBY = currentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = currentLocation,
                                CREATEDBY = itemUnMatchHistory.CREATEDBY,
                                CREATEDDATETIME = itemUnMatchHistory.CREATEDDATETIME,
                                ISACTIVE = itemUnMatchHistory.ISACTIVE
                            };
                            sBRSEntities.TBL_RECONCILEGLHISTORY.Add(tBL_RECONCILEGLHISTORY);
                        }
                        tBL_FREEZEDETAIL_FIN = new TBL_SYSTEMFREEZINGDETAIL
                        {
                            FREEZEDATE = DateTime.Now,
                            FREEZETYPE = 2,
                            DEPARTMENT = currentLocation,
                            ISACTIVE = 1,
                            CREATEDBY = currentUser,
                            CREATEDDATETIME = DateTime.Now,
                            CREATEDLOCATION = currentLocation

                        };
                        sBRSEntities.SaveChanges();

                        foreach (var itemUnMatch in listUnMatchfreezeFinance)
                        {
                            itemUnMatch.STATUS = 120;
                            itemUnMatch.MODIFIEDBY = currentUser;
                            itemUnMatch.MODIFIEDDATETIME = DateTime.Now;
                            itemUnMatch.MODIFIEDLOCATION = currentLocation;
                            itemUnMatch.FIN_FRZ_ID = tBL_FREEZEDETAIL_FIN.ID;
                        }

                        //-----------------------------------------------------------------------

                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionFreezingCtrlLogic", "UpdateTransactionFreezing");
                }
            }
            return success;
        }
    }
}
