using Microsoft.Extensions.Logging;
using Microsoft.Reporting.WebForms;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using System.Configuration;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.Models;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Newtonsoft.Json;





using SITS.LDAP.Services;
using Novell.Directory.Ldap;
using System.DirectoryServices;
using SITS.SIN.BRS.BL.Models;
using static SITS.SIN.BRS.BL.Controller.ReportLogic;
using System.Net;
using System.Threading.Tasks;
using System.IO;
using System.IO.Compression;

namespace SITS.SIN.BRS.Controllers
{

    //[AuthorizeUser(AccessLevel = "Report")]
    public class ReportController : Controller
    {
        // GET: Reports
        ReportLogic reportlogic = new ReportLogic();
        // [AuthorizeUser(AccessLevel = "HomePage")]

        RunLdap runLdap = new RunLdap();

        [AuthorizeUser(AccessLevel = "BankRecDetailed")]
        public ActionResult Index(BankRecDetailed reportModel)
        {
            try
            {
                if (reportModel.Year != 0 && reportModel.Month != 0)
                {
                    var lastDayOfMonth = DateTime.DaysInMonth(reportModel.Year, reportModel.Month);
                    reportModel.toDate = new DateTime(reportModel.Year, reportModel.Month, lastDayOfMonth);

                }

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.toDate != null)
                {

                    var result = reportLogic.GetRecDetailData(reportModel.toDate, reportModel.type, reportModel.bank, User.UserId());


                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    if (reportModel.type == 5)//UR_CC
                    {
                        reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/BankRecDetailedForURCC.rdlc");

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_BANK_REC_DETAILED_FOR_URCC", result));
                    }
                    else if (reportModel.type == 1)//DNR CC
                    {
                        reportViewer.LocalReport.ReportPath =
                       Server.MapPath("~/Reports/RDLC/BankRecDetailedForDNRCC.rdlc");

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_BANK_REC_DETAILED_FOR_DNRCC", result));
                    }
                    else//other
                    {
                        reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/BankRecDetailed.rdlc");

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_DNRDETAIL", result));
                        // reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_SITEMASTER", result));
                    }

                    var type = reportlogic.reportStatus(reportModel.type);

                    //string bank = reportLogic.GetBankById(reportModel.bank);

                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    //param[0] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[0] = new ReportParameter("year", reportModel.Year.ToString(), false);
                    param[1] = new ReportParameter("month", reportModel.Month.ToString(), false);
                    param[2] = new ReportParameter("type", type, false);
                    param[3] = new ReportParameter("bank", bank, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;

                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "Index");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "AgingReport")]
        public ActionResult AgingReport(Aging reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.period != null && reportModel.type != null)
                {

                    var result = reportLogic.GetFilterTimePeriod(reportModel.period, reportModel.type, reportModel.bank, reportModel.area, reportModel.district, reportModel.site);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    var type = reportlogic.reportStatus(reportModel.type);
                    if (reportModel.type == 5)//UR CC
                    {
                        reportViewer.LocalReport.ReportPath =
                       Server.MapPath("~/Reports/RDLC/AgingReportForURCC.rdlc");

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_AGING_REPORT_URCC", result));


                    }
                    else if (reportModel.type == 1)//DNR CC
                    {
                        reportViewer.LocalReport.ReportPath =
                       Server.MapPath("~/Reports/RDLC/AgingReportForDNRCC.rdlc");

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_AGING_REPORT_FOR_DNRCC", result));

                    }
                    else
                    {
                        reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/AgingReportForDNR.rdlc");

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_AGING_REPORT_DNR", result));

                    }


                    string period = reportModel.period;
                    string bank = "";
                    string area = "";
                    string district = "";
                    string site = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    if (reportModel.area == null)
                    {
                        area = "All";
                    }
                    else
                    {
                        area = reportLogic.GetAreaById(reportModel.area);
                    }
                    if (reportModel.district == null)
                    {
                        district = "All";
                    }
                    else
                    {
                        district = reportLogic.GetDistrictById(reportModel.district);
                    }
                    if (reportModel.site == null)
                    {
                        site = "All";
                    }
                    else
                    {
                        site = reportLogic.GetSiteById(reportModel.site);
                    }


                    ReportParameter[] param = new ReportParameter[7];
                    param[0] = new ReportParameter("period", period.Substring(period.LastIndexOf(":") + 1), false);
                    param[1] = new ReportParameter("type", type, false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);
                    param[4] = new ReportParameter("area", area, false);
                    param[5] = new ReportParameter("district", district, false);
                    param[6] = new ReportParameter("site", site, false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetFilterTimePeriod(null, null, null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/AgingReportForDNR.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_AGING_REPORT_DNR", result));

                    reportViewer.Visible = true;


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "AgingReport");
                return View(reportModel);
            }
        }


        [AuthorizeUser(AccessLevel = "BankRecSummary")]
        public ActionResult BankRecSummary(BankRecDetailed reportModel)
        {
            try
            {
                if (reportModel.Year != 0 && reportModel.Month != 0)
                {
                    var lastDayOfMonth = DateTime.DaysInMonth(reportModel.Year, reportModel.Month);
                    reportModel.toDate = new DateTime(reportModel.Year, reportModel.Month, lastDayOfMonth);

                }

                var reportLogic = new ReportLogic();

                if (Request.Form["Search"] != null && reportModel.toDate != null && reportModel.bank != null)
                {

                    var result = reportLogic.GetRecSummary(reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/BankRecStatementRDLC.rdlc");


                    string bank = reportLogic.GetBankById(reportModel.bank);

                    ReportParameter[] param = new ReportParameter[3];
                    param[0] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[1] = new ReportParameter("bank", bank, false);
                    param[2] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_RECONCILESTATEMENT", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetRecSummary(null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;

                }
                reportModel.Submitted = false;
                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "BankRecSummary");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "TransWithoutProfImages")]
        public ActionResult TransWithoutProfImages(TransWithoutProofImages reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();

                if (Request.Form["Search"] != null && reportModel.toDate != null && reportModel.fromDate != null)
                {


                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/TransactionsWithoutProof.rdlc");


                    string period = (reportModel.fromDate.HasValue ? reportModel.fromDate.Value.ToString("yyyy-MM-dd") : "") + "-" + (reportModel.toDate.HasValue ? reportModel.toDate.Value.ToString("yyyy-MM-dd") : "");

                    string site = "";
                    string payment = "";


                    if (reportModel.site == null)
                    {
                        site = "All";
                    }
                    else
                    {
                        site = reportLogic.GetSiteById(reportModel.site);
                    }
                    if (reportModel.mode == null)
                    {
                        payment = "All";
                    }
                    else
                    {
                        payment = reportLogic.GetPaymentModeById(reportModel.mode);
                    }

                    var result = reportLogic.GetTransactionsWithoutProof(reportModel.fromDate, reportModel.toDate, reportModel.site, reportModel.mode);

                    if (result.Count() > 0)
                    {

                        var result2 = GetTransNoProof(result).ConfigureAwait(false).GetAwaiter().GetResult();
                        var rptResut = reportlogic.GetTranRptWithoutProof(result2);


                        ReportParameter[] param = new ReportParameter[4];
                        param[0] = new ReportParameter("period", period, false);
                        param[1] = new ReportParameter("type", payment, false);
                        param[2] = new ReportParameter("user", User.FirstName(), false);
                        param[3] = new ReportParameter("site", site, false);

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_Trans_withoutproof", rptResut));
                        reportViewer.LocalReport.SetParameters(param);

                        ViewBag.ReportViewer = reportViewer;
                    }
                    else
                    {
                        List<int> list = new List<int> { 0 };

                        var rptResut = reportlogic.GetTranRptWithoutProof(list);
                        ReportParameter[] param = new ReportParameter[4];
                        param[0] = new ReportParameter("period", period, false);
                        param[1] = new ReportParameter("type", payment, false);
                        param[2] = new ReportParameter("user", User.FirstName(), false);
                        param[3] = new ReportParameter("site", site, false);

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_Trans_withoutproof", rptResut));
                        reportViewer.LocalReport.SetParameters(param);

                        ViewBag.ReportViewer = reportViewer;
                    }

                }
                else
                {
                    var result = reportLogic.GetRecSummary(null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.LocalReport.ReportPath =
                         Server.MapPath("~/Reports/RDLC/TransactionsWithoutProof.rdlc");

                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;

                }
                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "BankRecSummary");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "GetTransNoProof")]
        public async Task<List<int>> GetTransNoProof(List<CashBookProof> result2)
        {

            List<int> docIdList = new List<int>();
            try
            {



                var apiUrl = ConfigurationManager.AppSettings["DocProofUrl"];


                // ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // or add others if needed
                ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                using (var httpClient = new HttpClient())

                {
                    var requestBody = new CashBookProofRequest
                    {
                        docs = result2
                    };


                    // var json1 = JsonConvert.SerializeObject(result2, Formatting.Indented);
                    var json = JsonConvert.SerializeObject(requestBody);
                    var data1 = new StringContent(json, Encoding.UTF8, "application/json");

                    using (var response2 = await httpClient.PostAsync(apiUrl, data1).ConfigureAwait(false))

                    {
                        string errorDetails = await response2.Content.ReadAsStringAsync();

                        if (response2.StatusCode == HttpStatusCode.OK)
                        {

                            string apiResponse1 = await response2.Content.ReadAsStringAsync();

                            docIdList = JsonConvert.DeserializeObject<List<int>>(apiResponse1);


                        }



                    }
                }

                return docIdList;
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return docIdList;
            }
        }

