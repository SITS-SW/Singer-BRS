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
using static SITS.SIN.BRS.BL.Controller.TransactionMatchingCtrlLogic;

namespace SITS.SIN.BRS.Controllers
{
    public class TransactionMatchingController : Controller
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        ApiRequestsAddHelper ApiHelper = new ApiRequestsAddHelper();


        TransactionMatchingCtrlLogic transactionMatchingCtrlLogic = new TransactionMatchingCtrlLogic();
        // GET: TransactionMatching

        [AuthorizeUser(AccessLevel = "TransactionMatching")]
        public ActionResult TransactionMatching()
        {
            return View();
        }
        public JsonResult GetActiveBankMaster()
        {
            return Json(transactionMatchingCtrlLogic.GetActiveBankMaster(User.EmployeeType(), User.UserId()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActivePaymentTypeList()
        {
            return Json(transactionMatchingCtrlLogic.GetActivePaymentTypeList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveRslPeriodList()
        {
            return Json(transactionMatchingCtrlLogic.GetActiveRslPeriodList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetActiveSiteList()
        {
            return Json(transactionMatchingCtrlLogic.GetActiveSiteList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ClearButtonClicked()
        {
            return Json(transactionMatchingCtrlLogic.ClearReservation(User.UserId()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ClearReservation()
        {
            return Json(transactionMatchingCtrlLogic.ClearReservation(User.UserId()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ReserveTransActions(int BankId, int SiteId, int ModeId, int RslPeriodId, string TransType, string StartDate, string EndDate,decimal FromAmount, decimal ToAmount)
        {
            //var esr = Json(TnXBooking.GetUnmatchTnxForByBankID(bankID, DocumentNo, fromDate, toDate, fromAmount, toAmount, AuthCode), JsonRequestBehavior.AllowGet);
            //esr.MaxJsonLength = Int32.MaxValue; 
            //return esr;
            if (User.EmployeeType() == "Tresury")
            {
                var ResTrans = Json(transactionMatchingCtrlLogic.ReserveTransActionsTRE(BankId, SiteId, ModeId, RslPeriodId, TransType,User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
                ResTrans.MaxJsonLength = Int32.MaxValue;
                return ResTrans;
            }
            else if (User.EmployeeType() == "Finance")
            {
                var ResTrans = Json(transactionMatchingCtrlLogic.ReserveTransActionsFin(BankId, SiteId, ModeId,  TransType, StartDate, EndDate, FromAmount, ToAmount, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
                ResTrans.MaxJsonLength = Int32.MaxValue;
                return ResTrans;
            }
            return null;
        }


        public JsonResult ReserveTransActionsCheck()
        {
            return Json(transactionMatchingCtrlLogic.ReserveTransActionsCheck(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckIsUnmatchable()
        {
            return Json(transactionMatchingCtrlLogic.CheckIsUnmatchable(User.UserId()), JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetSuggestedTransList(decimal Amount, string DocumentNo, int Index, int PaymentModeId)
        {
            return Json(transactionMatchingCtrlLogic.GetSuggestedTransList(Amount, DocumentNo, Index, PaymentModeId), JsonRequestBehavior.AllowGet);
        }
        public JsonResult ProcessTransActions(List<TransactionMatchingCtrlLogic.TransactionMatchingEntity> TransactioList)
        {
            try
            {
                List<TransactionMatchingEntity> filterdList = new List<TransactionMatchingEntity>();

                var UrtRans = TransactioList.Where(x => x.UNDERREMITANCESTATUS == true).ToList();
                var nonUrTrans = TransactioList.Where(x => x.UNDERREMITANCESTATUS == false).ToList();

                if (UrtRans.Count > 0)
                {
                    foreach (var item in UrtRans)
                    {
                        var result = UpdateURIfs(item).ConfigureAwait(false).GetAwaiter().GetResult();
                        if (result.Success)
                        {
                            filterdList.Add(result);
                        }
                    }


                }
                if (nonUrTrans.Count > 0)
                {
                    filterdList.AddRange(nonUrTrans);
                }
                return Json(transactionMatchingCtrlLogic.ProcessTransActions(filterdList, User.UserId(), User.Department(), User.EmployeeType()), JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", e, "TransactionMatchingController", "UpdateURIfs");
                return null;
            }

        }


        public async Task<TransactionMatchingEntity> UpdateURIfs(TransactionMatchingEntity UrtRans)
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
                            Logger.LogWriter2("URAPICall", "JWTOK", "JWTAUTH", "UpdateURIfs");
                            string apiResponse = await response.Content.ReadAsStringAsync();

                            var repositories = JsonConvert.DeserializeObject<AuthDetailVm>(apiResponse);

                            jwt = repositories.token;
                            UrIfsModel urIfsModel = new UrIfsModel();
                            ApiRequestrecords apirecords = new ApiRequestrecords();




                            if (UrtRans.TRANSACTIONPAYMENTMODE == 3)
                            {
                                //urIfsModel = new UrIfsModel
                                //{
                                //    transactionsId = UrtRans.ReconcileGLId,
                                //    company = "SSL",
                                //    transType = "URBS",
                                //    transactionDate = Convert.ToDateTime(UrtRans.TRANSACTIONDATE),
                                //    brsReferenceNo = "",
                                //    identity = UrtRans.CustomerNo,
                                //    documentType = "BS",
                                //    checkNo = UrtRans.DOCUMENTNO,
                                //    voucherType = UrtRans.VoucherType ?? "",
                                //    voucherNo = UrtRans.VOUCHERNO ?? "0",
                                //    amountInTransCurr = 0,
                                //    currencyRate = 0,
                                //    currencyCode = "",
                                //    amountInAccCurr = UrtRans.AMOUNT.ToString(),
                                //    bcdSequenceNo = UrtRans.ReferenceNo,
                                //    bankId = Convert.ToInt32(sBRSEntities.TBL_BANKMASTER.Find(UrtRans.BANKID).BANKCODE),
                                //    bankSlipNo = UrtRans.DOCUMENTNO ?? "0",
                                //    urReason = sBRSEntities.TBL_UNDERREMITANCEREASON.Find(UrtRans.SelectedReason.ID).REASON,
                                //    cashAccount = sBRSEntities.TBL_BANKMASTER.Find(UrtRans.BANKID).GLCODE,
                                //    invoiceSeries = "",
                                //    invoiceNo = "",
                                //    installmentId = "0",
                                //    newItem = "",
                                //    payTerm = "",
                                //    codeA = "0",
                                //    codeB = "",
                                //    text = "",
                                //    //userId = User.UserId(),
                                //    userId = "rukshand",
                                //    status = "Planned",
                                //    ifsPostedVouType = "0",
                                //    ifsPostedVouNo = "0",
                                //    ErrorMessage = "",
                                //};
                                urIfsModel = new UrIfsModel
                                {
                                    transactionsId = UrtRans.ReconcileGLId,
                                    company = "SSL",
                                    transType = "URBS",
                                    transactionDate = DateTime.Now,
                                    brsReferenceNo = "",
                                    identity = UrtRans.CustomerNo,
                                    documentType = " ",
                                    checkNo = " ",
                                    voucherType = " ",
                                    voucherNo = null,
                                    amountInTransCurr = 0,
                                    currencyRate = 1,
                                    currencyCode = "",
                                    amountInAccCurr = UrtRans.AMOUNT.ToString(),
                                    bcdSequenceNo = UrtRans.ReferenceNo,
                                    bankId = Convert.ToInt32(sBRSEntities.TBL_BANKMASTER.Find(UrtRans.BANKID).BANKCODE),
                                    bankSlipNo = UrtRans.DOCUMENTNO ?? "0",
                                    urReason = sBRSEntities.TBL_UNDERREMITANCEREASON.Find(UrtRans.SelectedReason.ID).REASON,
                                    cashAccount = sBRSEntities.TBL_BANKMASTER.Find(UrtRans.BANKID).GLCODE,
                                    invoiceSeries = "",
                                    invoiceNo = "",
                                    installmentId = null,
                                    newItem = "",
                                    payTerm = "",
                                    codeA = null,
                                    codeB = "",
                                    text = "",
                                    userId = User.UserId(),
                                    status = "Planned",
                                    ifsPostedVouType = " ",
                                    ifsPostedVouNo = null,
                                    ErrorMessage = "",
                                };
                            }
                            else
                            {
                                var docType = "";
                                if (UrtRans.TRANSACTIONPAYMENTMODE == 1)
                                {
                                    docType = "CREDIT CARD";
                                }
                                else if (UrtRans.TRANSACTIONPAYMENTMODE == 2)
                                {
                                    docType = "CHECK";
                                }
                                else if (UrtRans.TRANSACTIONPAYMENTMODE == 4)
                                {
                                    docType = "WU";
                                }

                                //urIfsModel = new UrIfsModel
                                //{
                                //    transactionsId = UrtRans.ReconcileGLId,
                                //    company = "SSL",
                                //    transType = "UR",
                                //    transactionDate = Convert.ToDateTime(UrtRans.TRANSACTIONDATE),
                                //    brsReferenceNo = "",
                                //    identity = UrtRans.CustomerNo,
                                //    documentType = docType,
                                //    checkNo = UrtRans.DOCUMENTNO,
                                //    voucherType = UrtRans.VoucherType ?? "",
                                //    voucherNo = UrtRans.VOUCHERNO ?? "0",
                                //    amountInTransCurr = 0,
                                //    currencyRate = 0,
                                //    currencyCode = "",
                                //    amountInAccCurr = UrtRans.AMOUNT.ToString(),
                                //    bcdSequenceNo = "",
                                //    bankId = 0,
                                //    bankSlipNo = "0",
                                //    urReason = sBRSEntities.TBL_UNDERREMITANCEREASON.Find(UrtRans.SelectedReason.ID).REASON,
                                //    cashAccount = sBRSEntities.TBL_BANKMASTER.Find(UrtRans.BANKID).GLCODE,
                                //    invoiceSeries = "",
                                //    invoiceNo = "",
                                //    installmentId = "0",
                                //    newItem = "",
                                //    payTerm = "",
                                //    codeA = "0",
                                //    codeB = "",
                                //    text = "",
                                //    //userId = User.UserId(),
                                //    userId = "rukshand",
                                //    status = "Planned",
                                //    ifsPostedVouType = "0",
                                //    ifsPostedVouNo = "0",
                                //    ErrorMessage = "",
                                //};
                                urIfsModel = new UrIfsModel
                                {
                                    transactionsId = UrtRans.ReconcileGLId,
                                    company = "SSL",
                                    transType = "UR",
                                    transactionDate = DateTime.Now,
                                    brsReferenceNo = "",
                                    identity = UrtRans.CustomerNo,
                                    documentType = docType,
                                    checkNo = UrtRans.DOCUMENTNO,
                                    voucherType = UrtRans.VoucherType ?? "",
                                    voucherNo = UrtRans.VOUCHERNO ?? "0",
                                    amountInTransCurr = UrtRans.AMOUNT,
                                    currencyRate = 1,
                                    currencyCode = "LKR",
                                    amountInAccCurr = UrtRans.AMOUNT.ToString(),
                                    bcdSequenceNo = "",
                                    bankId = null,
                                    bankSlipNo = null,
                                    urReason = sBRSEntities.TBL_UNDERREMITANCEREASON.Find(UrtRans.SelectedReason.ID).REASON,
                                    cashAccount = sBRSEntities.TBL_BANKMASTER.Find(UrtRans.BANKID).GLCODE,
                                    invoiceSeries = "",
                                    invoiceNo = "",
                                    installmentId = null,
                                    newItem = "",
                                    payTerm = "",
                                    codeA = null,
                                    codeB = "",
                                    text = "",
                                    userId = User.UserId(),
                                    status = "Planned",
                                    ifsPostedVouType = "",
                                    ifsPostedVouNo = null,
                                    ErrorMessage = "",
                                };

                            }
                            apirecords = new ApiRequestrecords
                            {
                                Company = urIfsModel.company,
                                TransType = urIfsModel.transType,
                                TransactionDate = urIfsModel.transactionDate,
                                BrsReferenceNo = UrtRans.DOCUMENTNO ?? "0",
                                DocumentType = urIfsModel.documentType,
                                AmountInTransCurr = urIfsModel.amountInTransCurr,
                                CurrencyRate = urIfsModel.currencyRate,
                                CurrencyCode = urIfsModel.currencyCode,
                                AmountInAccCurr = UrtRans.AMOUNT,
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
                            Logger.LogWriter2("URAPICall", json1, "URAPIRequest", "UpdateURIfs");
                            using (var response2 = await httpClient.PostAsync(URUrl, data1).ConfigureAwait(false))

                            {
                                var responseContent = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);
                                JObject json = JObject.Parse(responseContent);

                                string status = json["status"]?.ToString();

                                if (status == "SUCCESS")

                                {

                                    string apiResponse1 = await response2.Content.ReadAsStringAsync();
                                    UrtRans.Success = true;
                                    await ApiHelper.UpdateApiRequest(transactionId, "Success", "Transaction Success!");
                                    Logger.LogWriter2("URAPICall", apiResponse1, "URAPIResponse", "UpdateURIfs");
                                }
                                else
                                {
                                    await ApiHelper.UpdateApiRequest(transactionId, "Failed", "Transaction Failed!");
                                    Logger.LogWriter2("URAPICall", response2.ToString(), "URAPIResponseFail", "UpdateURIfs");
                                }

                            }
                            //}


                        }
                    }


                }
                return UrtRans;
            }
            catch (Exception e)
            {
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", e, "TransactionMatchingController", "UpdateURIfs");
                UrtRans.Success = false;
                return UrtRans;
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
            public string amountInAccCurr { get; set; }
            public string bcdSequenceNo { get; set; }
            public int ? bankId { get; set; }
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