using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Helper;
using SITS.SIN.BRS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using static SITS.SIN.BRS.BL.Controller.GenerateBatchCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class GenerateBatchController : Controller
    {

        GenerateBatchCtrlLogic generateBatchCtrlLogic = new GenerateBatchCtrlLogic();
        ApiRequestsAddHelper ApiHelper = new ApiRequestsAddHelper();
        SBRSEntities sBRSEntities = new SBRSEntities();
        // GET: GenerateBatch

        [AuthorizeUser(AccessLevel = "BankAdjustmentBatch")]
        public ActionResult GenerateEntry()
        {
            return View();
        }

        public JsonResult GetLastCretatedDate(int modeId)
        {
            return Json(generateBatchCtrlLogic.GetLastCretatedDate(modeId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPendingIFSBatch(int modeId)
        {
            return Json(generateBatchCtrlLogic.GetPendingIFSBatch(modeId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetIFSSentBatch(int modeId)
        {
            return Json(generateBatchCtrlLogic.GetIFSSentBatch(modeId), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetActiveBankMaster()
        {
            return Json(generateBatchCtrlLogic.GetActiveBankMaster(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActivePaymentTypeList()
        {
            return Json(generateBatchCtrlLogic.GetActivePaymentTypeList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult SentToIFS(List<TransactionStatementEntity> FilteredPendinList)
        {
            var result = UpdateBatchIfs(FilteredPendinList).ConfigureAwait(false).GetAwaiter().GetResult();
            if (result == true)
            {
                return Json(generateBatchCtrlLogic.SentToIFS(FilteredPendinList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            }
            else
            {

                return Json(false, JsonRequestBehavior.AllowGet);
            }
           
        }

        public JsonResult GenrateExcel(List<TransactionStatementEntity> FilteredIFSPendinList)
        {
            return Json(generateBatchCtrlLogic.GenrateExcel(FilteredIFSPendinList), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProcessBatch(int BankId, int ModeId, string StartDate, string EndDate,string note)
        {
             return Json(generateBatchCtrlLogic.ProcessBatch(BankId, ModeId, StartDate, EndDate, note, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
        }


        public async Task<bool> UpdateBatchIfs(List<TransactionStatementEntity> SentToIfs)
        {

            try
            {

                var apiUrl = ConfigurationManager.AppSettings["ApiUrl"];
                var authUrl = apiUrl + "/api/Token/Request";
                var URUrl = apiUrl + "/api/create/brsRecord";
                var jwt = "";
                var userName = ConfigurationManager.AppSettings["ApiUserName"];
                var Password = ConfigurationManager.AppSettings["ApiPassword"];
                var AuthType = ConfigurationManager.AppSettings["AuthType"];


                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;



                using (var httpClient = new HttpClient())

                {

                    httpClient.DefaultRequestHeaders.Add("Username", userName);
                    httpClient.DefaultRequestHeaders.Add("Password", Password);



                    using (var response = await httpClient.PostAsync(authUrl, null).ConfigureAwait(false))

                    {

                        if (response.StatusCode == HttpStatusCode.OK)

                        {
                            Logger.LogWriter2("BATCHAPICall", "JWTOK", "JWTAUTH", "UpdateBatchIfs");
                            string apiResponse = await response.Content.ReadAsStringAsync();

                            var repositories = JsonConvert.DeserializeObject<AuthDetailVm>(apiResponse);

                            jwt = repositories.token;
                            UrIfsModel urIfsModel = new UrIfsModel();
                            ApiRequestrecords apirecords = new ApiRequestrecords();





                            foreach (var item in SentToIfs)
                            {
                                var BatchMaster = sBRSEntities.TBL_BATCHENTRYMASTER.Find(item.BtchMasterID);
                                var type = "";
                                var codeA = "";
                                var text = "";
                                if (BatchMaster != null)
                                {
                                    type = BatchMaster.BATCHTYPE;

                                    text = type + " " + BatchMaster.FROMDATE.Value.ToShortDateString() + "-" + BatchMaster.TODATE.Value.ToShortDateString();
                                    if (type == "BC")
                                    {
                                        codeA = "1002001";
                                    }
                                    else if (type == "VC")
                                    {
                                        codeA = "8066004";
                                    }
                                    else if (type == "CC")
                                    {
                                        codeA = "8000006";
                                    }

                                }
                              
                                urIfsModel = new UrIfsModel
                                {
                                    transactionsId = 0,
                                    company = "SSL",
                                    transType = "DC",
                                    transactionDate = Convert.ToDateTime(item.CreatedDate.ToString()),
                                    brsReferenceNo = item.BatchNo,
                                    identity = "",
                                    documentType = "CHECK",
                                    checkNo = null,
                                    voucherType = "",
                                    voucherNo = "0",
                                    amountInTransCurr = item.Amount,
                                    currencyRate = 1,
                                    currencyCode = "LKR",
                                    amountInAccCurr = item.Amount,
                                    bcdSequenceNo = "",
                                    bankId = null,
                                    bankSlipNo = null,
                                    urReason = null,
                                    cashAccount = sBRSEntities.TBL_BANKMASTER.Find(item.BankId).GLCODE,
                                    invoiceSeries = "",
                                    invoiceNo = "",
                                    installmentId = null,
                                    newItem = "",
                                    payTerm = "",
                                    codeA = codeA,
                                    codeB = "HAA01",
                                    codeC = "",
                                    text = item.BatchNo,
                                    userId = User.UserId(),
                                    status = "Planned",
                                    ifsPostedVouType = "0",
                                    ifsPostedVouNo = null,
                                    ErrorMessage = "",
                                };

                                apirecords = new ApiRequestrecords
                                {
                                    Company = urIfsModel.company,
                                    TransType = urIfsModel.transType,
                                    TransactionDate = urIfsModel.transactionDate,
                                    BrsReferenceNo = urIfsModel.brsReferenceNo,
                                    DocumentType = urIfsModel.documentType,
                                    AmountInTransCurr = urIfsModel.amountInTransCurr,
                                    CurrencyRate = urIfsModel.currencyRate,
                                    CurrencyCode = urIfsModel.currencyCode,
                                    AmountInAccCurr = item.Amount,
                                    UserId = urIfsModel.userId,
                                    Status = "Pending",
                                    Message = "",
                                };
                                var transactionId = await ApiHelper.AddApiRequest(apirecords);

                                urIfsModel.transactionsId = transactionId;

                                //using (var httpClient2 = new HttpClient())
                                //{
                                httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", jwt);
                                var json1 = JsonConvert.SerializeObject(urIfsModel, Formatting.Indented);

                                var data1 = new StringContent(json1, Encoding.UTF8, "application/json");
                                Logger.LogWriter2("BATCHAPICall", json1, "BATCHAPIRequest", "UpdateBatchIfs");
                                using (var response2 = await httpClient.PostAsync(URUrl, data1).ConfigureAwait(false))

                                {
                                    var responseContent = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);
                                    JObject json = JObject.Parse(responseContent);

                                    string status = json["status"]?.ToString();

                                    if (status == "SUCCESS")
                                    {

                                        string apiResponse1 = await response2.Content.ReadAsStringAsync();
                                        await ApiHelper.UpdateApiRequest(transactionId, "Success", "Transaction Success!");
                                        Logger.LogWriter2("BATCHAPICall", apiResponse1, "URAPIResponse", "UpdateBatchIfs");

                                    }
                                    else
                                    {
                                        Logger.LogWriter2("BATCHAPICall", response2.ToString(), "BatchAPIResponseFail", "UpdateBatchIfs");
                                        await ApiHelper.UpdateApiRequest(transactionId, "Failed", "Transaction Failed!");
                                        return false;
                                    }

                                }
                                //}

                            }
                        }
                    }


                }
                return true;
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", e, "GenerateBatchController", "UpdateBatchIfs");

                return false;
            }
        }

        struct DocumentModel
        {
            public string documentType { get; set; }
            public string RSLPeriod { get; set; }
            public string rslPeriodId { get; set; }
            public string branchCode { get; set; }

        }
        struct UrIfsModel
        {
            public int transactionsId { get; set; }
            public string company { get; set; }
            public string transType { get; set; }
            public DateTime transactionDate { get; set; }
            public string brsReferenceNo { get; set; }
            public string identity { get; set; }
            public string documentType { get; set; }
            public string checkNo { get; set; }
            public string voucherType { get; set; }
            public string voucherNo { get; set; }
            public decimal amountInTransCurr { get; set; }
            public int currencyRate { get; set; }
            public string currencyCode { get; set; }
            public decimal amountInAccCurr { get; set; }
            public string bcdSequenceNo { get; set; }
            public string bankId { get; set; }
            public string bankSlipNo { get; set; }
            public string urReason { get; set; }
            public string cashAccount { get; set; }
            public string invoiceSeries { get; set; }
            public string invoiceNo { get; set; }
            public string installmentId { get; set; }
            public string newItem { get; set; }
            public string payTerm { get; set; }
            public string codeA { get; set; }
            public string codeB { get; set; }
            public string codeC { get; set; }
            public string text { get; set; }
            public string userId { get; set; }
            public string status { get; set; }
            public string ifsPostedVouType { get; set; }
            public string ifsPostedVouNo { get; set; }
            public string ErrorMessage { get; set; }
        }

        struct AuthModel
        {
            public string userName { get; set; }
            public string password { get; set; }
            public string authType { get; set; }
        }
        struct AuthDetailVm
        {
            public string status { get; set; }
            public string message { get; set; }
            public string token { get; set; }
            public string expiresIn { get; set; }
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