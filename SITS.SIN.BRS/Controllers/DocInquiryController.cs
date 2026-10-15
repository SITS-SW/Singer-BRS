using Newtonsoft.Json;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class DocInquiryController : Controller
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        DocInquiryCtrlLogiccs docInquiryCtrlLogiccs = new DocInquiryCtrlLogiccs();
        // GET: DocInquiry
        [AuthorizeUser(AccessLevel = "DocInquiry")]
        public ActionResult DocInquiry()
        {
            return View();
        }

        public JsonResult GetAllRslPeriods()
        {
            return Json(docInquiryCtrlLogiccs.GetAllRslPeriods(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveSiteList()
        {
            return Json(docInquiryCtrlLogiccs.GetActiveSiteList(), JsonRequestBehavior.AllowGet);
       
        }

        public async System.Threading.Tasks.Task<JsonResult> RetrieveDocumentsAsync(string RslPeriodId, string Source, string DocumentNo, string StartDate, string EndDate, decimal Amount)
        {
            List<DocumentModel> Documents = new List<DocumentModel>();
            List<DocumentResModel> DocumentResModelList = new List<DocumentResModel>();
            
            var apiUrl = ConfigurationManager.AppSettings["DocInquiryUrl"];
            var authUrl = ConfigurationManager.AppSettings["DocAuthUrl"];
            var jwt = "";
            var userName = ConfigurationManager.AppSettings["AuthUserName"];
            var Password = ConfigurationManager.AppSettings["AuthPassword"];
            var AuthType = ConfigurationManager.AppSettings["AuthType"];
            try
            {
               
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
                    if (RslPeriodId == "0" && StartDate == "" && EndDate=="")
                    {
                        FromDate = "";
                        EndDate = "";
                    }
                    else if (RslPeriodId == "0" && StartDate != "" && EndDate != "")
                    {
                        FromDate = Convert.ToDateTime(StartDate).ToString("yyyy-MM-dd");
                        EndDate = Convert.ToDateTime(EndDate).ToString("yyyy-MM-dd");
                    }
                    else if (RslPeriodId != "")
                   
                    {
                        var rsldId = Convert.ToDecimal(RslPeriodId);
                        rslPId = RslPeriodId;
                        var RslPeriod = sBRSEntities.TBL_RSLPERIODMASTER.FirstOrDefault(x => x.ID == rsldId);
                        if (RslPeriod != null)
                        {
                            //FromDate = Convert.ToDateTime(RslPeriod.STARTDATE).ToString("MM/dd/yyyy");
                            //EndDate = Convert.ToDateTime(RslPeriod.ENDDATE).ToString("MM/dd/yyyy");
                            //rslPeriod = Convert.ToDateTime(RslPeriod.STARTDATE).ToString("dd-MM-yyyy") + " - " + Convert.ToDateTime(RslPeriod.ENDDATE).ToString("dd-MM-yyyy");
                        }
                    }

                    if (Amount==0)
                    {
                        docAmount = "";
                    }
                    else
                    {
                        docAmount = Amount.ToString();
                    }

                    DocumentModel documentModel = new DocumentModel { fromDate= FromDate, toDate = EndDate, documentType = Source, rslPeriod = rslPeriod, rslPeriodId = rslPId, documentNo = DocumentNo, documentAmount = docAmount, isChequeIssue = false};
                    var docmod2 = new DocumentModel2();
                    var json1 = JsonConvert.SerializeObject(documentModel, Formatting.Indented);
                    var json2 = JsonConvert.SerializeObject(docmod2, Formatting.Indented);

                    var data1 = new StringContent(json1, Encoding.UTF8, "application/json");

                    using (var response = await httpClient.PostAsync(authUrl, data))

                    {

                        if (response.StatusCode == HttpStatusCode.OK)

                        {

                            string apiResponse = await response.Content.ReadAsStringAsync();

                            var repositories = JsonConvert.DeserializeObject<AuthDetailVm>(apiResponse);

                            jwt = repositories.JwtToken;
                            httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", jwt);
                            using (var response2 = await httpClient.PostAsync(apiUrl, data1))

                            {

                                if (response2.StatusCode == HttpStatusCode.OK)

                                {

                                    string apiResponse1 = await response2.Content.ReadAsStringAsync();

                                    DocumentResModelList = JsonConvert.DeserializeObject<List<DocumentResModel>>(apiResponse1);

                                   
                                }

                            }
                        }

                    }

                }
                var ResTarns= Json(DocumentResModelList, JsonRequestBehavior.AllowGet);
                ResTarns.MaxJsonLength = Int32.MaxValue;
                return ResTarns;
            }
            catch (Exception ex)
            {
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "DocInquiryController", "RetrieveDocumentsAsync");
                return Json(DocumentResModelList, JsonRequestBehavior.AllowGet);
            }

           
        }
        struct DocumentModel
        {
            public string fromDate { get; set; }
            public string toDate { get; set; }
            public string documentType { get; set; }
            public string rslPeriod { get; set; }
            public string rslPeriodId { get; set; }
            public string documentNo { get; set; }
            public string documentAmount { get; set; }
            public bool isChequeIssue { get; set; }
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
        public class DocumentLineDto
        {
            public string documentNo { get; set; }
            public decimal documentAmount { get; set; }
        }
        public class DocumentResModel
        {
            public int id { get; set; }
            public string documentType { get; set; }
            public bool isChequeIssue { get; set; }
            public string rslPeriod { get; set; }
            public List<DocumentLineDto> documentLines { get; set; }

            public string documentNo { get; set; }
            public decimal documentAmount { get; set; }
            public string documentUrl { get; set; }
            public string rootUrl { get; set; }
            public string remark { get; set; }
            public string rslPeriodId { get; set; }
            public string folder { get; set; }
            public string branchCode { get; set; }
            public string captureType { get; set; }
            public string createdBy { get; set; }
            public DateTime ? created { get; set; }
            public string lastModifiedBy { get; set; }
            public DateTime ? lastModified { get; set; }
            public bool isActive { get; set; }
            public bool isMultiple { get; set; }

        }


    }
}