using Microsoft.Reporting.WebForms;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class ReportDownloadController : Controller
    {

        ReportLogic reportlogic = new ReportLogic();
        // GET: ReportDownload

        [AuthorizeUser(AccessLevel = "ReportDownload")]
        public ActionResult DownLoadRecRpt()
        {
            return View();
        }


        public ActionResult DownloadReport(int Year, int Month, int Bank)
        {
            try
            {
                // Prepare data for the reports
                DateTime? toDate = null;

                int lastDayOfMonth = DateTime.DaysInMonth(Year, Month);
                toDate = new DateTime(Year, Month, lastDayOfMonth);


                var reportLogic = new RptDloadCtrlLogic();
                string bankName = reportLogic.GetBankById(Bank);
                List<byte[]> renderedReports = new List<byte[]>();
                var RecId = 0;

                // List of RDLC files and their corresponding data sources
                List<ReportConfig> reportConfigs = new List<ReportConfig>();
                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecStatementRDLC.rdlc"),
                    DataSourceName = "DS_RECONCILESTATEMENT",
                    Data = reportLogic.GetRecSummary(toDate, Bank),
                    RptType = "RecSummery"
                });


                var data = reportConfigs.Last().Data;
                List<RecSummaryModel> dataList = (List<RecSummaryModel>)data;
                RecSummaryModel singleModel = dataList[0];
                // var dataObject =   (RecSummaryModel)data;
                RecId = (Int32)singleModel.ItemId;

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));

                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecDetailed.rdlc"),
                    DataSourceName = "DS_DNRDETAIL",
                    Data = reportLogic.GetRecDetailData(toDate, 0, Bank, "Admin", RecId),
                    RptType = "DNR"
                });

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));

                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecDetailedForDNRCC.rdlc"),
                    DataSourceName = "DS_BANK_REC_DETAILED_FOR_DNRCC",
                    Data = reportLogic.GetRecDetailData(toDate, 1, Bank, "Admin", RecId),
                    RptType = "DNRCC"
                });

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));

                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecDetailed.rdlc"),
                    DataSourceName = "DS_DNRDETAIL",
                    Data = reportLogic.GetRecDetailData(toDate, 2, Bank, "Admin", RecId),
                    RptType = "CNP"
                });

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));

                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecDetailed.rdlc"),
                    DataSourceName = "DS_DNRDETAIL",
                    Data = reportLogic.GetRecDetailData(toDate, 3, Bank, "Admin", RecId),
                    RptType = "UP"
                });

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));

                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecDetailed.rdlc"),
                    DataSourceName = "DS_DNRDETAIL",
                    Data = reportLogic.GetRecDetailData(toDate, 4, Bank, "Admin", RecId),
                    RptType = "UR"
                });

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));


                reportConfigs.Add(new ReportConfig
                {
                    RdlcFilePath = Server.MapPath("~/Reports/RDLC/BankRecDetailedForURCC.rdlc"),
                    DataSourceName = "DS_BANK_REC_DETAILED_FOR_URCC",
                    Data = reportLogic.GetRecDetailData(toDate, 5, Bank, "Admin", RecId),
                    RptType = "URCC"
                });

                renderedReports.Add(GenerateReport(reportConfigs.Last().RdlcFilePath, reportConfigs.Last().DataSourceName, reportConfigs.Last().Data, bankName, toDate, Bank, reportConfigs.Last().RptType, Year, Month));

                // Load and render each report
                //foreach (var config in reportConfigs)
                //{
                //    byte[] renderedReport = GenerateReport(config.RdlcFilePath, config.DataSourceName, config.Data, reportLogic, toDate, Bank, config.RptType);
                //    renderedReports.Add(renderedReport);
                //}

                // Package all rendered reports into a ZIP file
                byte[] zipFile = PackageReports(renderedReports, reportConfigs, bankName, RecId);

                string fileName = $"Rec_{RecId}_{bankName}.zip";

                // Return the ZIP file as a downloadable file
                // return File(zipFile, "application/zip", fileName);
                Response.Clear();
                Response.ContentType = "application/zip";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                Response.BinaryWrite(zipFile);
                Response.End();

                // Return an empty result
                return new EmptyResult();
            }
            catch (Exception e)
            {
                // Log any exceptions
                Logger.LogWriter3("SITS.SIN.BRS.BL.Controller", e, "ReportController", "GenerateReports");
                return null;
            }
        }

        private byte[] GenerateReport(string rdlcFilePath, string dataSourceName, object data, string bankName, DateTime? toDate, int? bank, string RptType, int Year, int Month)
        {
            // Initialize LocalReport and load RDLC file
            LocalReport report = new LocalReport();
            using (FileStream fs = new FileStream(rdlcFilePath, FileMode.Open, FileAccess.Read))
            {
                report.LoadReportDefinition(fs);
            }

            // Add the data source to the report
            report.DataSources.Add(new ReportDataSource(dataSourceName, data));

            // Set report parameters as needed

            if (RptType == "RecSummery")
            {
                ReportParameter[] parameters = new ReportParameter[]
           {
        new ReportParameter("toDate", toDate?.ToString()),
        new ReportParameter("bank", bankName),
        new ReportParameter("user",User.UserId())
           };
                report.SetParameters(parameters);
            }
            else
            {
                ReportParameter[] param = new ReportParameter[5];
                //param[0] = new ReportParameter("toDate", reportModel.toDate.ToString(), false);
                param[0] = new ReportParameter("year", Year.ToString(), false);
                param[1] = new ReportParameter("month", Month.ToString(), false);
                param[2] = new ReportParameter("type", RptType, false);
                param[3] = new ReportParameter("bank", bankName, false);
                param[4] = new ReportParameter("user", User.UserId(), false);

                report.SetParameters(param);
            }

            // Render the report
            string mimeType, encoding, extension;
            string[] streamIds;
            Warning[] warnings;
            return report.Render("EXCELOPENXML", null, out mimeType, out encoding, out extension, out streamIds, out warnings);
        }

        // Method to package multiple reports into a ZIP file
        private byte[] PackageReports(List<byte[]> renderedReports, List<ReportConfig> reportConfigs, string bankName, int recId)
        {


            // Create a memory stream to hold the ZIP file
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Create a ZIP archive
                using (ZipArchive zip = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    // Add each report as a separate entry in the ZIP file
                    for (int i = 0; i < renderedReports.Count; i++)
                    {
                        ReportConfig config = reportConfigs[i];

                        // Generate a unique file name for the report based on its configuration
                        string fileName = GenerateFileName(config, bankName, recId);

                        // Create a ZIP entry with the generated file name
                        ZipArchiveEntry entry = zip.CreateEntry(fileName);
                        using (Stream entryStream = entry.Open())
                        {
                            entryStream.Write(renderedReports[i], 0, renderedReports[i].Length);
                        }
                    }
                }

                // Return the ZIP file as a byte array
                return memoryStream.ToArray();
            }
        }

        private string GenerateFileName(ReportConfig config, string bankName, int recId)
        {
            return $"Rec_{recId}_{bankName}_{config.RptType}.xlsx";
            // return $"Report_Type{config.RptType}_{DateTime.Now:yyyyMMdd_HH}.xlsx";
        }

        // Struct to hold RDLC file path, data source name, and data for each report
        private struct ReportConfig
        {
            public string RdlcFilePath { get; set; }
            public string DataSourceName { get; set; }
            public object Data { get; set; }
            public string RptType { get; set; }
        }
    }


}