        [AuthorizeUser(AccessLevel = "TransactionMovement")]
        public ActionResult TransactionMovement(TransactionMovement reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.document != null)
                {

                    var result = reportLogic.GetTransMovement(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.document);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                  

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/TransactionMovement.rdlc");

                    string document = reportLogic.GetPaymentModeById(reportModel.document);
                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("document", document, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);


                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_TRANSACTIONMOVEMENT", result));
                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    reportModel.fromDate = null;
                    reportModel.toDate = null;
                    var result = reportLogic.GetTransMovement(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/TransactionMovement.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_TRANSACTIONMOVEMENT", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "TransactionMovement");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "StatementTrans")]
        public ActionResult StatementTrans(StatementTrans reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.statement != null)
                {

                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    string statement = "";
                    if (reportModel.statement == 1 || reportModel.statement == 3)
                    {
                        var result = reportLogic.GetStatementTrans(reportModel.fromDate, reportModel.toDate, reportModel.statement, reportModel.bank);
                        ReportViewer reportViewer = new ReportViewer();
                        reportViewer.ProcessingMode = ProcessingMode.Local;
                        reportViewer.SizeToReportContent = true;


                        reportViewer.LocalReport.ReportPath =
                            Server.MapPath("~/Reports/RDLC/StatementTrans.rdlc");
                        if (reportModel.statement == 1)
                        {
                            statement = "Bank Statement";
                        }
                        else if (reportModel.statement == 3)
                        {
                            statement = "Merchant Statement";
                        }

                        ReportParameter[] param = new ReportParameter[5];
                        param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                        param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                        param[2] = new ReportParameter("bank", bank, false);
                        param[3] = new ReportParameter("statement", statement, false);
                        param[4] = new ReportParameter("user", User.FirstName(), false);


                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_STATEMENTTRANS", result));
                        reportViewer.LocalReport.SetParameters(param);


                        ViewBag.ReportViewer = reportViewer;

                    }
                    else if (reportModel.statement == 2)
                    {
                        statement = "CC Statement";
                        var result = reportLogic.GetCCStatementTrans(reportModel.fromDate, reportModel.toDate, reportModel.statement, reportModel.bank);
                        ReportViewer reportViewer = new ReportViewer();
                        reportViewer.ProcessingMode = ProcessingMode.Local;
                        reportViewer.SizeToReportContent = true;


                        reportViewer.LocalReport.ReportPath =
                            Server.MapPath("~/Reports/RDLC/CCStatement.rdlc");



                        ReportParameter[] param = new ReportParameter[5];
                        param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                        param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                        param[2] = new ReportParameter("bank", bank, false);
                        param[3] = new ReportParameter("statement", statement, false);
                        param[4] = new ReportParameter("user", User.FirstName(), false);


                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CCStatement", result));
                        reportViewer.LocalReport.SetParameters(param);
                        ViewBag.ReportViewer = reportViewer;
                    }


                }
                else
                {
                    reportModel.fromDate = null;
                    reportModel.toDate = null;
                    var result = reportLogic.GetStatementTrans(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/StatementTrans.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_STATEMENTTRANS", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "StatementTrans");
                return View(reportModel);
            }
        }

        public ActionResult UserMatchedTrans(UserMatchTrans reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    var result = reportLogic.GetUserMatchTrans(reportModel.fromDate, reportModel.toDate, reportModel.document, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;


                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UserWiseTrans.rdlc");

                    string statement = "";
                    if (reportModel.document == null)
                    {
                        statement = "All";


                    }
                    else if (reportModel.document == 1)
                    {
                        statement = "Credit Card";


                    }
                    else if (reportModel.document == 2)
                    {
                        statement = "Cheque";
                    }

                    else if (reportModel.document == 3)
                    {
                        statement = "Bank Slip";
                    }
                    else if (reportModel.document == 4)
                    {
                        statement = "Western Union";
                    }

                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("statement", statement, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);


                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_USERMTRANS", result));
                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    reportModel.fromDate = null;
                    reportModel.toDate = null;
                    var result = reportLogic.GetStatementTrans(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UserWiseTrans.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_USERMTRANS", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "UserMatchedTrans");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "InterBankAdj")]
        public ActionResult InterBankAdj(InterBankAdj reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.bank != null && reportModel.document != null)
                {

                    var result = reportLogic.GetInterBankAdjSummary(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.document);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/InterbankAdjustment.rdlc");

                    string bank = reportLogic.GetBankById(reportModel.bank);
                    string document = null;

                    if (reportModel.document == 0)
                    {
                        document = "All";
                    }
                    else if (reportModel.document == 1)
                    {
                        document = "Credit Card";

                    }
                    else if (reportModel.document == 2)
                    {
                        document = "Cheque";

                    }
                    else if (reportModel.document == 3)
                    {
                        document = "Bank Slip";

                    }
                    else if (reportModel.document == 4)
                    {
                        document = "Western Union";

                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("document", document, false);
                    param[3] = new ReportParameter("bank", bank, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_INTERBANKADJ", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetInterBankAdjSummary(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/InterbankAdjustment.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_INTERBANKADJ", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "InterBankAdj");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "InterBankAdjDetailed")]
        public ActionResult InterBankAdjDetailed(InterBankAdj reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.document != null)
                {

                    var result = reportLogic.GetInterBankAdjDetailed(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.document);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/InterbankAdjustmentDetailed.rdlc");

                    string document = reportlogic.GetPaymentModeById(reportModel.document);

                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("document", document, false);
                    param[3] = new ReportParameter("bank", bank, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_INTER_BANK_ADJ_DETAILED", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    var result = reportLogic.GetInterBankAdjDetailed(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/InterbankAdjustmentDetailed.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_INTER_BANK_ADJ_DETAILED", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "InterBankAdjDetailed");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "OverSixMonthCheTrasReport")]
        public ActionResult OverSixMonthCheTrasReport(OverSixCheTrans reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.bank != null)
                {

                    var result = reportLogic.GetOverSixMnthCheckTransfers(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/OverSixMonthCheckTransfer.rdlc");

                    string bank = reportLogic.GetBankById(reportModel.bank);

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_OVERSIXMONTHCHECKTRANSFER", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetOverSixMnthCheckTransfers(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/OverSixMonthCheckTransfer.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_OVERSIXMONTHCHECKTRANSFER", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "OverSixMonthCheTrasReport");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "CreditCardCommission")]
        public ActionResult CreditCardCommission(OverSixCheTrans reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.bank != null)
                {

                    var result = reportLogic.GetCreditCardCommission(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CreditCardCommission.rdlc");

                    string bank = reportLogic.GetBankById(reportModel.bank);

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CREDITCARDCOMMISSION", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetCreditCardCommission(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CreditCardCommission.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CREDITCARDCOMMISSION", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CreditCardCommission");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "CreditCardCommissionDiff")]
        public ActionResult CreditCardCommissionDiff(OverSixCheTrans reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.bank != null)
                {

                    var result = reportLogic.GetCreditCardCommissionDiff(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Width = Unit.Percentage(100);
                    reportViewer.Height = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CreditCardCommissionDifference.rdlc");

                    string bank = reportLogic.GetBankById(reportModel.bank);

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CREDITCARDCOMMISSIONDIFFERENCE", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetCreditCardCommissionDiff(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CreditCardCommissionDifference.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CREDITCARDCOMMISSIONDIFFERENCE", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CreditCardCommissionDiff");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "MatchedTransactions")]
        public ActionResult MatchedTransactions(MatchedTranModel reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.document != null)
                {

                    var result = reportLogic.GetMatchedTransactions(reportModel.fromDate, reportModel.toDate, reportModel.document, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/MatchedTranReportNew.rdlc");

                    string document = reportlogic.GetPaymentModeById(reportModel.document);
                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("document", document, false);
                    param[3] = new ReportParameter("bank", bank, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_MATCHED_TRAN_REPORT_NEW", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    var result = reportLogic.GetMatchedTransactions(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);


                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/MatchedTranReportNew.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_MATCHED_TRAN_REPORT_NEW", result));
                    reportViewer.LocalReport.Refresh();

                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);

            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "MatchedTransactions");
                return View(reportModel);
            }
        }
        public ActionResult UnsettledSentToBank(OverSixCheTrans reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.bank != null)
                {

                    var result = reportLogic.GetUnsettledSentToBank(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnsettledSentToBank.rdlc");

                    string bank = reportLogic.GetBankById(reportModel.bank);

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNSETTLESENTTOBANK", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetUnsettledSentToBank(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnsettledSentToBank.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNSETTLESENTTOBANK", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "UnsettledSentToBank");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "TransactionDateDiff")]
        public ActionResult TransactionDateDiff(TransactionDateDiff reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.type != null)
                {
                    //Credit Card
                    if (reportModel.type == 1)
                    {

                        var result = reportLogic.GetTransactionDiff(reportModel.fromDate, reportModel.toDate, reportModel.type, reportModel.bank, reportModel.area, reportModel.district, reportModel.site);
                        ReportViewer reportViewer = new ReportViewer();
                        reportViewer.ProcessingMode = ProcessingMode.Local;
                        reportViewer.SizeToReportContent = true;
                        reportViewer.Height = Unit.Percentage(100);
                        reportViewer.Width = Unit.Percentage(100);

                        reportViewer.LocalReport.ReportPath =
                            Server.MapPath("~/Reports/RDLC/TransactionDateDiff.rdlc");

                        string bank = "";
                        string area = "";
                        string district = "";
                        string site = "";

                        if (reportModel.bank == null)
                        {
                            bank = "All";
                        }
                        else
                        {
                            bank = reportLogic.GetBankById(reportModel.bank);
                        }
                        if (reportModel.area == null)
                        {
                            area = "All";
                        }
                        else
                        {
                            area = reportLogic.GetAreaById(reportModel.area);
                        }
                        if (reportModel.district == null)
                        {
                            district = "All";
                        }
                        else
                        {
                            district = reportLogic.GetDistrictById(reportModel.district);
                        }
                        if (reportModel.site == null)
                        {
                            site = "All";
                        }
                        else
                        {
                            site = reportLogic.GetSiteById(reportModel.site);
                        }

                        string type = "Credit Card";
                        ReportParameter[] param = new ReportParameter[8];
                        param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                        param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                        param[2] = new ReportParameter("type", type, false);
                        param[3] = new ReportParameter("bank", bank, false);
                        param[4] = new ReportParameter("user", User.FirstName(), false);
                        param[5] = new ReportParameter("area", area, false);
                        param[6] = new ReportParameter("district", district, false);
                        param[7] = new ReportParameter("site", site, false);


                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_TRANSACTIONDATEDIFF", result));

                        reportViewer.LocalReport.SetParameters(param);

                        ViewBag.ReportViewer = reportViewer;
                    }
                    //Cheques = 2, Bank Slips = 3
                    else if (reportModel.type == 2 || reportModel.type == 3 || reportModel.type == 4)
                    {
                        var result = reportLogic.GetTransactionDiff2(reportModel.fromDate, reportModel.toDate, reportModel.type, reportModel.bank, reportModel.area, reportModel.district, reportModel.site);
                        ReportViewer reportViewer = new ReportViewer();
                        reportViewer.ProcessingMode = ProcessingMode.Local;
                        reportViewer.SizeToReportContent = true;
                        reportViewer.Height = Unit.Percentage(100);
                        reportViewer.Width = Unit.Percentage(100);

                        reportViewer.LocalReport.ReportPath =
                            Server.MapPath("~/Reports/RDLC/TransactionDateDiff2.rdlc");

                        string type = reportLogic.GetPaymentModeById(reportModel.type);
                        string bank = "";
                        string area = "";
                        string district = "";
                        string site = "";


                        if (reportModel.bank == null)
                        {
                            bank = "All";
                        }
                        else
                        {
                            bank = reportLogic.GetBankById(reportModel.bank);
                        }

                        if (reportModel.area == null)
                        {
                            area = "All";
                        }
                        else
                        {
                            area = reportLogic.GetAreaById(reportModel.area);
                        }
                        if (reportModel.district == null)
                        {
                            district = "All";
                        }
                        else
                        {
                            district = reportLogic.GetDistrictById(reportModel.district);
                        }
                        if (reportModel.site == null)
                        {
                            site = "All";
                        }
                        else
                        {
                            site = reportLogic.GetSiteById(reportModel.site);
                        }

                        ReportParameter[] param = new ReportParameter[8];
                        param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                        param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                        param[2] = new ReportParameter("type", type, false);
                        param[3] = new ReportParameter("bank", bank, false);
                        param[4] = new ReportParameter("user", User.FirstName(), false);
                        param[5] = new ReportParameter("area", area, false);
                        param[6] = new ReportParameter("district", district, false);
                        param[7] = new ReportParameter("site", site, false);

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_TRANSACTIONDATEDIFF", result));

                        reportViewer.LocalReport.SetParameters(param);

                        ViewBag.ReportViewer = reportViewer;

                    }
                }
                else
                {
                    var result = reportLogic.GetTransactionDiff(null, null, null, null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/TransactionDateDiff.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_TRANSACTIONDATEDIFF", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "TransactionDateDiff");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "CreditCardZeroInterestTran")]
        public ActionResult CreditCardZeroInterestTran(InterBankAdj reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    var result = reportLogic.GetCreditCardZeroInterest(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CreditCardZeroInterest.rdlc");

                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CREDITCARDZEROINTEREST", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetCreditCardZeroInterest(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CreditCardZeroInterest.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CREDITCARDZEROINTEREST", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CreditCardZeroInterestTran");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "UnsettledCreditCardMachines")]
        public ActionResult UnsettledCreditCardMachines(InterBankAdj reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.bank != null)
                {

                    var result = reportLogic.GetUnsettledCreditCardMachines(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Width = Unit.Percentage(100);
                    reportViewer.Height = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnsettledCreditCardMachines.rdlc");

                    var bank = reportLogic.GetBankById(reportModel.bank);

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNSETTLECREDITCARDMATCHINES", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetUnsettledCreditCardMachines(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnsettledCreditCardMachines.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNSETTLECREDITCARDMATCHINES", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "UnsettledCreditCardMachines");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "DataDuplicateReport")]
        public ActionResult DataDuplicateReport(FromToModel reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    var result = reportLogic.GetDataDuplicates(reportModel.fromDate, reportModel.toDate, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/DataDuplicateReport.rdlc");

                    string bank = "";
                    string area = "";
                    string district = "";
                    string site = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }
                    if (reportModel.area == null)
                    {
                        area = "All";
                    }
                    else
                    {
                        area = reportLogic.GetAreaById(reportModel.area);
                    }
                    if (reportModel.district == null)
                    {
                        district = "All";
                    }
                    else
                    {
                        district = reportLogic.GetDistrictById(reportModel.district);
                    }
                    if (reportModel.site == null)
                    {
                        site = "All";
                    }
                    else
                    {
                        site = reportLogic.GetSiteById(reportModel.site);
                    }

                    ReportParameter[] param = new ReportParameter[7];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);
                    param[4] = new ReportParameter("area", area, false);
                    param[5] = new ReportParameter("district", district, false);
                    param[6] = new ReportParameter("site", site, false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_DATADUPLICATE", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetDataDuplicates(null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/DataDuplicateReport.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_DATADUPLICATE", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "DataDuplicateReport");
                return View(reportModel);
            }
        }


        [AuthorizeUser(AccessLevel = "UnderRemitanceTran")]
        public ActionResult UnderRemitanceTran(UnderReemitanceTranModel reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.paymentmode != null)
                {

                    var result = reportLogic.GetUnderRemitance(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.paymentmode, reportModel.area, reportModel.district, reportModel.site, reportModel.type);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.Width = Unit.Percentage(100);
                    reportViewer.Height = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnderRemitanceTransaction.rdlc");

                    string mode = reportLogic.GetPaymentModeById(reportModel.paymentmode);

                    string bank = "";
                    string area = "";
                    string district = "";
                    string site = "";
                    string type = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }
                    if (reportModel.area == null)
                    {
                        area = "All";
                    }
                    else
                    {
                        area = reportLogic.GetAreaById(reportModel.area);
                    }
                    if (reportModel.district == null)
                    {
                        district = "All";
                    }
                    else
                    {
                        district = reportLogic.GetDistrictById(reportModel.district);
                    }
                    if (reportModel.site == null)
                    {
                        site = "All";
                    }
                    else
                    {
                        site = reportLogic.GetSiteById(reportModel.site);
                    }

                    if (reportModel.type == 1)
                    {
                        type = "All";
                    }
                    else
                    {
                        type = "Outstanding UR";
                    }

                    ReportParameter[] param = new ReportParameter[9];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);
                    param[4] = new ReportParameter("mode", mode, false);
                    param[5] = new ReportParameter("area", area, false);
                    param[6] = new ReportParameter("district", district, false);
                    param[7] = new ReportParameter("site", site, false);
                    param[8] = new ReportParameter("type", type, false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNDERREMITANCETRANSACTION", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetUnderRemitance(null, null, null, null, null, null, null,null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnderRemitanceTransaction.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNDERREMITANCETRANSACTION", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "UnderRemitanceTran");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "DebitCreditAutoSetOffTran")]
        public ActionResult DebitCreditAutoSetOffTran(DbCRSetOffModel reportModel)
        {
            try
            {

                var selectBank = 0;
                var selectSource = 0;
                var selectMethod = 0;
                var source = "";
                var bank = "";
                var method = "";
                var reportLogic = new ReportLogic();

                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    if (reportModel.bank == null)
                    {
                        selectBank = 0;
                        bank = "ALL";
                    }

                    else
                    {
                        selectBank = Convert.ToInt32(reportModel.bank);
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    if (reportModel.source == 1)
                    {
                        selectSource = 1;
                        source = "Cash Book";
                    }
                    else if (reportModel.source == 2)
                    {
                        selectSource = 2;
                        source = "Bank Statement";
                    }
                    else if (reportModel.source == 3)
                    {
                        selectSource = 3;
                        source = "CC Statement";
                    }
                    else if (reportModel.source == 4)
                    {
                        selectSource = 4;
                        source = "Merchant Statement";
                    }

                    if (reportModel.method == null)
                    {
                        selectMethod = 0;
                        method = "All";
                    }
                    else if (reportModel.method == 1)
                    {
                        selectMethod = 1;
                        method = "Auto Setoff";
                    }
                    else if (reportModel.method == 2)
                    {
                        selectMethod = 2;
                        method = "Manual Setoff";
                    }
                    else if (reportModel.method == 3)
                    {
                        selectMethod = 3;
                        method = "UR Setoff";
                    }
                    var result = reportLogic.GetDebitCreditSetOffs(reportModel.fromDate, reportModel.toDate, selectBank, selectSource, selectMethod);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.Width = Unit.Percentage(100);
                    reportViewer.Height = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/DebitCreditAutoSetOff.rdlc");



                    ReportParameter[] param = new ReportParameter[6];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);
                    param[4] = new ReportParameter("source", source, false);
                    param[5] = new ReportParameter("method", method, false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_DEBIT_CREDIT_AUTO_SETOFF", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetDebitCreditSetOffs(null, null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/DebitCreditAutoSetOff.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_DEBIT_CREDIT_AUTO_SETOFF", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "DebitCreditAutoSetOffTran");
                return View(reportModel);
            }
        }
        public ActionResult BankMaster()
        {
            var reportLogic = new ReportLogic();
            if (Request.Form["Search"] != null)
            {

                var result = reportLogic.GetBankMaster();
                ReportViewer reportViewer = new ReportViewer();
                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.SizeToReportContent = true;

                reportViewer.LocalReport.ReportPath =
                    Server.MapPath("~/Reports/RDLC/BankMaster.rdlc");

                reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_BANKMASTER", result));

                ViewBag.ReportViewer = reportViewer;
            }
            else
            {

                var result = reportLogic.GetBankMaster();
                ReportViewer reportViewer = new ReportViewer();
                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.SizeToReportContent = true;

                reportViewer.LocalReport.ReportPath =
                    Server.MapPath("~/Reports/RDLC/BankMaster.rdlc");
                reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_BANKMASTER", result));


                ViewBag.ReportViewer = reportViewer;
            }

            return View();
        }

        [AuthorizeUser(AccessLevel = "UnMatchedTransactions")]
        public ActionResult UnMatchedTransactions(MatchedTranModel reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.document != null)
                {

                    var result = reportLogic.GetUnMatchedTransactions(reportModel.fromDate, reportModel.toDate, reportModel.document, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnmatchedTransactions.rdlc");

                    string document = reportlogic.GetPaymentModeById(reportModel.document);
                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("mode", document, false);
                    param[3] = new ReportParameter("bank", bank, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNMATCHED_TRANSACTIONS", result));

                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    var result = reportLogic.GetUnMatchedTransactions(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/UnmatchedTransactions.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_UNMATCHED_TRANSACTIONS", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);

            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "MatchedTransactions");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "ValueChangeReport")]
        public ActionResult ValueChangeReport(ValueChange reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.mode != null)
                {

                    var result = reportLogic.GetRecDetailValueChange(reportModel.fromDate, reportModel.toDate, reportModel.mode, reportModel.bank);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/ValueCorrection.rdlc");

                    string mode = reportlogic.GetPaymentModeById(reportModel.mode);

                    string bank = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("mode", mode, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_VALUE_CORRECTION", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetRecDetailValueChange(null, null, null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/ValueCorrection.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_VALUE_CORRECTION", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "ValueChangeReport");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "CashBookTransactionReport")]
        public ActionResult CashBookTransactionReport(MatchedTranModel reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null && reportModel.document != null)
                {
                    string mode = "";

                    if (reportModel.document == 0)
                    {
                        mode = "All";
                    }
                    else if (reportModel.document == 1)
                    {
                        mode = "CREDIT CARD";
                    }
                    else if (reportModel.document == 2)
                    {
                        mode = "CHECK";
                    }
                    else if (reportModel.document == 3)
                    {
                        mode = "BS";
                    }
                    else if (reportModel.document == 4)
                    {
                        mode = "WU";
                    }

                    var result = reportLogic.GetCashBookTransactions(reportModel.fromDate, reportModel.toDate, reportModel.bank, mode, reportModel.type);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CashBookTransactions.rdlc");


                    string bank = "";
                    string type = "";

                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    if (reportModel.type == 1)
                    {
                        type = "All";
                    }
                    else
                    {
                        type = "Not Reconciled";
                    }

                    ReportParameter[] param = new ReportParameter[6];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("mode", mode, false);
                    param[4] = new ReportParameter("user", User.FirstName(), false);
                    param[5] = new ReportParameter("type", type, false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CASHBOOK_TRANSACTIONS", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    var result = reportLogic.GetCashBookTransactions(null, null, null, null,null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/CashBookTransactions.rdlc");
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_CASHBOOK_TRANSACTIONS", result));


                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "TresuryDocumentCheckedRpt")]
        public ActionResult TresuryDocumentCheckedRpt(TresuryDocCModel reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.rslPeriod != null)
                {
                    string Pmode = "";
                    string mode = "";
                    string rsl = "";
                    string site = "";
                    string user = "";

                    if (reportModel.mode == null)
                    {
                        Pmode = "All";
                        mode = "All";
                    }
                    else if (reportModel.mode == 1)
                    {
                        Pmode = "CREDIT CARD";
                        mode = "CREDIT CARD";
                    }
                    else if (reportModel.mode == 2)
                    {
                        Pmode = "CHECK";
                        Pmode = "CHEQUE";
                    }
                    else if (reportModel.mode == 3)
                    {
                        Pmode = "BS";
                        mode = "BS";
                    }
                    else if (reportModel.mode == 4)
                    {
                        Pmode = "WU";
                        mode = "WU";
                    }
                    var tresuryUsers = GetTresuryUsersP();
                    var result = reportLogic.GetTresuryChecked(reportModel.rslPeriod, reportModel.site, Pmode, reportModel.tUser, tresuryUsers);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/TresuryCheckedStatus.rdlc");

                    if (reportModel.rslPeriod != null)
                    {
                        rsl = reportlogic.GetRslById(reportModel.rslPeriod);
                    }
                    else
                    {
                        rsl = "All";
                    }

                    if (reportModel.site != null)
                    {
                        site = reportlogic.GetSiteById(reportModel.site);
                    }
                    else
                    {
                        site = "All";
                    }

                    if (reportModel.tUser != null)
                    {
                        user = reportModel.tUser;
                    }
                    else
                    {
                        user = "All";
                    }

                   

                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("rsl", rsl, false);
                    param[1] = new ReportParameter("site", site, false);
                    param[2] = new ReportParameter("mode", mode, false);
                    param[3] = new ReportParameter("user", user, false);
                    param[4] = new ReportParameter("createdBy", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_TRESURYCHECKED", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = true;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return View(reportModel);
            }
        }

       
        public ActionResult SiteDocUploadDetail(SiteDocModel reportModel)
        {
            try
            {


                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.rslPeriod != null)
                {
                    string Pmode = "";
                    string mode = "";
                    string rsl = "";
                    string site = "";
                    string user = "";


                    var tresuryUsers = GetTresuryUsersP();
                    var result = GetSiteDocUpload(reportModel).ConfigureAwait(false).GetAwaiter().GetResult();
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = true;

                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/SiteDocUpload.rdlc");




                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("rsl", rsl, false);
                    param[1] = new ReportParameter("site", site, false);
                    param[2] = new ReportParameter("mode", mode, false);
                    param[3] = new ReportParameter("createdBy", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_SITEDOCCOUNT", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = true;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return View(reportModel);
            }
        }

        public  async  Task<List<SiteDocCount>> GetSiteDocUpload(SiteDocModel reportModel)
        {
            List<SiteDocCount> DocCountResModelList = new List<SiteDocCount>();
            try
            {


                var reportLogic = new ReportLogic();

                string Pmode = "";
                string mode = "";
                string rsl = "";
                string site = "";
                string user = "";

                if (reportModel.mode == null)
                {

                    mode = "";
                }
                else
                {
                    mode = reportModel.mode;
                }

                if (reportModel.site == null)
                {
                    site = "";
                }
                else
                {
                    site = reportModel.site;
                }

                if (reportModel.rslPeriod != null)
                {
                    rsl = reportlogic.GetRslById(reportModel.rslPeriod);
                }
                else
                {
                    rsl = "All";
                }


                List<DocumentModel> Documents = new List<DocumentModel>();

                var SiteMasterList = reportLogic.GetActiveSiteList();

                var apiUrl = ConfigurationManager.AppSettings["DocCountUrl"];
                var authUrl = ConfigurationManager.AppSettings["DocAuthUrl"];
                var jwt = "";
                var userName = ConfigurationManager.AppSettings["AuthUserName"];
                var Password = ConfigurationManager.AppSettings["AuthPassword"];
                var AuthType = ConfigurationManager.AppSettings["AuthType"];


                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;



                using (var httpClient = new HttpClient())

                {
                    AuthModel userAuth = new AuthModel { authType = AuthType, password = Password, userName = userName };

                    var json = JsonConvert.SerializeObject(userAuth, Formatting.Indented);

                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    var rslPId = "";
                    var rslPeriod = "";
                    var FromDate = "";
                    var Todate = "";
                    var docAmount = "";

                    DocumentModel documentModel = new DocumentModel { documentType = mode, RSLPeriod = "", rslPeriodId = reportModel.rslPeriod.ToString(), branchCode = site };
                    var docmod2 = new DocumentModel2();
                    var json1 = JsonConvert.SerializeObject(documentModel, Formatting.Indented);

                    var data1 = new StringContent(json1, Encoding.UTF8, "application/json");

                    using (var response = await httpClient.PostAsync(authUrl, data).ConfigureAwait(false))

                    {

                        if (response.StatusCode == HttpStatusCode.OK)

                        {

                            string apiResponse = await response.Content.ReadAsStringAsync();

                            var repositories = JsonConvert.DeserializeObject<AuthDetailVm>(apiResponse);

                            jwt = repositories.JwtToken;
                            httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", jwt);
                            using (var response2 = await httpClient.PostAsync(apiUrl, data1).ConfigureAwait(false))

                            {

                                if (response2.StatusCode == HttpStatusCode.OK)

                                {

                                    string apiResponse1 = await response2.Content.ReadAsStringAsync();

                                    DocCountResModelList = JsonConvert.DeserializeObject<List<SiteDocCount>>(apiResponse1);


                                }

                            }
                        }

                    }

                }

                return  DocCountResModelList;
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return DocCountResModelList;
            }
        }



        //public async System.Threading.Tasks.Task<ActionResult> SiteDocUploadDetail(SiteDocModel reportModel)
        //{
        //    try
        //    {


        //        var reportLogic = new ReportLogic();
        //        if (Request.Form["Search"] != null && reportModel.rslPeriod != null)
        //        {
        //            string Pmode = "";
        //            string mode = "";
        //            string rsl = "";
        //            string site = "";
        //            string user = "";

        //            if (reportModel.mode == null)
        //            {

        //                mode = "";
        //            }
        //            else
        //            {
        //                mode = reportModel.mode;
        //            }

        //            if (reportModel.site == null)
        //            {
        //                site = "";
        //            }
        //            else
        //            {
        //                site = reportModel.site;
        //            }

        //            if (reportModel.rslPeriod != null)
        //            {
        //                rsl = reportlogic.GetRslById(reportModel.rslPeriod);
        //            }
        //            else
        //            {
        //                rsl = "All";
        //            }


        //            List<DocumentModel> Documents = new List<DocumentModel>();
        //            List<DocCountResModel> DocCountResModelList = new List<DocCountResModel>();
        //            var SiteMasterList = reportLogic.GetActiveSiteList();

        //            var apiUrl = ConfigurationManager.AppSettings["DocCountUrl"];
        //            var authUrl = ConfigurationManager.AppSettings["DocAuthUrl"];
        //            var jwt = "";
        //            var userName = ConfigurationManager.AppSettings["AuthUserName"];
        //            var Password = ConfigurationManager.AppSettings["AuthPassword"];
        //            var AuthType = ConfigurationManager.AppSettings["AuthType"];


        //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;



        //            using (var httpClient = new HttpClient())

        //            {
        //                AuthModel userAuth = new AuthModel { authType = AuthType, password = Password, userName = userName };

        //                var json = JsonConvert.SerializeObject(userAuth, Formatting.Indented);

        //                var data = new StringContent(json, Encoding.UTF8, "application/json");
        //                var rslPId = "";
        //                var rslPeriod = "";
        //                var FromDate = "";
        //                var Todate = "";
        //                var docAmount = "";

        //                DocumentModel documentModel = new DocumentModel { documentType = null, RSLPeriod = "", rslPeriodId = reportModel.rslPeriod.ToString(), branchCode = null };
        //                var docmod2 = new DocumentModel2();
        //                var json1 = JsonConvert.SerializeObject(documentModel, Formatting.Indented);

        //                var data1 = new StringContent(json1, Encoding.UTF8, "application/json");

        //                using (var response = await httpClient.PostAsync(authUrl, data))

        //                {

        //                    if (response.StatusCode == HttpStatusCode.OK)

        //                    {

        //                        string apiResponse = await response.Content.ReadAsStringAsync();

        //                        var repositories = JsonConvert.DeserializeObject<AuthDetailVm>(apiResponse);

        //                        jwt = repositories.JwtToken;
        //                        httpClient.DefaultRequestHeaders.Authorization =
        //new AuthenticationHeaderValue("Bearer", jwt);
        //                        using (var response2 = await httpClient.PostAsync(apiUrl, data1))

        //                        {

        //                            if (response2.StatusCode == HttpStatusCode.OK)

        //                            {

        //                                string apiResponse1 = await response2.Content.ReadAsStringAsync();

        //                                DocCountResModelList = JsonConvert.DeserializeObject<List<DocCountResModel>>(apiResponse1);


        //                            }

        //                        }
        //                    }

        //                }

        //            }




        //            ReportViewer reportViewer = new ReportViewer();
        //            reportViewer.Visible = true;
        //            reportViewer.ProcessingMode = ProcessingMode.Local;
        //            reportViewer.SizeToReportContent = true;
        //            reportViewer.Height = Unit.Percentage(100);
        //            reportViewer.Width = Unit.Percentage(100);

        //            reportViewer.LocalReport.ReportPath =
        //                Server.MapPath("~/Reports/RDLC/SiteDocUpload.rdlc");


        //            ReportParameter[] param = new ReportParameter[4];
        //            param[0] = new ReportParameter("rsl", rsl, false);
        //            param[1] = new ReportParameter("site", site, false);
        //            param[2] = new ReportParameter("mode", mode, false);
        //            param[3] = new ReportParameter("createdBy", User.FirstName(), false);

        //            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_SITEDOCCOUNT", DocCountResModelList));
        //            reportViewer.LocalReport.SetParameters(param);

        //            ViewBag.ReportViewer = reportViewer;
        //        }
        //        else
        //        {
        //            ReportViewer reportViewer = new ReportViewer();
        //            reportViewer.Visible = true;
        //            ViewBag.ReportViewer = reportViewer;
        //        }

        //        return View(reportModel);
        //    }
        //    catch (Exception e)
        //    {
        //        Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
        //        return View(reportModel);
        //    }
        //}

        [AuthorizeUser(AccessLevel = "AttendedDetailReport")]
        public ActionResult AttendedDetailReport(AttendedDetailModel reportModel)
        {
            try
            {
                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    string mode = "";
                    string bank = "";
                    string site = "";
                    string user = "";

                    if (reportModel.type == null)
                    {
                        mode = "All";
                    }
                    else if (reportModel.type == 1)
                    {
                        mode = "Treasury Attended";
                    }
                    else if (reportModel.type == 2)
                    {
                        mode = "Finance Attended";
                    }
                    var result = reportLogic.GetAttendedDetail(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.site, reportModel.type);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/AttendedDetail.rdlc");

                    if (reportModel.bank != null)
                    {
                        bank = reportlogic.GetBankById(reportModel.bank);
                    }
                    else
                    {
                        bank = "All";
                    }

                    if (reportModel.site != null)
                    {
                        site = reportlogic.GetSiteById(reportModel.site);
                    }
                    else
                    {
                        site = "All";
                    }




                    ReportParameter[] param = new ReportParameter[6];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("site", site, false);
                    param[4] = new ReportParameter("type", mode, false);
                    param[5] = new ReportParameter("user", User.FirstName(), false);

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_ATTENDEDDETAIL", result));
                    reportViewer.LocalReport.SetParameters(param);

                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return View(reportModel);
            }
        }

        [AuthorizeUser(AccessLevel = "SiteWiseDocReport")]
        public ActionResult SiteWiseDocReport(SiteDocModel reportModel)
        {
            try
            {
                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null && reportModel.rslPeriod !=null)
                {

                    string mode = "";
                    string bank = "";
                    string site = "";
                    string user = "";

                    if (reportModel.mode == null)
                    {
                        mode = "All";
                    }
                    else
                    {
                        mode = reportModel.mode;
                    }

                    if (reportModel.site == null)
                    {
                        site = "All";
                    }
                    else
                    {
                        site = reportModel.site;
                    }
                    var siteList = reportlogic.GetActiveSiteList();
                    var result = GetSiteDocUpload(reportModel).ConfigureAwait(false).GetAwaiter().GetResult();
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.Height = Unit.Percentage(100);
                    reportViewer.Width = Unit.Percentage(100);

                    reportViewer.LocalReport.ReportPath =
                        Server.MapPath("~/Reports/RDLC/SiteDocCountRpt.rdlc");

                    var rsl = reportlogic.GetRslById(reportModel.rslPeriod);

                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("rsl", rsl, false);
                    param[1] = new ReportParameter("site", site, false);
                    param[2] = new ReportParameter("mode", mode, false);
                    param[3] = new ReportParameter("user", User.FirstName(), false);
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_SITEDOCCOUNT", result));
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_SITEMASTER", siteList));
                    reportViewer.LocalReport.SetParameters(param);
                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = true;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "CashBookTransactionReport");
                return View(reportModel);
            }
        }
        public JsonResult GetBankMasterList()
        {
            return Json(reportlogic.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveRslPeriodList()
        {

            return Json(reportlogic.GetActiveRslPeriodList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChannelList()
        {
            return Json(reportlogic.GetChannelList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveSiteList()
        {
            return Json(reportlogic.GetActiveSiteList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAreaList()
        {
            return Json(reportlogic.GetAreaList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDistByArea(int Id)
        {
            return Json(reportlogic.GetDistByArea(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAreaByChannel(int Id)
        {
            return Json(reportlogic.GetAreaByChannel(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSiteByDist(int Id)
        {
            return Json(reportlogic.GetSiteByDist(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMerchantList()
        {
           
            var MerchantsList = Json(reportlogic.GetMerchantList(""), JsonRequestBehavior.AllowGet);
            MerchantsList.MaxJsonLength = Int32.MaxValue;
            return MerchantsList;
        }
        public JsonResult GetMerchantListByBank(int bankID)
        {
            return Json(reportlogic.GetMerchantListByBank(bankID), JsonRequestBehavior.AllowGet);
        }
        public JsonResult BankById(int? Id)
        {
            return Json(reportlogic.GetBankByIdLogic(Id), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUserList()
        {//JANAKA - 25/01/2021
            return Json(GetAllUsers(), JsonRequestBehavior.AllowGet);

        }

        public List<LDAPUser> GetAllUsers()
        {//JANAKA - 25/01/2021
            List<LDAPUser> userList = new List<LDAPUser>();
            LDAPUser user = new LDAPUser();
            try
            {
                List<LdapEntry> nextEntry = runLdap.getAlluserlist("(objectClass=inetOrgPerson)");
                for (int x = 0; x < nextEntry.Count(); x++)
                {
                    user.UID = nextEntry[x].getAttribute("uid").StringValue;
                    user.FirstName = nextEntry[x].getAttribute("cn").StringValue;
                    user.LastName = nextEntry[x].getAttribute("sn").StringValue;
                    user.Group = nextEntry[x].getAttribute("employeeType").StringValue;
                    userList.Add(user);
                }

            }
            catch (Exception ex)
            {
            }
            return userList;
        }

        public List<LDAPUser> GetTresuryUsers()
        {
            List<LDAPUser> userList = new List<LDAPUser>();
            List<LDAPUser> userListFiltered = new List<LDAPUser>();
            LDAPUser user = new LDAPUser();
            try
            {
                List<LdapEntry> nextEntry = runLdap.getAlluserlist("(objectClass=inetOrgPerson)");
                for (int x = 0; x < nextEntry.Count(); x++)
                {
                    user.UID = nextEntry[x].getAttribute("uid").StringValue;
                    user.FirstName = nextEntry[x].getAttribute("cn").StringValue;
                    user.LastName = nextEntry[x].getAttribute("sn").StringValue;
                    user.Group = nextEntry[x].getAttribute("employeeType").StringValue;
                    userList.Add(user);
                }
                if (userList.Any())
                {
                    userListFiltered = userList.Where(y => y.Group == "Tresury").ToList(); ;
                }
            }
            catch (Exception ex)
            {
            }
            return userListFiltered;
        }

        public List<LDAPUser> GetTresuryUsersP()
        {
            List<LDAPUser> userList = new List<LDAPUser>();
            List<LDAPUser> userListFiltered = new List<LDAPUser>();
            LDAPUser user = new LDAPUser();
            try
            {
                List<LdapEntry> nextEntry = runLdap.getAlluserlist("(objectClass=inetOrgPerson)");
                for (int x = 0; x < nextEntry.Count(); x++)
                {
                    user.UID = nextEntry[x].getAttribute("uid").StringValue;
                    user.FirstName = nextEntry[x].getAttribute("cn").StringValue;
                    user.LastName = nextEntry[x].getAttribute("sn").StringValue;
                    user.Group = nextEntry[x].getAttribute("employeeType").StringValue;
                    userList.Add(user);
                }
                if (userList.Any())
                {
                    userListFiltered = userList.Where(y => y.Group == "Tresury").ToList(); ;
                }
            }
            catch (Exception ex)
            {
            }
            return userListFiltered;
        }

        public JsonResult GetPaymentMasterList()
        {
            return Json(reportlogic.GetPaymentMasterList(), JsonRequestBehavior.AllowGet);

        }
        public JsonResult PaymentModeById(int? Pid)
        {
            return Json(reportlogic.GetPaymentModeByIdLogic(Pid), JsonRequestBehavior.AllowGet);

        }

        [AuthorizeUser(AccessLevel = "NotMatchBookingTrans")]
        public ActionResult NotMatchBookingTrans(NotMatchedBookingTrans reportModel)
        {//JANAKA - 15/01/2021
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;

                if (reportModel.bank == null)
                    selectBank = 0;
                else
                    selectBank = Convert.ToInt32(reportModel.bank);

                string selectUser = "";

                if (reportModel.SelectedUser == null)
                    selectUser = "All";
                else
                    selectUser = reportModel.SelectedUser;

                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.BookedLocation != null && reportModel.toDate != null)
                {
                    string BookecLocation = "";
                    if (reportModel.BookedLocation == 2)
                    {
                        BookecLocation = "Admin";
                    }
                    else if (reportModel.BookedLocation == 3)
                    {
                        BookecLocation = "Treasury";
                    }
                    else if (reportModel.BookedLocation == 4)
                    {
                        BookecLocation = "Finance";
                    }
                    else//All
                    {
                        BookecLocation = "All";
                    }
                    string statementName = "";
                    if (reportModel.Statement == 1)
                        statementName = "CC Statement";
                    else
                        statementName = "Bank Statement";

                    var result = reportLogic.GetNotMatchingBookingTrans(reportModel.fromDate, reportModel.toDate, selectBank, BookecLocation, selectUser, reportModel.Statement);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    // var type = reportlogic.reportStatus(reportModel.type);

                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/NotMatchBookingTrans.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_NOT_MATCHING_BOOKING_TRANS", result));
                    string bank = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }


                    ReportParameter[] param = new ReportParameter[7];
                    param[0] = new ReportParameter("user", User.FirstName(), false);
                    param[1] = new ReportParameter("FromDate", reportModel.fromDate.ToString(), false);
                    param[2] = new ReportParameter("ToDate", reportModel.toDate.ToString(), false);
                    param[3] = new ReportParameter("BookecLocation", BookecLocation.ToString(), false);
                    param[4] = new ReportParameter("statementName", statementName.ToString(), false);
                    param[5] = new ReportParameter("bank", bank.ToString(), false);
                    param[6] = new ReportParameter("BookedUser", selectUser.ToString(), false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "NotMatchBookingReport");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "NotMatchMerchantTrans")]
        public ActionResult NotMatchMerchantTrans(NotMatchedMerchantTrans reportModel)
        {//JANAKA - 19/01/2021
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;

                if (reportModel.bank == null)
                    selectBank = 0;
                else
                    selectBank = Convert.ToInt32(reportModel.bank);

                if (Request.Form["Search"] != null && reportModel.Date != null)
                {

                    string TypeName = "";
                    if (reportModel.MerchantType == 1)
                        TypeName = "Bank to Merchant Not Match";
                    else
                        TypeName = "Merchant to CC Not Match";

                    string Merchant = "";
                    if (reportModel.MerchantID == null)
                    {
                        Merchant = "All";
                    }
                    else
                    {
                        Merchant = reportLogic.GetMerchantById(reportModel.MerchantID);
                    }

                    var result = reportLogic.GetNotMatchingMerchantTrans(reportModel.Date, selectBank, Merchant, reportModel.MerchantType);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    // var type = reportlogic.reportStatus(reportModel.type);

                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/NotMatchMerchantTrans.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_NOT_MATCH_MERCHANT_TRANS", result));



                    string bank = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }


                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("type", TypeName, false);
                    param[1] = new ReportParameter("user", User.FirstName(), false);
                    param[2] = new ReportParameter("bank", bank, false);
                    param[3] = new ReportParameter("Date", reportModel.Date.ToString(), false);
                    param[4] = new ReportParameter("MerchantId", Merchant, false);



                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "NotMatchMerchantReport");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "NotMatchCCTrans")]
        public ActionResult NotMatchCCTrans(NotMatchedCCTrans reportModel)
        {//JANAKA - 21/01/2021
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;

                if (reportModel.bank == null)
                    selectBank = 0;
                else
                    selectBank = Convert.ToInt32(reportModel.bank);

                if (Request.Form["Search"] != null && reportModel.AsAtDate != null)
                {
                    string Merchant = "";
                    if (reportModel.MerchantID == null)
                    {
                        Merchant = "All";
                    }
                    else
                    {
                        Merchant = reportLogic.GetMerchantById(reportModel.MerchantID);
                    }

                    var result = reportLogic.GetNotMatchingCCTrans(reportModel.AsAtDate, selectBank, Merchant);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/NotMatchCCTrans.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_NOT_MATCH_CC_TRANS", result));

                    string bank = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }


                    ReportParameter[] param = new ReportParameter[4];
                    param[0] = new ReportParameter("user", User.FirstName(), false);
                    param[1] = new ReportParameter("AsAtDate", reportModel.AsAtDate.ToString(), false);
                    param[2] = new ReportParameter("Merchant", Merchant.ToString(), false);
                    param[3] = new ReportParameter("bank", bank.ToString(), false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "NotMatchCCTrans");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "SendToBankTrans")]
        public ActionResult SendToBankTrans(SendToBankTrans reportModel)
        {//Kasun - 21/01/2021
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;
                int selectSite = 0;

                if (reportModel.bank == null)
                    selectBank = 0;
                else
                    selectBank = Convert.ToInt32(reportModel.bank);

                if (reportModel.site == null)
                    selectSite = 0;
                else
                    selectSite = Convert.ToInt32(reportModel.site);

                if (Request.Form["Search"] != null && reportModel.toDate != null)
                {


                    var result = reportLogic.GetsendToBankTrans(reportModel.toDate, selectBank, selectSite, reportModel.type);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/SendToBankTransRPT.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_SENDTOBANKTRANSDT", result));

                    string BankName = "";
                    string Site = "";
                    string Type = "";
                    if (reportModel.bank == null)
                    {
                        BankName = "All";
                    }
                    else
                    {
                        BankName = reportLogic.GetBankById(reportModel.bank);
                    }
                    if (reportModel.site == null)
                    {
                        Site = "All";
                    }
                    else
                    {
                        Site = reportLogic.GetSiteById(reportModel.site);
                    }

                    if (reportModel.type == 1)
                    {
                        Type = "Manual Punch";
                    }
                    else if (reportModel.type == 2)
                    {
                        Type = "Issued Cheque";
                    }
                    else if (reportModel.type == 3)
                    {
                        Type = "HO Deposit";
                    }
                    else if (reportModel.type == 4)
                    {
                        Type = "CC Offline";
                    }



                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("user", User.FirstName(), false);
                    param[1] = new ReportParameter("AsAtDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("site", Site.ToString(), false);
                    param[3] = new ReportParameter("bank", BankName.ToString(), false);
                    param[4] = new ReportParameter("type", Type.ToString(), false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;

                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "SendToBankTrans");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "RemovedTransactions")]
        public ActionResult RemovedTransactions(RemovedTransactions reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;
                string bank = "";
                string status = "";
                string mode = "";
                string statementType = "";
                int selectedStatement = 0;

                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.statement != null && reportModel.toDate != null)
                {

                    if (reportModel.bank == null)
                    {
                        selectBank = 0;
                        bank = "ALL";
                    }

                    else
                    {
                        selectBank = Convert.ToInt32(reportModel.bank);
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }
                    int SelectedMode = 0;

                    int selectedStatus = 0;

                    if (reportModel.status == null)
                    {
                        selectedStatus = 0;
                        status = "All";
                    }
                    else if (reportModel.status == 1)
                    {
                        status = "Pending";
                        selectedStatus = 1;
                    }
                    else if (reportModel.status == 2)
                    {
                        status = "Approved";
                        selectedStatus = 2;
                    }
                    if (reportModel.statement == 1)
                    {
                        statementType = "Cash Book";
                        selectedStatement = 1;
                        if (reportModel.mode == null)
                        {
                            SelectedMode = 0;
                            mode = "All";
                        }
                        else if (reportModel.mode == 1)
                        {
                            SelectedMode = 1;
                            mode = "Credit Card";
                        }
                        else if (reportModel.mode == 2)
                        {
                            SelectedMode = 2;
                            mode = "Cheque";
                        }
                        else if (reportModel.mode == 3)
                        {
                            SelectedMode = 3;
                            mode = "Bank Slip";
                        }
                        else if (reportModel.mode == 4)
                        {
                            SelectedMode = 4;
                            mode = "Western Union";
                        }
                    }
                    else if (reportModel.statement == 2)
                    {
                        statementType = "Bank Statement";
                        selectedStatement = 2;

                    }
                    else if (reportModel.statement == 3)
                    {
                        statementType = "CC Statement";
                        selectedStatement = 3;
                    }
                    else if (reportModel.statement == 4)
                    {
                        statementType = "Merchant Statement";
                        selectedStatement = 4;
                    }



                    var result = reportLogic.GetRemovedTransactions(reportModel.fromDate, reportModel.toDate, reportModel.statement, selectBank, selectedStatus, SelectedMode);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/RemovedTrans.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_REMOVEDTRANSDT", result));
                    ReportParameter[] param = new ReportParameter[7];
                    param[0] = new ReportParameter("FromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("ToDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("Statement", statementType.ToString(), false);
                    param[3] = new ReportParameter("Bank", bank.ToString(), false);
                    param[4] = new ReportParameter("Status", status.ToString(), false);
                    param[5] = new ReportParameter("Mode", mode.ToString(), false);
                    param[6] = new ReportParameter("User", User.UserId(), false);

                    reportViewer.LocalReport.SetParameters(param);
                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "NotMatchBookingReport");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "TreasuryAttendNoProof")]
        public ActionResult TreasuryAttendNoProof(TreasuryAttendNoProof reportModel)
        {//Kasun - 21/01/2021
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;
                int selectSite = 0;
                int selectMode = 0;

                if (reportModel.bank == null)
                    selectBank = 0;
                else
                    selectBank = Convert.ToInt32(reportModel.bank);

                if (reportModel.site == null)
                    selectSite = 0;
                else
                    selectSite = Convert.ToInt32(reportModel.site);

                if (reportModel.mode == null)
                    selectMode = 0;
                else
                    selectMode = Convert.ToInt32(reportModel.mode);

                if (Request.Form["Search"] != null && reportModel.toDate != null && reportModel.toDate != null)
                {


                    var result = reportLogic.GetTresuryNoProof(reportModel.fromDate, reportModel.toDate, selectBank, selectSite, selectMode);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/TresuryAttendNoProof.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_TERSURYNOPROOF", result));

                    string bank = "";
                    string Site = "";
                    string Mode = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }
                    if (reportModel.site == null)
                    {
                        Site = "All";
                    }
                    else
                    {
                        Site = reportLogic.GetSiteById(reportModel.site);
                    }

                    if (reportModel.mode == null)
                    {
                        Mode = "All";
                    }
                    else
                    {
                        Mode = reportLogic.GetPaymentModeById(reportModel.mode);
                    }



                    ReportParameter[] param = new ReportParameter[6];
                    param[0] = new ReportParameter("User", User.FirstName(), false);
                    param[1] = new ReportParameter("FromDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("ToDate", reportModel.toDate.ToString(), false);
                    param[3] = new ReportParameter("Site", Site.ToString(), false);
                    param[4] = new ReportParameter("Bank", bank.ToString(), false);
                    param[5] = new ReportParameter("Mode", Mode.ToString(), false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;

                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "SendToBankTrans");
                return View(reportModel);
            }

        }


        [AuthorizeUser(AccessLevel = "BatchOverSixMonthCheque")]
        public ActionResult BatchOverSixMonthCheque(BatchOverSixMonthCheque reportModel)

        {
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;
                string bank = "";
                string status = "";
                string mode = "";
                string statementType = "";
                int selectedStatement = 0;

                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    if (reportModel.bank == null)
                    {
                        selectBank = 0;
                        bank = "All";
                    }

                    else
                    {
                        selectBank = Convert.ToInt32(reportModel.bank);
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }
                    int SelectedMode = 0;

                    int selectedStatus = 0;

                    if (reportModel.status == null)
                    {
                        selectedStatus = 0;
                        status = "All";
                    }
                    else if (reportModel.status == 1)
                    {
                        status = "Not Matched";
                        selectedStatus = 1;
                    }
                    else if (reportModel.status == 2)
                    {
                        status = "Matched";
                        selectedStatus = 2;
                    }
                    else if (reportModel.status == 3)
                    {
                        status = "P/L Transfered";
                        selectedStatus = 3;
                    }


                    var result = reportLogic.GetBatchOverSixMonth(reportModel.fromDate, reportModel.toDate, selectBank, selectedStatus);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/OverSixMonthChequeBatch.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("TBL_OVERSIXMONTHBATCH", result));
                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("FromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("ToDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("Bank", bank.ToString(), false);
                    param[3] = new ReportParameter("Status", status.ToString(), false);
                    param[4] = new ReportParameter("User", User.UserId(), false);

                    reportViewer.LocalReport.SetParameters(param);
                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "NotMatchBookingReport");
                return View(reportModel);
            }

        }


        [AuthorizeUser(AccessLevel = "CCCommisionDetatil")]
        public ActionResult CCCommisionDetatil(CCCommisionDetatil reportModel)
        {//Kasun - 21/01/2021
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;
                int selectMID = 0;

                if (reportModel.bank == null)
                    selectBank = 0;
                else
                    selectBank = Convert.ToInt32(reportModel.bank);

                if (reportModel.MerchantId == null)
                    selectMID = 0;
                else
                    selectMID = Convert.ToInt32(reportModel.MerchantId);


                if (Request.Form["Search"] != null && reportModel.toDate != null && reportModel.fromDate != null)
                {


                    var result = reportLogic.GetCCCommisionDetail(reportModel.fromDate, reportModel.toDate, selectBank, selectMID);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/CCComDetailReport.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_CCCOMDETAIL", result));

                    string bank = "";
                    string merchantId = "";
                    string Mode = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }
                    if (reportModel.MerchantId == null)
                    {
                        merchantId = "All";
                    }
                    else
                    {
                        merchantId = reportLogic.GetMerchantById(reportModel.MerchantId);
                    }





                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("User", User.FirstName(), false);
                    param[1] = new ReportParameter("FromDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("ToDate", reportModel.toDate.ToString(), false);
                    param[3] = new ReportParameter("MerchantId", merchantId.ToString(), false);
                    param[4] = new ReportParameter("Bank", bank.ToString(), false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;

                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "SendToBankTrans");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "TransMovementSummery")]
        public ActionResult TransMovementSummery(TransMovSummery reportModel)
        {//Kasun - 21/01/2021
            try
            {
                if (reportModel.Year != 0 && reportModel.Month != 0)
                {
                    var lastDayOfMonth = DateTime.DaysInMonth(reportModel.Year, reportModel.Month);
                    reportModel.toDate = new DateTime(reportModel.Year, reportModel.Month, lastDayOfMonth);
                    reportModel.fromDate = new DateTime(reportModel.Year, reportModel.Month, 1);
                }

                var reportLogic = new ReportLogic();

                if (Request.Form["Search"] != null && reportModel.toDate != null && reportModel.fromDate != null && reportModel.bank != null && reportModel.source != null)
                {
                    if (reportModel.source == 1)
                    {
                        var result = reportLogic.GetTransMovementSummeryCashBook(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.source);
                        ReportViewer reportViewer = new ReportViewer();
                        reportViewer.ProcessingMode = ProcessingMode.Local;
                        reportViewer.SizeToReportContent = true;

                        reportViewer.Height = Unit.Percentage(100);
                        reportViewer.Width = Unit.Percentage(100);

                        reportViewer.LocalReport.ReportPath =
                            Server.MapPath("~/Reports/RDLC/TransMovSumCB.rdlc");


                        string bank = reportLogic.GetBankById(reportModel.bank);

                        ReportParameter[] param = new ReportParameter[5];
                        param[0] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                        param[1] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                        param[2] = new ReportParameter("bank", bank, false);
                        param[3] = new ReportParameter("user", User.FirstName(), false);
                        param[4] = new ReportParameter("source", "Cash Book", false);

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_TRMOVCB", result));
                        reportViewer.LocalReport.SetParameters(param);

                        ViewBag.ReportViewer = reportViewer;
                    }
                    else if (reportModel.source == 2 || reportModel.source == 3)
                    {

                        var result = reportLogic.GetTransMovementSummeryBSCC(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.source);
                        ReportViewer reportViewer = new ReportViewer();
                        reportViewer.ProcessingMode = ProcessingMode.Local;
                        reportViewer.SizeToReportContent = true;

                        reportViewer.Height = Unit.Percentage(100);
                        reportViewer.Width = Unit.Percentage(100);

                        reportViewer.LocalReport.ReportPath =
                            Server.MapPath("~/Reports/RDLC/BankRecStatementRDLC.rdlc");


                        string bank = reportLogic.GetBankById(reportModel.bank);
                        var source = "";
                        if (reportModel.source == 2)
                        {
                            source = "Bank Statement";
                        }
                        else
                        {
                            source = "CC Statement";
                        }

                        ReportParameter[] param = new ReportParameter[5];
                        param[0] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                        param[1] = new ReportParameter("fromDate", reportModel.toDate.ToString(), false);
                        param[2] = new ReportParameter("bank", bank, false);
                        param[3] = new ReportParameter("user", User.FirstName(), false);
                        param[4] = new ReportParameter("source", source, false);

                        reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DS_RECONCILESTATEMENT", result));
                        reportViewer.LocalReport.SetParameters(param);

                        ViewBag.ReportViewer = reportViewer;
                    }


                }
                else
                {
                    var result = reportLogic.GetRecSummary(null, null);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;

                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;

                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "BankRecSummary");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "BankWiseCCTransactions")]
        public ActionResult BankWiseCCTransactions(BankWiseCCTrans reportModel)

        {
            try
            {

                var reportLogic = new ReportLogic();
                int selectBank = 0;
                string bank = "";
                string type = "";
                string area = "";
                string channel = "";
                string statementType = "";
                int selectedStatement = 0;

                if (Request.Form["Search"] != null && reportModel.fromDate != null && reportModel.toDate != null)
                {

                    if (reportModel.bank == null)
                    {

                        bank = "All";
                    }

                    else
                    {

                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    if (reportModel.type == 1)
                    {
                        type = "BIN Wise";
                    }
                    else if (reportModel.type == 2)
                    {
                        type = "Merchant Wise";
                    }
                    if (reportModel.channel == null)
                    {

                        channel = "All";
                    }
                    else
                    {
                        channel = reportLogic.GetChannelById(reportModel.channel);
                    }

                    if (reportModel.area == null)
                    {

                        area = "All";
                    }
                    else
                    {
                        area = reportLogic.GetAreaById(reportModel.area);
                    }


                    var result = reportLogic.GetBankWiseCCTransactions(reportModel.fromDate, reportModel.toDate, reportModel.bank, reportModel.type, reportModel.channel, reportModel.area);
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.LocalReport.ReportPath =
                   Server.MapPath("~/Reports/RDLC/BankWiseCCTrans.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_BANKWISECC", result));
                    ReportParameter[] param = new ReportParameter[7];
                    param[0] = new ReportParameter("fromDate", reportModel.fromDate.ToString(), false);
                    param[1] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                    param[2] = new ReportParameter("Bank", bank.ToString(), false);
                    param[3] = new ReportParameter("type", type, false);
                    param[4] = new ReportParameter("channel", channel, false);
                    param[5] = new ReportParameter("area", area, false);
                    param[6] = new ReportParameter("User", User.UserId(), false);

                    reportViewer.LocalReport.SetParameters(param);
                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "NotMatchBookingReport");
                return View(reportModel);
            }

        }

        [AuthorizeUser(AccessLevel = "AgingSummeryReport")]
        public ActionResult AgingSummeryReport(AgingSummery reportModel)
        {
            try
            {

                var reportLogic = new ReportLogic();
                if (Request.Form["Search"] != null)
                {
                    var result = new List<TransAginSum>();
                    if (reportModel.bank == null)
                    {
                        result = reportLogic.GetAgingSummeryDataAll(reportModel.bank, reportModel.area, reportModel.district, reportModel.site);
                    }
                    else
                    {
                        result = reportLogic.GetAgingSummeryDataBank(reportModel.bank, reportModel.area, reportModel.district, reportModel.site);
                    }
                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.ProcessingMode = ProcessingMode.Local;
                    reportViewer.SizeToReportContent = true;
                    reportViewer.LocalReport.ReportPath = Server.MapPath("~/Reports/RDLC/AgingSummery.rdlc");

                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_AGINGSUMMERY", result));


                    string bank = "";
                    string area = "";
                    string district = "";
                    string site = "";
                    if (reportModel.bank == null)
                    {
                        bank = "All";
                    }
                    else
                    {
                        bank = reportLogic.GetBankById(reportModel.bank);
                    }

                    if (reportModel.area == null)
                    {
                        area = "All";
                    }
                    else
                    {
                        area = reportLogic.GetAreaById(reportModel.area);
                    }
                    if (reportModel.district == null)
                    {
                        district = "All";
                    }
                    else
                    {
                        district = reportLogic.GetDistrictById(reportModel.district);
                    }
                    if (reportModel.site == null)
                    {
                        site = "All";
                    }
                    else
                    {
                        site = reportLogic.GetSiteById(reportModel.site);
                    }


                    ReportParameter[] param = new ReportParameter[5];
                    param[0] = new ReportParameter("bank", bank, false);
                    param[1] = new ReportParameter("user", User.FirstName(), false);
                    param[2] = new ReportParameter("area", area, false);
                    param[3] = new ReportParameter("district", district, false);
                    param[4] = new ReportParameter("site", site, false);


                    reportViewer.LocalReport.SetParameters(param);


                    ViewBag.ReportViewer = reportViewer;
                }
                else
                {

                    ReportViewer reportViewer = new ReportViewer();
                    reportViewer.Visible = false;
                    ViewBag.ReportViewer = reportViewer;
                }

                return View(reportModel);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "AgingSummeryReport");
                return View(reportModel);
            }
        }

        struct DocumentModel
        {
            public string documentType { get; set; }
            public string RSLPeriod { get; set; }
            public string rslPeriodId { get; set; }
            public string branchCode { get; set; }
        }
        struct DocumentModel2
        {
            public string fromDate { get; set; }
            public string toDate { get; set; }
            public string documentType { get; set; }
            public string rslPeriod { get; set; }
            public string rslPeriodId { get; set; }
            public string documentNo { get; set; }
            public string documentAmount { get; set; }
        }

        struct AuthModel
        {
            public string userName { get; set; }
            public string password { get; set; }
            public string authType { get; set; }
        }
        struct AuthDetailVm
        {
            public string userName { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public string JwtToken { get; set; }
        }

        struct DocCountResModel
        {
            public string rslperiod { get; set; }
            public string sitecode { get; set; }
            public string sitename { get; set; }
            public string paymentmode { get; set; }
            public int noofdocuments { get; set; }
            public int noofcbentries { get; set; }

        }

    }


}