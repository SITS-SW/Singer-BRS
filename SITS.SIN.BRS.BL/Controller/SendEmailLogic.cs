using Oracle.DataAccess.Client;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SITS.SIN.BRS.BL.Controller
{
    public class SendEmailLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public void SendUR2Email(string imagePath)
        {

           
            var siteList = new List<TBL_SITEMASTER>();
            try
            {
                siteList = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1).ToList();
                foreach (var item in siteList)
                {

                    var result = (from a in sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == item.ID && x.ISACTIVE == 1)
                                  join b in sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATUS == 295) on a.ID equals b.SITEID
                                  join c in sBRSEntities.TBL_UNDERREMITANCEREASON.Where(x => x.ISACTIVE == 1 && x.ISEMAIL == 1) on b.REASONID equals c.ID
                                  join d in sBRSEntities.TBL_PAYMENTMODE on b.TRANSACTIONPAYMENTMODE equals d.ID
                                  join e in sBRSEntities.TBL_BANKMASTER on b.TRANSACTIONBANKID equals e.ID

                                  select new
                                  {
                                      DOCUMENTNO = b.DOCUMENTNO,
                                      TRANSACTIONDATE = b.TRANSACTIONDATE,
                                      SITENAME = a.NAME,
                                      BANK = e.NAME,
                                      AMOUNT = b.AMOUNT,
                                      PAYMENTMODE = d.NAME,
                                      REASON = c.REASON
                                  })
                                .ToList();

                    if (result.Count > 0)
                    {


                        //HttpRequest request = HttpContext.Current.Request;
                        //string path = HttpContext.Current.Server.MapPath("~/Images/emailsign.png");
                        LinkedResource Img = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                        Img.ContentId = "emailsign";
                        string messageBody = "<font>Dear BM, <br> <br> Please note we have identified below Under Remittance relating to your location. Take immediate action to settle them. : </font><br><br>";

                        string htmlTableStart = "<table style=\"border-collapse:collapse; text-align:center;\" >";
                        string htmlTableEnd = "</table>";
                        string htmlHeaderRowStart = "<tr style=\"background-color:#6FA1D2; color:#ffffff;\">";
                        string htmlHeaderRowEnd = "</tr>";
                        string htmlTrStart = "<tr style=\"color:#555555;\">";
                        string htmlTrEnd = "</tr>";
                        string htmlTdStart = "<td style=\" border-color:#5c87b2; border-style:solid; border-width:thin; padding: 5px;\">";
                        string htmlTdEnd = "</td>";
                        messageBody += htmlTableStart;
                        messageBody += htmlHeaderRowStart;
                        messageBody += htmlTdStart + "Site" + htmlTdEnd;
                        messageBody += htmlTdStart + "Document No" + htmlTdEnd;
                        messageBody += htmlTdStart + "Payment Mode" + htmlTdEnd;
                        messageBody += htmlTdStart + "Amount" + htmlTdEnd;
                        messageBody += htmlTdStart + "Transaction Date" + htmlTdEnd;
                        messageBody += htmlTdStart + "UR Reason" + htmlTdEnd;

                        messageBody += htmlHeaderRowEnd;
                        foreach (var rItem in result)
                        {
                            messageBody = messageBody + htmlTrStart;
                            messageBody = messageBody + htmlTdStart + rItem.SITENAME + htmlTdEnd;
                            messageBody = messageBody + htmlTdStart + rItem.DOCUMENTNO + htmlTdEnd; //adding student name  
                            messageBody = messageBody + htmlTdStart + rItem.PAYMENTMODE + htmlTdEnd; //adding DOB   
                            messageBody = messageBody + htmlTdStart + rItem.AMOUNT + htmlTdEnd; //adding Email  
                            messageBody = messageBody + htmlTdStart + rItem.TRANSACTIONDATE.Value.ToShortDateString() + htmlTdEnd;
                            messageBody = messageBody + htmlTdStart + rItem.REASON + htmlTdEnd;

                            messageBody = messageBody + htmlTrEnd;
                        }

                        messageBody = messageBody + htmlTableEnd;
                        string sigNature1 = "<br><font>Thank You.</font><br>";
                        string sigNature2 = "<font> NOTE: This is a system generated email. Please DO NOT REPLY. For further inquiries, please contact Treasury Department.</font><br>";

                        string sigNature5 = "<img src=cid:emailsign  id='img' alt='' width='500px' height='140px'/> <br>";
                        messageBody = messageBody + sigNature1;
                        messageBody = messageBody + sigNature2;
                        messageBody = messageBody + sigNature5;

                        MailMessage message = new MailMessage();
                        SmtpClient smtp = new SmtpClient();
                        message.From = new MailAddress("rslremittance@singersl.com");
                        message.To.Add(new MailAddress("dineshn@singersl.com"));
                        message.CC.Add(new MailAddress("nadeeshaa@singersl.com"));
                        message.CC.Add(new MailAddress("chathuriw@singersl.com"));
                        // message.CC.Add(new MailAddress("ToMailAddress"));
                        //message.CC.Add(new MailAddress("ToMailAddress")); 

                        message.Subject = "Under Remitence" + item.SITECODE + "-" + item.NAME;
                        message.IsBodyHtml = true; //to make message body as html  
                        AlternateView AV =
       AlternateView.CreateAlternateViewFromString(messageBody, null, MediaTypeNames.Text.Html);
                        AV.LinkedResources.Add(Img);
                        message.AlternateViews.Add(AV);
                        //message.Body = messageBody;
                        smtp.Port = 25;
                        smtp.Host = "slmomail.slmo.com"; //for gmail host  
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential("rslremittance@singersl.com", "$inrmit@2019");
                        smtp.EnableSsl = false;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.Send(message);
                    }
                    
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SendEmailLogic", "SendUREmail");

            }
        }
        public void SendUREmail(string imagePath)
        {

            bool Success = false;
            var siteList = new List<TBL_SITEMASTER>();
            var asAtDate = DateTime.Now.ToShortDateString();
            try
            {
                RecDataAccess dataAccess = new RecDataAccess();
                OracleParameter[] paramArray = new OracleParameter[1];
                paramArray[0] = new OracleParameter("P_USER", OracleDbType.Varchar2, 100);
                paramArray[0].Value = "Admin";
                
                Success = dataAccess.dbUpdateBySP(paramArray, "SP_SYNCRETCHEQUES");

                if (Success == true)
                {
                    var MaxRetId = sBRSEntities.TBL_RETURNCHEQUESUMMERY.Max(x => x.ID);
                    siteList = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1).ToList();
                    foreach (var item in siteList)
                    {
                        if (item.BRANCHMEMAIL != null && item.BRANCHMEMAIL != "")
                        {
                            var BMEmail = item.BRANCHMEMAIL;
                            var AMemail = item.AREAMEMAIL;
                            var DMEmail = item.BDMEMAIL;
                            var DistMEmail = item.DISTRICTMEMAIL;



                            var result = (from a in sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == item.ID && x.ISACTIVE == 1)
                                          join b in sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATUS == 295) on a.ID equals b.SITEID
                                          join c in sBRSEntities.TBL_UNDERREMITANCEREASON.Where(x => x.ISACTIVE == 1 && x.ISEMAIL == 1) on b.REASONID equals c.ID
                                          join d in sBRSEntities.TBL_PAYMENTMODE on b.TRANSACTIONPAYMENTMODE equals d.ID
                                          join e in sBRSEntities.TBL_BANKMASTER on b.TRANSACTIONBANKID equals e.ID

                                          select new
                                          {
                                              DOCUMENTNO = b.DOCUMENTNO,
                                              TRANSACTIONDATE = b.TRANSACTIONDATE,
                                              SITENAME = a.NAME,
                                              BANK = e.NAME,
                                              AMOUNT = b.AMOUNT,
                                              PAYMENTMODE = d.NAME,
                                              REASON = c.REASON
                                          })
                                        .ToList();

                            if (result.Count > 0)
                            {


                                //HttpRequest request = HttpContext.Current.Request;
                                //string path = HttpContext.Current.Server.MapPath("~/Images/emailsign.png");
                                LinkedResource Img = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                                Img.ContentId = "emailsign";
                                string messageBody = "<font>Dear BM, <br> <br> Please note we have identified below Under Remittance relating to your location. Take immediate action to settle them. : </font><br><br>";

                                string htmlTableStart = "<table style=\"border-collapse:collapse; text-align:center;\" >";
                                string htmlTableEnd = "</table>";
                                string htmlHeaderRowStart = "<tr style=\"background-color:#6FA1D2; color:#ffffff;\">";
                                string htmlHeaderRowEnd = "</tr>";
                                string htmlTrStart = "<tr style=\"color:#555555;\">";
                                string htmlTrEnd = "</tr>";
                                string htmlTdStart = "<td style=\" border-color:#5c87b2; border-style:solid; border-width:thin; padding: 5px;\">";
                                string htmlTdEnd = "</td>";
                                messageBody += htmlTableStart;
                                messageBody += htmlHeaderRowStart;
                                messageBody += htmlTdStart + "Site" + htmlTdEnd;
                                messageBody += htmlTdStart + "Document No" + htmlTdEnd;
                                messageBody += htmlTdStart + "Payment Mode" + htmlTdEnd;
                                messageBody += htmlTdStart + "Amount" + htmlTdEnd;
                                messageBody += htmlTdStart + "Transaction Date" + htmlTdEnd;
                                messageBody += htmlTdStart + "UR Reason" + htmlTdEnd;

                                messageBody += htmlHeaderRowEnd;
                                foreach (var rItem in result)
                                {
                                    messageBody = messageBody + htmlTrStart;
                                    messageBody = messageBody + htmlTdStart + rItem.SITENAME + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.DOCUMENTNO + htmlTdEnd; //adding student name  
                                    messageBody = messageBody + htmlTdStart + rItem.PAYMENTMODE + htmlTdEnd; //adding DOB   
                                    messageBody = messageBody + htmlTdStart + rItem.AMOUNT + htmlTdEnd; //adding Email  
                                    messageBody = messageBody + htmlTdStart + rItem.TRANSACTIONDATE.Value.ToShortDateString() + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.REASON + htmlTdEnd;

                                    messageBody = messageBody + htmlTrEnd;
                                }

                                messageBody = messageBody + htmlTableEnd;
                                string sigNature1 = "<br><font>Thank You.</font><br>";
                                string sigNature2 = "<font> NOTE: This is a system generated email. Please DO NOT REPLY. For further inquiries, please contact Treasury Department.</font><br>";

                                string sigNature5 = "<img src=cid:emailsign  id='img' alt='' width='500px' height='140px'/> <br>";
                                messageBody = messageBody + sigNature1;
                                messageBody = messageBody + sigNature2;
                                messageBody = messageBody + sigNature5;

                                MailMessage message = new MailMessage();
                                SmtpClient smtp = new SmtpClient();
                                message.From = new MailAddress("rslremittance@singersl.com");
                              
                                message.To.Add(new MailAddress(BMEmail));
                                if (AMemail != null && AMemail != "")
                                {
                                    message.CC.Add(new MailAddress(AMemail));
                                }
                                if (DMEmail != null && DMEmail != "")
                                {
                                    message.CC.Add(new MailAddress(DMEmail));
                                }
                                if (DistMEmail != null && DistMEmail != "")
                                {
                                    message.CC.Add(new MailAddress(DistMEmail));
                                }

                              
                               

                                message.Subject = "Under Remitence" + item.SITECODE + "-" + item.NAME;
                                message.IsBodyHtml = true; //to make message body as html  
                                AlternateView AV =
               AlternateView.CreateAlternateViewFromString(messageBody, null, MediaTypeNames.Text.Html);
                                AV.LinkedResources.Add(Img);
                                message.AlternateViews.Add(AV);
                                //message.Body = messageBody;
                                smtp.Port = 25;
                                smtp.Host = "slmomail.slmo.com"; //for gmail host  
                                smtp.UseDefaultCredentials = false;
                                smtp.Credentials = new NetworkCredential("rslremittance@singersl.com", "$inrmit@2019");
                                smtp.EnableSsl = false;
                                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                                smtp.Send(message);


                            }

                            var retCHList = sBRSEntities.TBL_RETURNCHEQUEDETAIL.Where(x => x.RCSUMMERYID == MaxRetId && x.SITE == item.SITECODE).ToList();
                            if (retCHList.Count > 0)
                            {
                                LinkedResource Img = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                                Img.ContentId = "emailsign";
                                string messageBody = "<font>Dear BM, <br> <br> We have noted below cheque(s) has returned. Please take immediate action to settle it : </font><br><br>";

                                string htmlTableStart = "<table style=\"border-collapse:collapse; text-align:center;\" >";
                                string htmlTableEnd = "</table>";
                                string htmlHeaderRowStart = "<tr style=\"background-color:#6FA1D2; color:#ffffff;\">";
                                string htmlHeaderRowEnd = "</tr>";
                                string htmlTrStart = "<tr style=\"color:#555555;\">";
                                string htmlTrEnd = "</tr>";
                                string htmlTdStart = "<td style=\" border-color:#5c87b2; border-style:solid; border-width:thin; padding: 5px;\">";
                                string htmlTdEnd = "</td>";
                                messageBody += htmlTableStart;
                                messageBody += htmlHeaderRowStart;
                                messageBody += htmlTdStart + "Site" + htmlTdEnd;
                                messageBody += htmlTdStart + "Cheque No" + htmlTdEnd;
                                messageBody += htmlTdStart + "Invoice No" + htmlTdEnd;
                                messageBody += htmlTdStart + "Returned Reason" + htmlTdEnd;
                                messageBody += htmlTdStart + "RSL Period" + htmlTdEnd;
                                messageBody += htmlTdStart + "Cheque Amount" + htmlTdEnd;
                                messageBody += htmlTdStart + "Bank Charge" + htmlTdEnd;
                                messageBody += htmlTdStart + "Interest Charge" + htmlTdEnd;

                                messageBody += htmlHeaderRowEnd;
                                foreach (var rItem in retCHList)
                                {
                                    messageBody = messageBody + htmlTrStart;
                                    messageBody = messageBody + htmlTdStart + rItem.SITE_DESC + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.CHEQUE_NO + htmlTdEnd; //adding student name  
                                    messageBody = messageBody + htmlTdStart + rItem.INVOICE_NO + htmlTdEnd; //adding DOB   
                                    messageBody = messageBody + htmlTdStart + rItem.REMARKS + htmlTdEnd; //adding Email  
                                    messageBody = messageBody + htmlTdStart + rItem.RSL_PERIOD + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.INVOICE_AMOUNT + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.PDRB_AMOUNT + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.PDRI_AMOUNT + htmlTdEnd;



                                    messageBody = messageBody + htmlTrEnd;
                                }

                                messageBody = messageBody + htmlTableEnd;
                                string sigNature1 = "<br><font>Thank You.</font><br>";
                                string sigNature2 = "<font> NOTE: This is a system generated email. Please DO NOT REPLY. For further inquiries, please contact Treasury Department.</font><br>";

                                string sigNature5 = "<img src=cid:emailsign  id='img' alt='' width='500px' height='140px'/> <br>";
                                messageBody = messageBody + sigNature1;
                                messageBody = messageBody + sigNature2;
                                messageBody = messageBody + sigNature5;

                                MailMessage message = new MailMessage();
                                SmtpClient smtp = new SmtpClient();
                                message.From = new MailAddress("rslremittance@singersl.com");
                                message.To.Add(new MailAddress(BMEmail));
                                if (AMemail != null && AMemail != "")
                                {
                                    message.CC.Add(new MailAddress(AMemail));
                                }
                                if (DMEmail != null && DMEmail != "")
                                {
                                    message.CC.Add(new MailAddress(DMEmail));
                                }
                                if (DistMEmail != null && DistMEmail != "")
                                {
                                    message.CC.Add(new MailAddress(DistMEmail));
                                }
                                message.CC.Add(new MailAddress("sashinikad@singersl.com"));
                                message.Subject = "Return Cheque as at "+ asAtDate +"--" + item.SITECODE + "-" + item.NAME;
                                message.IsBodyHtml = true; //to make message body as html  
                                AlternateView AV =
               AlternateView.CreateAlternateViewFromString(messageBody, null, MediaTypeNames.Text.Html);
                                AV.LinkedResources.Add(Img);
                                message.AlternateViews.Add(AV);
                                //message.Body = messageBody;
                                smtp.Port = 25;
                                smtp.Host = "slmomail.slmo.com"; //for gmail host  
                                smtp.UseDefaultCredentials = false;
                                smtp.Credentials = new NetworkCredential("rslremittance@singersl.com", "$inrmit@2019");
                                smtp.EnableSsl = false;
                                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                                smtp.Send(message);
                            }
                        }

                    }
                }
                else
                {
                    siteList = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1).ToList();
                    foreach (var item in siteList)
                    {
                        if (item.BRANCHMEMAIL != null && item.BRANCHMEMAIL != "")
                        {
                            var BMEmail = item.BRANCHMEMAIL;
                            var AMemail = item.AREAMEMAIL;
                            var DMEmail = item.BDMEMAIL;
                            var DistMEmail = item.DISTRICTMEMAIL;



                            var result = (from a in sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == item.ID && x.ISACTIVE == 1)
                                          join b in sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATUS == 295) on a.ID equals b.SITEID
                                          join c in sBRSEntities.TBL_UNDERREMITANCEREASON.Where(x => x.ISACTIVE == 1 && x.ISEMAIL == 1) on b.REASONID equals c.ID
                                          join d in sBRSEntities.TBL_PAYMENTMODE on b.TRANSACTIONPAYMENTMODE equals d.ID
                                          join e in sBRSEntities.TBL_BANKMASTER on b.TRANSACTIONBANKID equals e.ID

                                          select new
                                          {
                                              DOCUMENTNO = b.DOCUMENTNO,
                                              TRANSACTIONDATE = b.TRANSACTIONDATE,
                                              SITENAME = a.NAME,
                                              BANK = e.NAME,
                                              AMOUNT = b.AMOUNT,
                                              PAYMENTMODE = d.NAME,
                                              REASON = c.REASON
                                          })
                                        .ToList();

                            if (result.Count > 0)
                            {


                                //HttpRequest request = HttpContext.Current.Request;
                                //string path = HttpContext.Current.Server.MapPath("~/Images/emailsign.png");
                                LinkedResource Img = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                                Img.ContentId = "emailsign";
                                string messageBody = "<font>Dear BM, <br> <br> Please note we have identified below Under Remittance relating to your location. Take immediate action to settle them. : </font><br><br>";

                                string htmlTableStart = "<table style=\"border-collapse:collapse; text-align:center;\" >";
                                string htmlTableEnd = "</table>";
                                string htmlHeaderRowStart = "<tr style=\"background-color:#6FA1D2; color:#ffffff;\">";
                                string htmlHeaderRowEnd = "</tr>";
                                string htmlTrStart = "<tr style=\"color:#555555;\">";
                                string htmlTrEnd = "</tr>";
                                string htmlTdStart = "<td style=\" border-color:#5c87b2; border-style:solid; border-width:thin; padding: 5px;\">";
                                string htmlTdEnd = "</td>";
                                messageBody += htmlTableStart;
                                messageBody += htmlHeaderRowStart;
                                messageBody += htmlTdStart + "Site" + htmlTdEnd;
                                messageBody += htmlTdStart + "Document No" + htmlTdEnd;
                                messageBody += htmlTdStart + "Payment Mode" + htmlTdEnd;
                                messageBody += htmlTdStart + "Amount" + htmlTdEnd;
                                messageBody += htmlTdStart + "Transaction Date" + htmlTdEnd;
                                messageBody += htmlTdStart + "UR Reason" + htmlTdEnd;

                                messageBody += htmlHeaderRowEnd;
                                foreach (var rItem in result)
                                {
                                    messageBody = messageBody + htmlTrStart;
                                    messageBody = messageBody + htmlTdStart + rItem.SITENAME + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.DOCUMENTNO + htmlTdEnd; //adding student name  
                                    messageBody = messageBody + htmlTdStart + rItem.PAYMENTMODE + htmlTdEnd; //adding DOB   
                                    messageBody = messageBody + htmlTdStart + rItem.AMOUNT + htmlTdEnd; //adding Email  
                                    messageBody = messageBody + htmlTdStart + rItem.TRANSACTIONDATE.Value.ToShortDateString() + htmlTdEnd;
                                    messageBody = messageBody + htmlTdStart + rItem.REASON + htmlTdEnd;

                                    messageBody = messageBody + htmlTrEnd;
                                }

                                messageBody = messageBody + htmlTableEnd;
                                string sigNature1 = "<br><font>Thank You.</font><br>";
                                string sigNature2 = "<font> NOTE: This is a system generated email. Please DO NOT REPLY. For further inquiries, please contact Treasury Department.</font><br>";

                                string sigNature5 = "<img src=cid:emailsign  id='img' alt='' width='500px' height='140px'/> <br>";
                                messageBody = messageBody + sigNature1;
                                messageBody = messageBody + sigNature2;
                                messageBody = messageBody + sigNature5;

                                MailMessage message = new MailMessage();
                                SmtpClient smtp = new SmtpClient();

                                message.From = new MailAddress("rslremittance@singersl.com");
                                message.To.Add(new MailAddress(BMEmail));
                                if (AMemail != null && AMemail != "")
                                {
                                    message.CC.Add(new MailAddress(AMemail));
                                }
                                if (DMEmail != null && DMEmail != "")
                                {
                                    message.CC.Add(new MailAddress(DMEmail));
                                }
                                if (DistMEmail != null && DistMEmail != "")
                                {
                                    message.CC.Add(new MailAddress(DistMEmail));
                                }

                                message.Subject = "Under Remitence" + item.SITECODE + "-" + item.NAME;
                                message.IsBodyHtml = true; //to make message body as html  
                                AlternateView AV =
               AlternateView.CreateAlternateViewFromString(messageBody, null, MediaTypeNames.Text.Html);
                                AV.LinkedResources.Add(Img);
                                message.AlternateViews.Add(AV);
                                //message.Body = messageBody;
                                smtp.Port = 25;
                                smtp.Host = "slmomail.slmo.com"; //for gmail host  
                                smtp.UseDefaultCredentials = false;
                                smtp.Credentials = new NetworkCredential("rslremittance@singersl.com", "$inrmit@2019");
                                smtp.EnableSsl = false;
                                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                                smtp.Send(message);
                            }


                        }

                    }
                }

               
               
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SendEmailLogic", "SendUREmail");
               
            }
        }

        //public void SendRCEmail(string imagePath)
        //{

        //    bool Success = false;
        //    var siteList = new List<TBL_SITEMASTER>();

        //    try
        //    {
        //        RecDataAccess dataAccess = new RecDataAccess();
        //        OracleParameter[] paramArray = new OracleParameter[1];
        //        paramArray[0] = new OracleParameter("P_USER", OracleDbType.Varchar2, 100);
        //        paramArray[0].Value = "Admin";

        //        Success = dataAccess.dbUpdateBySP(paramArray, "SP_SYNCRETCHEQUES");

        //        if (Success == true)
        //        {
        //            var MaxRetId = sBRSEntities.TBL_RETURNCHEQUESUMMERY.Max(x => x.ID);
        //            var RetChecKList = sBRSEntities.TBL_RETURNCHEQUEDETAIL.Where(x => x.RCSUMMERYID == MaxRetId).ToList().GroupBy(x => x.SITE);

        //            if (RetChecKList.Count() > 0)
        //            {
                       
        //                foreach (var item in RetChecKList)
        //                {
        //                    var siteDetail = sBRSEntities.TBL_SITEMASTER.FirstOrDefault(x=> x.SITECODE == item.Key);
        //                    if (siteDetail != null)
        //                    {
        //                        if (siteDetail.BRANCHMEMAIL != null && siteDetail.BRANCHMEMAIL != "")
        //                        {
        //                            var BMEmail = siteDetail.BRANCHMEMAIL;
        //                            var AMemail = siteDetail.AREAMEMAIL;
        //                            var DMEmail = siteDetail.BDMEMAIL;
        //                            var DistMEmail = siteDetail.DISTRICTMEMAIL;



        //                            var result = (from a in sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == item.ID && x.ISACTIVE == 1)
        //                                          join b in sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.STATUS == 295) on a.ID equals b.SITEID
        //                                          join c in sBRSEntities.TBL_UNDERREMITANCEREASON.Where(x => x.ISACTIVE == 1 && x.ISEMAIL == 1) on b.REASONID equals c.ID
        //                                          join d in sBRSEntities.TBL_PAYMENTMODE on b.TRANSACTIONPAYMENTMODE equals d.ID
        //                                          join e in sBRSEntities.TBL_BANKMASTER on b.TRANSACTIONBANKID equals e.ID

        //                                          select new
        //                                          {
        //                                              DOCUMENTNO = b.DOCUMENTNO,
        //                                              TRANSACTIONDATE = b.TRANSACTIONDATE,
        //                                              SITENAME = a.NAME,
        //                                              BANK = e.NAME,
        //                                              AMOUNT = b.AMOUNT,
        //                                              PAYMENTMODE = d.NAME,
        //                                              REASON = c.REASON
        //                                          })
        //                                        .ToList();

        //                            if (result.Count > 0)
        //                            {


        //                                //HttpRequest request = HttpContext.Current.Request;
        //                                //string path = HttpContext.Current.Server.MapPath("~/Images/emailsign.png");
        //                                LinkedResource Img = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
        //                                Img.ContentId = "emailsign";
        //                                string messageBody = "<font>Dear BM, <br> <br> Please note we have identified below Under Remittance relating to your location. Take immediate action to settle them. : </font><br><br>";

        //                                string htmlTableStart = "<table style=\"border-collapse:collapse; text-align:center;\" >";
        //                                string htmlTableEnd = "</table>";
        //                                string htmlHeaderRowStart = "<tr style=\"background-color:#6FA1D2; color:#ffffff;\">";
        //                                string htmlHeaderRowEnd = "</tr>";
        //                                string htmlTrStart = "<tr style=\"color:#555555;\">";
        //                                string htmlTrEnd = "</tr>";
        //                                string htmlTdStart = "<td style=\" border-color:#5c87b2; border-style:solid; border-width:thin; padding: 5px;\">";
        //                                string htmlTdEnd = "</td>";
        //                                messageBody += htmlTableStart;
        //                                messageBody += htmlHeaderRowStart;
        //                                messageBody += htmlTdStart + "Site" + htmlTdEnd;
        //                                messageBody += htmlTdStart + "Document No" + htmlTdEnd;
        //                                messageBody += htmlTdStart + "Payment Mode" + htmlTdEnd;
        //                                messageBody += htmlTdStart + "Amount" + htmlTdEnd;
        //                                messageBody += htmlTdStart + "Transaction Date" + htmlTdEnd;
        //                                messageBody += htmlTdStart + "UR Reason" + htmlTdEnd;

        //                                messageBody += htmlHeaderRowEnd;
        //                                foreach (var rItem in result)
        //                                {
        //                                    messageBody = messageBody + htmlTrStart;
        //                                    messageBody = messageBody + htmlTdStart + rItem.SITENAME + htmlTdEnd;
        //                                    messageBody = messageBody + htmlTdStart + rItem.DOCUMENTNO + htmlTdEnd; //adding student name  
        //                                    messageBody = messageBody + htmlTdStart + rItem.PAYMENTMODE + htmlTdEnd; //adding DOB   
        //                                    messageBody = messageBody + htmlTdStart + rItem.AMOUNT + htmlTdEnd; //adding Email  
        //                                    messageBody = messageBody + htmlTdStart + rItem.TRANSACTIONDATE.Value.ToShortDateString() + htmlTdEnd;
        //                                    messageBody = messageBody + htmlTdStart + rItem.REASON + htmlTdEnd;

        //                                    messageBody = messageBody + htmlTrEnd;
        //                                }

        //                                messageBody = messageBody + htmlTableEnd;
        //                                string sigNature1 = "<br><font>Thank You.</font><br>";
        //                                string sigNature2 = "<font> NOTE: This is a system generated email. Please DO NOT REPLY. For further inquiries, please contact Treasury Department.</font><br>";

        //                                string sigNature5 = "<img src=cid:emailsign  id='img' alt='' width='500px' height='140px'/> <br>";
        //                                messageBody = messageBody + sigNature1;
        //                                messageBody = messageBody + sigNature2;
        //                                messageBody = messageBody + sigNature5;

        //                                MailMessage message = new MailMessage();
        //                                SmtpClient smtp = new SmtpClient();
        //                                message.From = new MailAddress("rslremittance@singersl.com");
        //                                message.To.Add(new MailAddress(BMEmail));
        //                                message.CC.Add(new MailAddress(AMemail));
        //                                message.CC.Add(new MailAddress(DMEmail));
        //                                message.CC.Add(new MailAddress(DistMEmail));

        //                                message.Subject = "Under Remitence" + item.SITECODE + "-" + item.NAME;
        //                                message.IsBodyHtml = true; //to make message body as html  
        //                                AlternateView AV =
        //               AlternateView.CreateAlternateViewFromString(messageBody, null, MediaTypeNames.Text.Html);
        //                                AV.LinkedResources.Add(Img);
        //                                message.AlternateViews.Add(AV);
        //                                //message.Body = messageBody;
        //                                smtp.Port = 25;
        //                                smtp.Host = "slmomail.slmo.com"; //for gmail host  
        //                                smtp.UseDefaultCredentials = false;
        //                                smtp.Credentials = new NetworkCredential("rslremittance@singersl.com", "$inrmit@2019");
        //                                smtp.EnableSsl = false;
        //                                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
        //                                smtp.Send(message);


        //                            }

        //                            var retCHList = sBRSEntities.TBL_RETURNCHEQUEDETAIL.Where(x => x.RCSUMMERYID == MaxRetId && x.SITE == item.SITECODE).ToList();
        //                            if (retCHList.Count > 0)
        //                            {

        //                            }
        //                        }
        //                    }
                          

        //                }
        //            }
                    
                    
                    
        //        }
               


        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SendEmailLogic", "SendUREmail");

        //    }
        //}



    }
}
