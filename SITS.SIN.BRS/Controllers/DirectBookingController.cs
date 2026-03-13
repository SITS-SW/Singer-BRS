using Microsoft.Extensions.Logging;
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

namespace SITS.SIN.BRS.Controllers
{
    public class DirectBookingController : Controller
    {

        DirectBookingCtrlLogic TnXBooking = new DirectBookingCtrlLogic();
        SBRSEntities sBRSEntities = new SBRSEntities();
        ApiRequestsAddHelper ApiHelper = new ApiRequestsAddHelper();

        // GET: DirectBooking
        //[AuthorizeUser(AccessLevel = "DirectBooking")]
        public ActionResult DirectBooking()
        {
            return View();
        }
        public JsonResult GetBankMasterList()
        {
            return Json(TnXBooking.GetBankMasterList(), JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetUnmatchTransactionDetails()
        //{
        //    var res = Json(TnXBooking.GetUnmatchTnxForTnxBooking(), JsonRequestBehavior.AllowGet);
        //    res.MaxJsonLength = Int32.MaxValue;
        //    return res;
        //}

        public JsonResult UpdateTnxBookingDetails(List<DirectBookingEntity> listTnxUnmatch)
        {
            return Json(TnXBooking.UpdateTransactionBooking(listTnxUnmatch, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }
        public JsonResult CheckSaveApproval(List<DirectBookingEntity> listTnxUnmatch)
        {
            return Json(TnXBooking.CheckSaveApproval(listTnxUnmatch, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult RemoveSelectedTrans(List<TBL_TRANSACTIONBOOKING> listTnxRemove)
        {
            return Json(TnXBooking.RemoveSelectedTrans(listTnxRemove, User.UserId(), User.Department()), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUnmatchTnxDetailsByBankID(int bankID, string DocumentNo, string fromDate, string toDate, decimal fromAmount, decimal toAmount, string AuthCode, int StatemntID)
        {

            var esr = Json(TnXBooking.GetUnmatchTnxForByBankID(bankID, DocumentNo, fromDate, toDate, fromAmount, toAmount, AuthCode, StatemntID), JsonRequestBehavior.AllowGet);
            esr.MaxJsonLength = Int32.MaxValue;
            return esr;
        }
        public JsonResult SerachExistingBooking(string DocumentNo)
        {
            var exstingList = Json(TnXBooking.SerachExistingBooking(DocumentNo, User.UserId()), JsonRequestBehavior.AllowGet);
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult SearchCustomerPayments(string CustomerID)
        {
            var exstingList = Json(TnXBooking.GetCustomerInvoiceData(CustomerID), JsonRequestBehavior.AllowGet);
          
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult SearchCustomerAdvances(string CustomerID)
        {
            var exstingList = Json(TnXBooking.SearchBooking(CustomerID), JsonRequestBehavior.AllowGet);
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult CustDirectCashPaymanets(string CustomerID)
        {
            var exstingList = Json(TnXBooking.SearchBooking(CustomerID), JsonRequestBehavior.AllowGet);
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult SearchSupplierPayments(string CustomerID)
        {
            var exstingList = Json(TnXBooking.GetSupplierInvoiceData(CustomerID), JsonRequestBehavior.AllowGet);
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult SearchSupplierAdvances(string CustomerID)
        {
            var exstingList = Json(TnXBooking.SearchBooking(CustomerID), JsonRequestBehavior.AllowGet);
            exstingList.MaxJsonLength = Int32.MaxValue;
            return exstingList;
        }
        public JsonResult SendIFS(List<Invoice> invoices, List<TransactionBooking> trans, int type, DateTime transDate, int bank, string cType = "LKR", int cRate = 1, string remarks = "")
        {

            var result = SendToIFSAsync(invoices, trans, type, transDate, bank, cType, cRate, remarks).ConfigureAwait(false).GetAwaiter().GetResult();
            if (result != "Error")
            {
                return Json("Success", JsonRequestBehavior.AllowGet);
            }
            else
            {

                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
        public async Task<string> SendToIFSAsync(List<Invoice> invoices, List<TransactionBooking> trans, int type, DateTime transDate, int bank, string cType = "LKR", int cRate = 1, string remarks = "")
        {
            var ResString = "";
            try
            {
                var paymentDate = trans.Max(x => x.TransactionDate);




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
                            Logger.LogWriter2("directBookingCall", "JWTOK", "JWTAUTH", "directBookingIfs");
                            string apiResponse = await response.Content.ReadAsStringAsync();

                            var repositories = JsonConvert.DeserializeObject<AuthDetailVm>(apiResponse);

                            jwt = repositories.token;
                            UrIfsModel urIfsModel = new UrIfsModel();
                            ApiRequestrecords apirecords = new ApiRequestrecords();

                            var docType = "";
                            if (type == 1)
                            {
                                docType = "Credit Card";
                            }
                            else if (type == 2)
                            {
                                docType = "CHECK";
                            }




                            var POINo = "";
                            var POINew = "";
                            var bankCode = sBRSEntities.TBL_BANKMASTER.Find(bank).BANKCODE;
                            var curMonth = DateTime.Now.Month;
                            var tabSerSeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == bankCode);
                            if (tabSerSeq != null)
                            {
                                if (tabSerSeq.CURMONTH == curMonth)
                                {

                                }
                                else
                                {
                                    tabSerSeq.CURMONTH = curMonth;
                                    tabSerSeq.SEQUENCE = 1;
                                }
                            }
                            else
                            {
                                var tBL_SERIALSEQUENCE = new TBL_SERIALSEQUENCE
                                {
                                    TYPE = "TB",
                                    PREFIX = bankCode,
                                    SEQUENCE = 1,
                                    CURMONTH = curMonth
                                };
                                sBRSEntities.TBL_SERIALSEQUENCE.Add(tBL_SERIALSEQUENCE);
                                sBRSEntities.SaveChanges();
                            }

                            var serialSeq = sBRSEntities.TBL_SERIALSEQUENCE.FirstOrDefault(x => x.PREFIX == bankCode);
                            var cashbookId = sBRSEntities.TBL_BANKMASTER.Find(bank).GLCODE;
                            var trDate = DateTime.Now;
                            POINo = bankCode + DateTime.Now.ToString("yy") + DateTime.Now.Month + serialSeq.SEQUENCE;
                            POINew = "";
                            serialSeq.SEQUENCE = serialSeq.SEQUENCE + 1;

                            foreach (var item in invoices)
                            {

                                int maxBS_ID = (int)sBRSEntities.TBL_TRANSACTIONBOOKING
                                .Max(x => x.ID);

                                if (item.TypeName == "CP" || item.TypeName == "SP")
                                {
                                    urIfsModel = new UrIfsModel
                                    {

                                        transactionsId = maxBS_ID,
                                        company = "SSL",
                                        transType = item.TypeName,
                                        transactionDate = Convert.ToDateTime(transDate),
                                        paymentDate = paymentDate,
                                        brsReferenceNo = POINo,
                                        identity = item.Identity,
                                        documentType = docType,
                                        checkNo = POINo,
                                        voucherType = "",
                                        voucherNo = null,
                                        amountInTransCurr = (decimal)(item.Booking_Amount * cRate),
                                        currencyRate = cRate,
                                        currencyCode = cType,
                                        amountInAccCurr = item.Booking_Amount,
                                        bcdSequenceNo = "",
                                        bankId = null,
                                        bankSlipNo = null,
                                        urReason = "",
                                        cashAccount = cashbookId,
                                        invoiceSeries = item.Invoice_Series,
                                        invoiceNo = item.Invoice_No,
                                        installmentId = "1",
                                        newItem = "",
                                        payTerm = "",
                                        codeA = null,
                                        codeB = "",
                                        codeC = "",
                                        text = item.Remarks,
                                        userId = User.UserId(),
                                        status = "Planned",
                                        ifsPostedVouType = "0",
                                        ifsPostedVouNo = "0",
                                        ErrorMessage = "",
                                    };
                                }
                                if (item.TypeName == "CA" || item.TypeName == "SA")
                                {
                                    var invoiceNo = "";
                                    if (item.TypeName == "SA" && item.Invoice_Series == "FSAB")
                                    {
                                        invoiceNo = item.Invoice_No;
                                    }
                                    else
                                    {
                                        invoiceNo = "";
                                    }
                                    urIfsModel = new UrIfsModel
                                    {

                                        transactionsId = maxBS_ID,
                                        company = "SSL",
                                        transType = (item.TypeName == "CA") ? "CP" : "SP",
                                        transactionDate = Convert.ToDateTime(transDate),
                                        paymentDate = paymentDate,
                                        brsReferenceNo = POINo,
                                        identity = item.Identity,
                                        documentType = docType,
                                        checkNo = POINo,
                                        voucherType = "",
                                        voucherNo = null,
                                        amountInTransCurr = (decimal)(item.Open_Amount * cRate),
                                        currencyRate = cRate,
                                        currencyCode = cType,
                                        amountInAccCurr = item.Open_Amount,
                                        bcdSequenceNo = "",
                                        bankId = null,
                                        bankSlipNo = null,
                                        urReason = "",
                                        cashAccount = cashbookId,
                                        invoiceSeries = item.Invoice_Series,
                                        invoiceNo = invoiceNo,
                                        installmentId = null,
                                        newItem = "TRUE",
                                        payTerm = item.Payterm,
                                        codeA = null,
                                        codeB = "",
                                        codeC = "",
                                        text = item.Remarks,
                                        userId = User.UserId(),
                                        status = "Planned",
                                        ifsPostedVouType = "0",
                                        ifsPostedVouNo = "0",
                                        ErrorMessage = "",
                                    };
                                }
                                if (item.TypeName == "CD" || item.TypeName == "SD")
                                {


                                    urIfsModel = new UrIfsModel
                                    {

                                        transactionsId = maxBS_ID,
                                        company = "SSL",
                                        transType = "DC",
                                        transactionDate = Convert.ToDateTime(transDate),
                                        paymentDate = paymentDate,
                                        brsReferenceNo = POINo,
                                        identity = "",
                                        documentType = docType,
                                        checkNo = "",
                                        voucherType = "",
                                        voucherNo = null,
                                        amountInTransCurr = (decimal)(item.Open_Amount * cRate),
                                        currencyRate = cRate,
                                        currencyCode = cType,
                                        amountInAccCurr = item.Open_Amount,
                                        bcdSequenceNo = "",
                                        bankId =  null,
                                        bankSlipNo = null,
                                        urReason = "",
                                        cashAccount = cashbookId,
                                        invoiceSeries = "",
                                        invoiceNo = "",
                                        installmentId = null,
                                        newItem = "",
                                        payTerm = "",
                                        codeA = (item.Code_A.ToString() == "") ? null : item.Code_A.ToString(),
                                        codeB = (item.Code_B == "") ? "" : item.Code_B,
                                        codeC = (item.Code_C == "") ? "" : item.Code_C,
                                        text = item.Remarks,
                                        userId = User.UserId(),
                                        status = "Planned",
                                        ifsPostedVouType = "0",
                                        ifsPostedVouNo = "0",
                                        ErrorMessage = "",

                                    };
                                }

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
                                    AmountInAccCurr = item.Open_Amount,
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
                                Logger.LogWriter2("directBookingCall", json1, "directBookingRequest", "directBookingIfs");
                                using (var response2 = await httpClient.PostAsync(URUrl, data1).ConfigureAwait(false))

                                {
                                    var responseContent = await response2.Content.ReadAsStringAsync().ConfigureAwait(false);
                                    JObject json = JObject.Parse(responseContent);

                                    string status = json["status"]?.ToString();


                                    if (status == "SUCCESS")
                                    {

                                        string apiResponse1 = await response2.Content.ReadAsStringAsync();
                                        await ApiHelper.UpdateApiRequest(transactionId, "Success", "Transaction Success!");
                                        await ApiHelper.AddBookingBalance(item,bank, User.UserId(), User.Department());
                                        
                                        Logger.LogWriter2("directBookingCall", apiResponse1, "directBookingResponse", "directBookingIfs");
                                    }
                                    else
                                    {
                                        await ApiHelper.UpdateApiRequest(transactionId, "Failed", "Transaction Failed!");
                                        Logger.LogWriter2("directBookingCall", response2.ToString(), "directBookingResponseFail", "directBookingIfs");
                                        ResString = "Error";
                                        return ResString;
                                    }

                                }
                                //}

                            }
                            using (var transaction = sBRSEntities.Database.BeginTransaction())
                            {

                                foreach (var item in trans)
                                {
                                    var reconcileDetail = new TBL_BSUPLOADDETAIL();
                                    var reconcileCrediCardDetail = new TBL_MSUPLOADDETAIL();
                                    var DrCrAmount = 0.0m;
                                    if (item.Dr_Cr_Type == 1)
                                    {
                                        DrCrAmount = Convert.ToDecimal(item.CreditAmount);
                                    }
                                    else
                                    {
                                        DrCrAmount = Convert.ToDecimal(item.DebitAmount);
                                    }

                                    var TnxBookedList = new TBL_TRANSACTIONBOOKING
                                    {
                                        BANKID = item.BankID,
                                        TRANSACTIONDATE = Convert.ToDateTime(item.TransactionDate),
                                        DOCUMENTNO = item.DocumentNo,
                                        REMARK = item.Remarks,
                                        AMOUNT = DrCrAmount,
                                        NOTE = item.Comment,
                                        POINO = POINo,
                                        STATUS = 100,
                                        ISACTIVE = 1,
                                        CREATEDBY = User.UserId(),
                                        CREATEDDATETIME = DateTime.Now,
                                        CREATEDLOCATION = User.Department(),
                                        MODIFIEDBY = User.UserId(),
                                        MODIFIEDDATETIME = DateTime.Now,
                                        MODIFIEDLOCATION = User.Department(),
                                        DR_CR_TYPE = item.Dr_Cr_Type,
                                        STATEMENTID = (item.BS_CC_Type == 1) ? item.BS_ID : item.CC_ID,
                                        STATEMENTTYPE = (item.BS_CC_Type == 1) ? "BS" : "CC"
                                        


                                    };
                                    ResString = POINo;
                                    sBRSEntities.TBL_TRANSACTIONBOOKING.Add(TnxBookedList);
                                    if (item.BS_CC_Type == 1)
                                    {
                                        reconcileDetail = sBRSEntities.TBL_BSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.BS_ID); //&& x.POSTDATE == item.PostDate

                                        reconcileDetail.STATUS = 100;
                                        reconcileDetail.MODIFIEDBY = User.UserId();
                                        reconcileDetail.MODIFIEDDATETIME = DateTime.Now;
                                        reconcileDetail.MODIFIEDLOCATION = User.Department();




                                    }
                                    else
                                    {
                                        reconcileCrediCardDetail = sBRSEntities.TBL_MSUPLOADDETAIL.FirstOrDefault(x => x.ID == item.CC_ID); //&& x.POSTDATE == item.PostDate

                                        reconcileCrediCardDetail.STATUS = 100;
                                        reconcileCrediCardDetail.MODIFIEDBY = User.UserId();
                                        reconcileCrediCardDetail.MODIFIEDDATETIME = DateTime.Now;
                                        reconcileCrediCardDetail.MODIFIEDLOCATION = User.Department();
                                    }


                                }
                                sBRSEntities.SaveChanges();
                                transaction.Commit();

                            }
                        }
                    }


                }
                
                return ResString;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.Controllers", e, "DirectBookingController", "DirectBookingIfs");
                ResString = "Error";
                return ResString;
            }
        }


        public struct TransactionBooking
        {
            public int BS_CC_Type { get; set; }
            public int BS_ID { get; set; }
            public int BankID { get; set; }
            public int CC_ID { get; set; }
            public string Comment { get; set; }
            public decimal CreditAmount { get; set; }
            public decimal DebitAmount { get; set; }
            public string DocumentNo { get; set; }
            public int Dr_Cr_Type { get; set; }
            public bool IsPopSelected { get; set; }
            public bool IsSelected { get; set; }
            public string POINumber { get; set; }
            public DateTime PostDate { get; set; }
            public string Remarks { get; set; }
            public string TransactionDateDisplay { get; set; }
            public DateTime TransactionDate { get; set; }
        }

        public struct Invoice
        {
            public string Identity { get; set; }
            public int Installment_ID { get; set; }
            public DateTime Invoice_Date { get; set; }
            public string Invoice_No { get; set; }
            public string Invoice_Series { get; set; }
            public string Code { get; set; }
            public int? Code_A { get; set; }
            public string Code_B { get; set; }
            public string Code_C { get; set; }
            public string Payterm { get; set; }
            public bool IsPaymentSelected { get; set; }
            public bool IsSelectedAll { get; set; }
            public decimal Open_Amount { get; set; }
            public decimal Booking_Amount { get; set; }
            public string SiteID { get; set; }
            public int Type { get; set; }
            public string Remarks { get; set; }
            public string TypeName { get; set; }

        }
        struct AuthDetailVm
        {
            public string status { get; set; }
            public string message { get; set; }
            public string token { get; set; }
            public string expiresIn { get; set; }
        }
        struct UrIfsModel
        {
            public int transactionsId { get; set; }
            public string company { get; set; }
            public string transType { get; set; }
            public DateTime transactionDate { get; set; }

            public DateTime paymentDate { get; set; }

            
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
            public int? bankId { get; set; }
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

    }
}