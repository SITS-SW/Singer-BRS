using Newtonsoft.Json;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Models;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class Dashboard
    {
        enum Status
        {
            //***********************************************//
            None,
            //DNR
            NFRBS = 5,
            NFCHQ = 25,
            NFWU = 45,
            NFCC = 60,

           //*************************************************//
            //matched - auto
            //Bank slip
            MBSP1 = 10,
            MBSP2 = 15,
            MBSP3 = 410,
            MBSP4 = 415,
            //western union
            MWUP1 = 50,
            //cheque
            MCHQP1 = 30,
            MCHQP2 = 35,
            //credit card        
            MCCP2 = 70,
            MCCP1 = 65,
            MCCP3 = 75,
            MCCP4 = 165,
            MCCP5 = 170,
            MCCP6 = 175,

            MOMBS = 20,
            MOMCH = 40,
            MOMWU = 55,
            MOMCC = 80,
            MWUP2 = 85,

            //************************************//
            //matched-manual
            //tresuary
            TRSMNM = 130,
            TRSMFZ = 105,
            //finance
            FINMNM = 140,
            FINMFZ = 115,
            //bank slip
            BSMMP1 = 205,
            BSMMP2 = 210,
            BSMMP3 = 420,
            BSMMP4 = 425,
            //credit card
            CCMMP1 = 220,
            CCMMP2 = 225,
            CCMMP3 = 230,
            CCMMP4 = 235,
            CCMMP5 = 240,
            CCMMP6 = 245,
            //wu
            WUMMP1 = 260,
            WUMMP2 = 265,

            //cheque
            CHMMP1 = 270,
            CHMMP2 = 275,

            CHMMPOI = 280,
            MMBSPOI = 380,
            MMWUPOI = 385,
            MMCCPOI = 390,

            TFM = 510,



            //*******************************************//
            //Transation Booking
            MTBPOI = 150,
            MTBCCPOI = 360,
            MTBWUPOI = 355,
            MTBCHPOI = 350,

            //booking unmatch
            TNXBK = 100,
            TRSMNUMCH = 305,
            TRSMNUMWU = 310,
            TRSMNUMCC = 315,
            TRSMNUMPOI = 320,

            //Freeze
            TRSUMFZ = 110,
            FINUMFZ = 120,
            TRSNFFZ = 125,

            //Under remitance
            URT = 295,
            //Tresuary attended
            MMTA = 290,

            //set-offs
            URSOFF = 400,
            CBSOFFD = 450,
            CBSOFFC = 475,
            BSSOFF = 500,

            //**********************************************************Finance***********************************************
            //manual match
            FFM = 625,
            FMMBSP1 = 640,
            FMMBSP2 = 645,
            FMMBSP3 = 650,
            FMMBSP4 = 655,
            FMMCCP1 = 660,
            FMMCCP2 = 665,
            FMMCCP3 = 670,
            FMMCCP4 = 675,
            FMMCCP5 = 680,
            FMMCCP6 = 685,
            FMMCHP1 = 690,
            FMMCHP2 = 695,
            FMMWUP1 = 700,
            FMMWUP2 = 705,
            FMMBSPOI = 710,
            FMMCCPOI = 715,
            FMMCHPOI = 720,
            FMMWUPOI = 725,

            //manual un-match
            FMUMBS = 600,
            FMUMCH = 605,
            FMUMPOI = 610,
            FMUMWU = 615,
            FMUMCC = 620,
            FFUM = 630,

            FATTEND = 790,
            FURT = 795,

            MTMM = 2000,
            EM = 2005

        };
        SBRSEntities entities = new SBRSEntities();

        public IQueryable<object> LastBankStatementUpdateLogic()
        {
            IQueryable<object> result = null;

            try
            {
               


                result = entities.TBL_BSUPLOADDETAIL.Join(entities.TBL_BANKMASTER, x => x.BANKMASTERID, y => y.ID, (x, y) =>
                new
                {
                    Id = x.ID,
                    BankId = x.BANKMASTERID,
                    Bank = y.NAME,
                    UploadDate = x.TRANSACTIONDATE,
                    Amount = x.RUNNINGBALANCE
                })
                .ToArray()
                .GroupBy(x => new { BankId = x.BankId })
                .Select(g => new
                {
                    Bank = g.OrderByDescending(x => x.UploadDate).First()
                })
                .AsQueryable();


                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "LastBankStatementUpdateLogic");
                return result;
            }
        }

        public IQueryable<object> LastMerchStatementUpdateLogic()
        {
            IQueryable<object> result = null;

            try
            {

                result =
    (from x in entities.TBL_MSUPLOADDETAIL
     join y in entities.TBL_BANKMASTER on x.BANKMASTERID equals y.ID
     group new { x, y } by new { x.BANKMASTERID, y.NAME } into g
     let latestPostDate = g.Max(z => z.x.POSTDATE)
     let latestId = g.Where(z => z.x.POSTDATE == latestPostDate).Max(z => z.x.ID)
     select new
     {
         Id = g.Where(z => z.x.POSTDATE == latestPostDate && z.x.ID == latestId).Select(z => z.x.ID).FirstOrDefault(),
         BankId = g.Key.BANKMASTERID,
         Bank = g.Key.NAME,
         PostDate = latestPostDate,
         Amount = g.Sum(z => (decimal?)z.x.GROSSAMOUNT) ?? 0
     }).AsQueryable();

                //result = entities.TBL_MSUPLOAD_SUMMERY.Join(entities.TBL_BANKMASTER, x => x.BANK_ID, y => y.ID, (x, y) =>
                //new
                //{
                //    Id = x.ID,
                //    BankId = x.BANK_ID,
                //    Bank = y.NAME,
                //    PostDate = x.UPLOAD_DATE,
                //    Amount = x.AMOUNT

                //})
                //.ToArray()
                //.GroupBy(x => new { BankId = x.BankId })
                //.Select(g => new
                //{
                //    Bank = g.OrderByDescending(x => x.Id).First()
                //})
                //.AsQueryable();


                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "LastMerchStatementUpdateLogic");
                return result;
            }
        }

        public IQueryable<object> ModeWiseTranDetailsLogic(DateTime? from, DateTime? to)
        {
            IQueryable<object> result = null;

            try
            {

                if (from == null || to == null)
                {
                    int year = DateTime.Now.Year;
                    int month = DateTime.Now.Month;

                    if (month < 4)
                    {
                        from = new DateTime((year - 1), 4, 1);

                    }
                    else
                    {
                        from = new DateTime(year, 4, 1);

                    }
                    to = DateTime.Now;


                }

                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_PAYMENTMODE, x => x.TRANSACTIONPAYMENTMODE, y => y.ID, (x, y) =>
                new
                {
                    PaymentModeId = x.TRANSACTIONPAYMENTMODE,
                    PaymentMode = y.NAME,
                    TransactionDate = x.TRANSACTIONDATE,
                    IsActive = x.ISACTIVE,
                    Amount = x.AMOUNT


                })
                .Where(x => x.IsActive == 1 && x.TransactionDate >= from && x.TransactionDate <= to)
                .GroupBy(x => new { PaymentModeId = x.PaymentModeId })
                .Select(g => new { PaymentMode = g.FirstOrDefault().PaymentMode , Count = g.Count(), Amount = g.Sum(x => x.Amount) })
                .Take(100)
                .AsQueryable();


                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "ModeWiseTranDetailsLogic");
                return result;
            }
        }

        public IQueryable<object> ModeWiseUnreconciledTranLogic(DateTime? from, DateTime? to)
        {
            IQueryable<object> result = null;

            try
            {

                if (from == null || to == null)
                {
                    int year = DateTime.Now.Year;
                    int month = DateTime.Now.Month;

                    if (month < 4)
                    {
                        from = new DateTime((year - 1), 4, 1);

                    }
                    else
                    {
                        from = new DateTime(year , 4, 1);

                    }
                    to = DateTime.Now;
                }

                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_PAYMENTMODE, x => x.TRANSACTIONPAYMENTMODE, y => y.ID, (x, y) =>
                new
                {
                    PaymentModeId = x.TRANSACTIONPAYMENTMODE,
                    PaymentMode = y.NAME,
                    TransactionDate = x.TRANSACTIONDATE,
                    Status = x.STATUS,
                    IsActive = x.ISACTIVE,
                    Amount = x.AMOUNT


                })
                .Where(x => x.IsActive == 1 && x.TransactionDate >= from && x.TransactionDate <= to && 
                //Tresury
                (x.Status == (decimal)Status.NFRBS || x.Status == (decimal)Status.NFCHQ || 
                x.Status == (decimal)Status.NFWU || x.Status == (decimal)Status.NFCC || 
                x.Status == (decimal)Status.MMTA || x.Status == (decimal)Status.URT || 
                x.Status == (decimal)Status.TNXBK || x.Status == (decimal)Status.TRSMNUMCH || 
                x.Status == (decimal)Status.TRSMNUMWU || x.Status == (decimal)Status.TRSMNUMPOI || 
                x.Status == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.Status == (decimal)Status.FMUMBS || x.Status == (decimal)Status.FMUMCH || 
                x.Status == (decimal)Status.FMUMPOI || x.Status == (decimal)Status.FMUMWU || 
                x.Status == (decimal)Status.FFUM || x.Status == (decimal)Status.FATTEND ||
                x.Status == (decimal)Status.FURT
                ))
                .GroupBy(x => new { PaymentModeId = x.PaymentModeId })
                .Select(g => new { PaymentMode = g.FirstOrDefault().PaymentMode , Count = g.Count(), Amount = g.Sum(x => x.Amount) })
                .AsQueryable();

                return result;
            }catch(Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "ModeWiseUnreconciledTranLogic");
                return result;
            }
        }

        public DashboardAgingModel TransactionAgingLogic()
        {
            DashboardAgingModel result = new DashboardAgingModel();
            try
            {
                                                                 
                    DateTime today = DateTime.Now;
                    DateTime pDay1 = today.AddMonths(-3);
                    DateTime pDay2 = today.AddMonths(-6);
                    DateTime pDay3 = today.AddMonths(-12);

                    var ThreeMonthBsCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count( x => x.TRANSACTIONPAYMENTMODE == 3);
                    var ThreeMonthBsAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && x.TRANSACTIONPAYMENTMODE == 3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var SixMonthBsCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 3);
                    var SixMonthBsAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && x.TRANSACTIONPAYMENTMODE == 3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var TwelveMonthBsCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 3);
                    var TwelveMonthBsAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && x.TRANSACTIONPAYMENTMODE == 3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var Over1YearBsCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 3);
                    var Over1YearBsAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && x.TRANSACTIONPAYMENTMODE == 3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var ThreeMonthCCCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 1);
                    var ThreeMonthCCAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 0 ||x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var SixMonthCCCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 1);
                    var SixMonthCCAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var TwelveMonthCCCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 1);
                    var TwelveMonthCCAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var Over1YearCCCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 1);
                    var Over1YearCCAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && x.TRANSACTIONPAYMENTMODE == 1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    //custom > Credit > 0-3
                    var ThreeMonthCHCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT > 0);
                    var ThreeMonthCHAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT > 0).Sum(x => x.AMOUNT);

                    //support > debit > 
                    var ThreeMonthCHCount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT < 0);
                    var ThreeMonthCHAmount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT < 0).Sum(x => x.AMOUNT);

                    //custom > Credit > 3-6
                    var SixMonthCHCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT > 0);
                    var SixMonthCHAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT >0).Sum(x => x.AMOUNT);

                    //custom > Debit
                    var SixMonthCHCount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT < 0);
                    var SixMonthCHAmount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT < 0).Sum(x => x.AMOUNT);

                    //custom > Credit > 6-12
                    var TwelveMonthCHCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT > 0);
                    var TwelveMonthCHAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT >0).Sum(x => x.AMOUNT);

                    //custom > Debit
                    var TwelveMonthCHCount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT < 0);
                    var TwelveMonthCHAmount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT < 0).Sum(x => x.AMOUNT);

                    //custom > Credit > over 1 year
                    var Over1YearCHCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT > 0);
                    var Over1YearCHAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT >0).Sum(x => x.AMOUNT);

                    //custom > Debit
                    var Over1YearCHCount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 2 && x.AMOUNT < 0);
                    var Over1YearCHAmount_Debit = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && x.TRANSACTIONPAYMENTMODE == 2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT < 0).Sum(x => x.AMOUNT);

                    var ThreeMonthWUCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 4);
                    var ThreeMonthWUAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay1 && x.TRANSACTIONDATE <= today && x.TRANSACTIONPAYMENTMODE == 4 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var SixMonthWUCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 4);
                    var SixMonthWUAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay2 && x.TRANSACTIONDATE <= pDay1 && x.TRANSACTIONPAYMENTMODE == 4 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var TwelveMonthWUCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 4);
                    var TwelveMonthWUAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay3 && x.TRANSACTIONDATE <= pDay2 && x.TRANSACTIONPAYMENTMODE == 4 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                    var Over1YearWUCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Count(x => x.TRANSACTIONPAYMENTMODE == 4);
                    var Over1YearWUAmount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE < pDay3 && x.TRANSACTIONPAYMENTMODE == 4 && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                     x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                     x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);

                result = new DashboardAgingModel {

                        THREEMONTHBSCOUNT = ThreeMonthBsCount,
                        THREEMONTHBSAMOUNT = ThreeMonthBsAmount,

                        SIXMONTHBSCOUNT = SixMonthBsCount,
                        SIXMONTHBSAMOUNT = SixMonthBsAmount,

                        TWELVEMONTHBSCOUNT = TwelveMonthBsCount,
                        TWELVEMONTHBSAMOUNT = TwelveMonthBsAmount,

                        OVER1YEARBSCOUNT = Over1YearBsCount,
                        OVER1YEARBSAMOUNT = Over1YearBsAmount,

                        THREEMONTHCCCOUNT = ThreeMonthCCCount,
                        THREEMONTHCCAMOUNT = ThreeMonthCCAmount,

                        SIXMONTHCCCOUNT = SixMonthCCCount,
                        SIXMONTHCCAMOUNT = SixMonthCCAmount,

                        TWELVEMONTHCCCOUNT = TwelveMonthCCCount,
                        TWELVEMONTHCCAMOUNT = TwelveMonthCCAmount,

                        OVER1YEARCCCOUNT = Over1YearCCCount,
                        OVER1YEARCCAMOUNT = Over1YearCCAmount,

                        THREEMONTHCHCOUNT = ThreeMonthCHCount,
                        THREEMONTHCHAMOUNT = ThreeMonthCHAmount,

                        THREEMONTHCHCOUNT_DEBIT = ThreeMonthCHCount_Debit,
                        THREEMONTHCHAMOUNT_DEBIT = ThreeMonthCHAmount_Debit,

                        SIXMONTHCHCOUNT = SixMonthCHCount,
                        SIXMONTHCHAMOUNT = SixMonthCHAmount,

                        SIXMONTHCHCOUNT_DEBIT = SixMonthCHCount_Debit,
                        SIXMONTHCHAMOUNT_DEBIT = SixMonthCHAmount_Debit,

                        TWELVEMONTHCHCOUNT = TwelveMonthCHCount,
                        TWELVEMONTHCHAMOUNT = TwelveMonthCHAmount,

                        TWELVEMONTHCHCOUNT_DEBIT = TwelveMonthCHCount_Debit,
                        TWELVEMONTHCHAMOUNT_DEBIT = TwelveMonthCHAmount_Debit,

                        OVER1YEARCHCOUNT = Over1YearCHCount,
                        OVER1YEARCHAMOUNT = Over1YearCHAmount,

                        OVER1YEARCHCOUNT_DEBIT = Over1YearCHCount_Debit,
                        OVER1YEARCHAMOUNT_DEBIT = Over1YearCHAmount_Debit,

                        THREEMONTHWUCOUNT = ThreeMonthWUCount,
                        THREEMONTHWUAMOUNT = ThreeMonthWUAmount,

                        SIXMONTHWUCOUNT = SixMonthWUCount,
                        SIXMONTHWUAMOUNT = SixMonthWUAmount,

                        TWELVEMONTHWUCOUNT = TwelveMonthWUCount,
                        TWELVEMONTHWUAMOUNT = TwelveMonthWUAmount,

                        OVER1YEARWUCOUNT = Over1YearWUCount,
                        OVER1YEARWUAMOUNT = Over1YearWUAmount



                };
                
                    return result;
                
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "TransactionAgingLogic");
                return result;
            }
        }

        public DashboardDnrDnrCCModel DNRDNRCCLogic()
        {
            DashboardDnrDnrCCModel result = new DashboardDnrDnrCCModel();

            try
            {
                
                    DateTime today = DateTime.Now;
                    DateTime pDay = today.AddMonths(-2);


                var DNRCount = entities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= pDay && x.DOCUMENT_TYPE != "CREDIT CARD").Count(x => (x.STATUS == 0 || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (Decimal)Status.NFCHQ || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                                x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                                x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT > 0);//DNR - Deposit Not Realized
                var DNRCCCount = entities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= pDay && x.DOCUMENT_TYPE == "CREDIT CARD").Count(x => (x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC ||  x.STATUS == (decimal)Status.FMUMPOI ||
                                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                                x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT > 0);
                var CNPCount = entities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= pDay).Count(x => (x.STATUS == 0 || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FMUMPOI ||
                                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                                x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT < 0);
                var UPCount = entities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE <= pDay).Count(x => x.DR_CR_TYPE == 2);
                var URCount = entities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE <= pDay).Count(x => x.DR_CR_TYPE == 1);
                var URCCCount = entities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE <= pDay).Count();

                var DNRAmount = entities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= pDay && x.DOCUMENT_TYPE != "CREDIT CARD" && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFWU || x.STATUS == (Decimal)Status.NFCHQ || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                                x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                                x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)).Sum(x => x.AMOUNT);//DNR - Deposit Not Realized
                var DNRCCAmount = entities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= pDay && x.DOCUMENT_TYPE == "CREDIT CARD" && ((x.STATUS == 0 || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMPOI ||
                                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                                x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI)) && x.AMOUNT > 0).Sum(x => x.AMOUNT);
                var CNPAmount = entities.TBL_CASHBOOK_DETAILS.Where(x => x.TRANSACTION_DATE <= pDay && (x.STATUS == 0 || x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT || x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FMUMPOI ||
                                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                                x.STATUS == (decimal)Status.FURT || x.STATUS == (decimal)Status.TRSMNUMCH || x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMCC || x.STATUS == (decimal)Status.TRSMNUMPOI) && x.AMOUNT < 0).Sum(x => x.AMOUNT);
                var UPAmount = entities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE <= pDay && x.DR_CR_TYPE == 2).Sum(x => x.DEBITAMOUNT);
                var URAmount = entities.TBL_BSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE <= pDay && x.DR_CR_TYPE == 1).Sum(x => x.CREDITAMOUNT);
                var URCCAmount = entities.TBL_MSUPLOADDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE <= pDay).Sum(x => x.NETAMOUNT);


                result = new DashboardDnrDnrCCModel              
                {
                    DNRCOUNT = DNRCount,
                    DNRCCCOUNT = DNRCCCount,
                    UPCOUNT = UPCount,
                    CNPCOUNT = CNPCount,
                    URCOUNT = URCount,
                    URCCCOUNT = URCCCount,

                    DNRAmount = DNRAmount,
                    DNRCCAmount = DNRCCAmount,
                    CNPAmount = CNPAmount,
                    UPAmount = UPAmount,
                    URAmount = URAmount,
                    URCCAmount = URCCAmount
                };
                                          
                return result;

                
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "DNRDNRCCLogic");
                return result;
            }
        }

        public IQueryable<object> NoOfTransMatchedLogic()
        {
            IQueryable<object> result = null;

            try
            {
            
                int year = DateTime.Now.Year;
                int month = DateTime.Now.Month;
                DateTime pDay = new DateTime();
                if (month < 4)
                {
                     pDay = new DateTime((year - 1), 4, 1);

                }
                else
                {
                     pDay = new DateTime(year , 4, 1);

                }
                DateTime today = DateTime.Now;

                var TreasuryManualCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay && x.TRANSACTIONDATE <= today).Count(x => 
                x.STATUS == (decimal)Status.TRSMNM || x.STATUS == (decimal)Status.TRSMFZ || x.STATUS == (decimal)Status.BSMMP1 ||
                x.STATUS == (decimal)Status.BSMMP2 || x.STATUS == (decimal)Status.CCMMP1 || x.STATUS == (decimal)Status.CCMMP3 ||
                x.STATUS == (decimal)Status.CCMMP4 || x.STATUS == (decimal)Status.CCMMP5 || x.STATUS == (decimal)Status.CCMMP6 ||
                x.STATUS == (decimal)Status.WUMMP1 || x.STATUS == (decimal)Status.CHMMP1 || x.STATUS == (decimal)Status.CHMMP2 ||
                x.STATUS == (decimal)Status.CHMMPOI || x.STATUS == (decimal)Status.MMBSPOI || x.STATUS == (decimal)Status.MMWUPOI ||
                x.STATUS == (decimal)Status.MMCCPOI || x.STATUS == (decimal)Status.BSMMP3 || x.STATUS == (decimal)Status.BSMMP4 ||
                x.STATUS == (decimal)Status.WUMMP2 || x.STATUS == (decimal)Status.TFM);

                var FinanceManualCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay && x.TRANSACTIONDATE <= today).Count(x => 
                x.STATUS == (decimal)Status.FINMNM || x.STATUS == (decimal)Status.FFM || x.STATUS == (decimal)Status.FMMBSP1 ||
                x.STATUS == (decimal)Status.FMMBSP2 || x.STATUS == (decimal)Status.FMMBSP3 || x.STATUS == (decimal)Status.FMMBSP4 ||
                x.STATUS == (decimal)Status.FMMCCP1 || x.STATUS == (decimal)Status.FMMCCP2 || x.STATUS == (decimal)Status.FMMCCP3 ||
                x.STATUS == (decimal)Status.FMMCCP4 || x.STATUS == (decimal)Status.FMMCCP5 || x.STATUS == (decimal)Status.FMMCCP6 ||
                x.STATUS == (decimal)Status.FMMCHP1 || x.STATUS == (decimal)Status.FMMCHP2 || x.STATUS == (decimal)Status.FMMWUP1 ||
                x.STATUS == (decimal)Status.FMMWUP2 || x.STATUS == (decimal)Status.FMMBSPOI || x.STATUS == (decimal)Status.FMMCCPOI ||
                x.STATUS == (decimal)Status.FMMCHPOI || x.STATUS == (decimal)Status.FMMWUPOI || x.STATUS == (decimal)Status.MTMM ||
                x.STATUS == (decimal)Status.EM);


                var AutoCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay && x.TRANSACTIONDATE <= today).Count(x => 
                x.STATUS == (decimal)Status.MBSP1 || x.STATUS == (decimal)Status.MBSP2 || x.STATUS == (decimal)Status.MBSP3 ||
                x.STATUS == (decimal)Status.MBSP4 || x.STATUS == (decimal)Status.MWUP1 || 
                x.STATUS == (decimal)Status.MCHQP1 || x.STATUS == (decimal)Status.MCHQP2 || x.STATUS == (decimal)Status.MCCP2 || 
                x.STATUS == (decimal)Status.MCCP1 || x.STATUS == (decimal)Status.MCCP3 || x.STATUS == (decimal)Status.MCCP4 ||
                x.STATUS == (decimal)Status.MCCP5 || x.STATUS == (decimal)Status.MCCP6 || x.STATUS == (decimal)Status.MOMBS ||
                x.STATUS == (decimal)Status.MOMCC || x.STATUS == (decimal)Status.MOMCH || x.STATUS == (decimal)Status.MOMWU ||
                x.STATUS == (decimal)Status.MWUP2);

                var NotMatchCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= pDay && x.TRANSACTIONDATE <= today).Count(x =>
                x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA ||
                x.STATUS == (decimal)Status.URT || 
                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FFUM ||
                x.STATUS == (decimal)Status.FATTEND 
                );

                result = entities.TBL_RECONCILEGLDETAIL.Select(x =>
                new
                {
                    TREASURYMANUALCOUNT = TreasuryManualCount,
                    FINANCEMANUALCOUNT = FinanceManualCount,
                    AUTOCOUNT = AutoCount,
                    NOTMATCHCOUNT = NotMatchCount

                })
                .Take(1)
                .AsQueryable();

                return result;


            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "NoOfTransMatchedLogic");
                return result;
            }
        }
        public IQueryable<object> NoOfTransMatchedLogic1()
        {
            IQueryable<object> result = null;

            try
            {
                var today1 = DateTime.Today;
                var month1 = new DateTime(today1.Year, today1.Month, 1);
                var first = month1.AddMonths(-1);
                var last = month1.AddDays(-1);
                int year = DateTime.Now.Year;
                int month = DateTime.Now.Month;
                DateTime pDay = new DateTime();
                if (month < 4)
                {
                    pDay = new DateTime((year - 1), 4, 1);

                }
                else
                {
                    pDay = new DateTime(year, 4, 1);

                }
                DateTime today = DateTime.Now;

                var TreasuryManualCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= first && x.TRANSACTIONDATE <= today).Count(x =>
                x.STATUS == (decimal)Status.TRSMNM || x.STATUS == (decimal)Status.TRSMFZ || x.STATUS == (decimal)Status.BSMMP1 ||
                x.STATUS == (decimal)Status.BSMMP2 || x.STATUS == (decimal)Status.CCMMP1 || x.STATUS == (decimal)Status.CCMMP3 ||
                x.STATUS == (decimal)Status.CCMMP4 || x.STATUS == (decimal)Status.CCMMP5 || x.STATUS == (decimal)Status.CCMMP6 ||
                x.STATUS == (decimal)Status.WUMMP1 || x.STATUS == (decimal)Status.CHMMP1 || x.STATUS == (decimal)Status.CHMMP2 ||
                x.STATUS == (decimal)Status.CHMMPOI || x.STATUS == (decimal)Status.MMBSPOI || x.STATUS == (decimal)Status.MMWUPOI ||
                x.STATUS == (decimal)Status.MMCCPOI || x.STATUS == (decimal)Status.BSMMP3 || x.STATUS == (decimal)Status.BSMMP4 ||
                x.STATUS == (decimal)Status.WUMMP2 || x.STATUS == (decimal)Status.TFM);

                var FinanceManualCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= first && x.TRANSACTIONDATE <= today).Count(x =>
                x.STATUS == (decimal)Status.FINMNM || x.STATUS == (decimal)Status.FFM || x.STATUS == (decimal)Status.FMMBSP1 ||
                x.STATUS == (decimal)Status.FMMBSP2 || x.STATUS == (decimal)Status.FMMBSP3 || x.STATUS == (decimal)Status.FMMBSP4 ||
                x.STATUS == (decimal)Status.FMMCCP1 || x.STATUS == (decimal)Status.FMMCCP2 || x.STATUS == (decimal)Status.FMMCCP3 ||
                x.STATUS == (decimal)Status.FMMCCP4 || x.STATUS == (decimal)Status.FMMCCP5 || x.STATUS == (decimal)Status.FMMCCP6 ||
                x.STATUS == (decimal)Status.FMMCHP1 || x.STATUS == (decimal)Status.FMMCHP2 || x.STATUS == (decimal)Status.FMMWUP1 ||
                x.STATUS == (decimal)Status.FMMWUP2 || x.STATUS == (decimal)Status.FMMBSPOI || x.STATUS == (decimal)Status.FMMCCPOI ||
                x.STATUS == (decimal)Status.FMMCHPOI || x.STATUS == (decimal)Status.FMMWUPOI || x.STATUS == (decimal)Status.MTMM ||
                x.STATUS == (decimal)Status.EM);


                var AutoCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= first && x.TRANSACTIONDATE <= today).Count(x =>
                x.STATUS == (decimal)Status.MBSP1 || x.STATUS == (decimal)Status.MBSP2 || x.STATUS == (decimal)Status.MBSP3 ||
                x.STATUS == (decimal)Status.MBSP4 || x.STATUS == (decimal)Status.MWUP1 ||
                x.STATUS == (decimal)Status.MCHQP1 || x.STATUS == (decimal)Status.MCHQP2 || x.STATUS == (decimal)Status.MCCP2 ||
                x.STATUS == (decimal)Status.MCCP1 || x.STATUS == (decimal)Status.MCCP3 || x.STATUS == (decimal)Status.MCCP4 ||
                x.STATUS == (decimal)Status.MCCP5 || x.STATUS == (decimal)Status.MCCP6 || x.STATUS == (decimal)Status.MOMBS ||
                x.STATUS == (decimal)Status.MOMCC || x.STATUS == (decimal)Status.MOMCH || x.STATUS == (decimal)Status.MOMWU ||
                x.STATUS == (decimal)Status.MWUP2);

                var NotMatchCount = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.TRANSACTIONDATE >= first && x.TRANSACTIONDATE <= today).Count(x =>
                x.STATUS == (decimal)Status.NFCC || x.STATUS == (decimal)Status.NFCHQ || x.STATUS == (decimal)Status.NFRBS ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.MMTA ||
                x.STATUS == (decimal)Status.URT ||
                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH || x.STATUS == (decimal)Status.FMUMPOI ||
                x.STATUS == (decimal)Status.FMUMWU || x.STATUS == (decimal)Status.FMUMCC || x.STATUS == (decimal)Status.FFUM ||
                x.STATUS == (decimal)Status.FATTEND
                );

                result = entities.TBL_RECONCILEGLDETAIL.Select(x =>
                new
                {
                    TREASURYMANUALCOUNT = TreasuryManualCount,
                    FINANCEMANUALCOUNT = FinanceManualCount,
                    AUTOCOUNT = AutoCount,
                    NOTMATCHCOUNT = NotMatchCount

                })
                .Take(1)
                .AsQueryable();

                return result;


            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "NoOfTransMatchedLogic");
                return result;
            }
        }

        public IQueryable<object> NoOfTransactionBankWiseLogic()
        {
            IQueryable<object> result = null;

            try
            {
                int year = DateTime.Now.Year;
                int month = DateTime.Now.Month;
                DateTime from = new DateTime();
                if (month < 4)
                {
                     from = new DateTime((year - 1), 4, 1);

                }
                else
                {
                     from = new DateTime(year, 4, 1);

                }
                DateTime to = DateTime.Now;

                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                new
                {
                    BankId = x.TRANSACTIONBANKID,
                    Bank = y.NAME,
                    IsActive = x.ISACTIVE,
                    Amount = x.AMOUNT,
                    x.TRANSACTIONDATE

                })
                .Where(x => x.IsActive == 1 && x.TRANSACTIONDATE >= from && x.TRANSACTIONDATE <= to)
                .GroupBy(x => new { BankId = x.BankId })
                .Select(g => new { Bank = g.FirstOrDefault().Bank , Count = g.Count(), Amount = g.Sum(x => x.Amount) })
                .AsQueryable();


                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "NoOfTransactionBankWiseLogic");
                return result;
            }
        }

        public IQueryable<object> NoOfTransactionPendingToReconcileLogic()
        {
            IQueryable<object> result = null;

            try
            {
                int year = DateTime.Now.Year;
                int month = DateTime.Now.Month;
                DateTime from = new DateTime();
                if (month < 4)
                {
                     from = new DateTime((year - 1), 4, 1);
                }
                else
                {
                    from = new DateTime(year , 4, 1);
                }
                DateTime to = DateTime.Now;

                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                new
                {
                    BankId = x.TRANSACTIONBANKID,
                    Bank = y.NAME,
                    IsActive = x.ISACTIVE,
                    Status = x.STATUS,
                    Amount = x.AMOUNT,
                    x.TRANSACTIONDATE


                })
                .Where(x => x.IsActive == 1 && x.TRANSACTIONDATE >= from && x.TRANSACTIONDATE <= to &&
                //Tresury
                (x.Status == (decimal)Status.NFRBS || x.Status == (decimal)Status.NFCHQ ||
                x.Status == (decimal)Status.NFWU || x.Status == (decimal)Status.NFCC ||
                x.Status == (decimal)Status.MMTA || x.Status == (decimal)Status.URT ||
                x.Status == (decimal)Status.TNXBK || x.Status == (decimal)Status.TRSMNUMCH ||
                x.Status == (decimal)Status.TRSMNUMWU || x.Status == (decimal)Status.TRSMNUMPOI ||
                x.Status == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.Status == (decimal)Status.FMUMBS || x.Status == (decimal)Status.FMUMCH ||
                x.Status == (decimal)Status.FMUMPOI || x.Status == (decimal)Status.FMUMWU ||
                x.Status == (decimal)Status.FFUM || x.Status == (decimal)Status.FATTEND ||
                x.Status == (decimal)Status.FURT
                ))
                .GroupBy(x => new { BankId = x.BankId })
                .Select(g => new { Bank = g.FirstOrDefault().Bank, Count = g.Count(), Amount = g.Sum(x => x.Amount) })
                .AsQueryable();


                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "NoOfTransactionPendingToReconcileLogic");
                return result;
            }
        }

        public IEnumerable<List<double>> NoOfTransactionBankWiseRatioLogic()
        {

            try
            {

                var now = DateTime.Now;               

                var months = Enumerable.Range(1, 12)
                                              .Select(i => DateTime.Now.AddMonths(i - 12))
                                              .Select(date => new {month = date.Month, year = date.Year });

                //Sampath Bank
                List<double> sampath_count = new List<double>();
                foreach (var i in months)
                {

                    double totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7278" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)
                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var sam_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7278" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (sam_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((sam_count / totalTranCount),2);

                    sampath_count.Add(value);
                }


                //BOC Bank
                List<double> bank_of_ceylon_count = new List<double>();
                foreach (var i in months)
                {

                    double totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7010" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)
                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )

                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7010" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount),2);

                    bank_of_ceylon_count.Add(value);
                }

                //NTB Bank
                List<double> nations_trust_count = new List<double>();
                foreach (var i in months)
                {

                    double totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7162" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)

                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7162" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount),2);

                    nations_trust_count.Add(value);
                }


                //Western Union Bank
                List<double> western_union_count = new List<double>();
                foreach (var i in months)
                {

                    double totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7214" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)
                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7214" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount),2);

                    western_union_count.Add(value);
                }

                //HNB Bank
                List<double> hatton_national_count = new List<double>();
                foreach (var i in months)
                {

                    double totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7083" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)

                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )

                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7083" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount),2);

                    hatton_national_count.Add(value);
                }


                //COM Bank
                List<double> com_bank_count = new List<double>();
                foreach (var i in months)
                {

                    double totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7056" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)

                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7056" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount),2);

                    com_bank_count.Add(value);
                }

                //HSBC Bank
                List<double> hsbc_count = new List<double>();
                foreach (var i in months)
                {

                    float totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7092" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)

                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7092" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount),2);

                    hsbc_count.Add(value);
                }

                //Seylan Bank
                List<double> seylan_count = new List<double>();
                foreach (var i in months)
                {

                    float totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  }).Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7287" && x.Month == i.month && x.Year == i.year);
                //  .Where(x =>
                ////Tresury
                //(x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                //x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                //x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                //x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                //x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                //x.STATUS == (decimal)Status.TRSMNUMCC ||

                ////Finance
                //x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                //x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                //x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                //x.STATUS == (decimal)Status.FURT
                //)
                //  )
                //  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var boc_count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.BANKCODE == "7287" && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (boc_count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                        value = Math.Round((boc_count / totalTranCount), 2);

                    seylan_count.Add(value);
                }

                return new List<List<double>> {
                    sampath_count,
                    bank_of_ceylon_count,
                    nations_trust_count,
                    western_union_count,
                    hatton_national_count,
                    com_bank_count,
                    hsbc_count,
                    seylan_count

                };

            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "NoOfTransactionBankWiseRatioLogic");
                return null;
            }
        }

        public List<double> NoOfTransactionToTotalTransactionRatioLogic()
        {
            List<double> sum_count = new List<double>();

            try
            {

                var now = DateTime.Now;                

                var months = Enumerable.Range(1, 12)
                                             .Select(i => DateTime.Now.AddMonths(i - 12))
                                             .Select(date => new { month = date.Month, year = date.Year });

                foreach (var i in months)
                {

                    float totalTranCount = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })               
                  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    var count = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                  new
                  {
                      y.BANKCODE,
                      x.ISACTIVE,
                      x.TRANSACTIONDATE.Value.Month,
                      x.TRANSACTIONDATE.Value.Year,
                      x.STATUS

                  })
                  .Where(x =>
                //Tresury
                (x.STATUS == (decimal)Status.NFRBS || x.STATUS == (decimal)Status.NFCHQ ||
                x.STATUS == (decimal)Status.NFWU || x.STATUS == (decimal)Status.NFCC ||
                x.STATUS == (decimal)Status.MMTA || x.STATUS == (decimal)Status.URT ||
                x.STATUS == (decimal)Status.TNXBK || x.STATUS == (decimal)Status.TRSMNUMCH ||
                x.STATUS == (decimal)Status.TRSMNUMWU || x.STATUS == (decimal)Status.TRSMNUMPOI ||
                x.STATUS == (decimal)Status.TRSMNUMCC ||

                //Finance
                x.STATUS == (decimal)Status.FMUMBS || x.STATUS == (decimal)Status.FMUMCH ||
                x.STATUS == (decimal)Status.FMUMPOI || x.STATUS == (decimal)Status.FMUMWU ||
                x.STATUS == (decimal)Status.FFUM || x.STATUS == (decimal)Status.FATTEND ||
                x.STATUS == (decimal)Status.FURT
                )
                  )
                  .Count(x => x.ISACTIVE == 1 && x.Month == i.month && x.Year == i.year);

                    double value = 0;
                    if (count == 0 && totalTranCount == 0)
                        value = 0;
                    else
                    {
                        value = Math.Round((count / totalTranCount),2);

                    }

                    sum_count.Add(value);
                }             

                return sum_count;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "Dashboard", "NoOfTransactionToTotalTransactionRatioLogic");
                return sum_count;
            }
        }
               
        //Last Treasury freeze list
        public IQueryable<object> AllTreasuryLastFreezeListLogic()
        {
            IQueryable<object> list = null;
            try
            {
                list = entities.TBL_SYSTEMFREEZINGDETAIL.Join(entities.TBL_RECONCILEGLDETAIL, x => x.REC_DETAIL_ID, y => y.ID, (x, y) =>
                new
                {
                    x.ISACTIVE,
                    x.FREEZETYPE,
                    x.FREEZEDATE,
                    x.CREATEDBY,
                    y.TRANSACTIONPAYMENTMODE,
                    y.RECONCILEGLSUMMARYID

                }).Join(entities.TBL_RECONCILEGLSUMMARY, x => x.RECONCILEGLSUMMARYID, y => y.ID, (x, y)=>
                new
                {
                    x.ISACTIVE,
                    x.FREEZETYPE,
                    x.FREEZEDATE,
                    x.CREATEDBY,
                    x.TRANSACTIONPAYMENTMODE,
                    y.RSLPERIODID
                }) 
                .Join(entities.TBL_RSLPERIODMASTER, x => x.RSLPERIODID, y => y.ID, (x, y)=>
                new
                {
                    x.ISACTIVE,
                    x.FREEZETYPE,
                    x.FREEZEDATE,
                    x.CREATEDBY,
                    x.TRANSACTIONPAYMENTMODE,
                    y.STARTDATE,
                    y.ENDDATE
                })
                .Join(entities.TBL_PAYMENTMODE, x => x.TRANSACTIONPAYMENTMODE, y => y.ID, (x, y) =>
                new
                {
                    x.ISACTIVE,
                    FREEZEDATE = DbFunctions.TruncateTime(x.FREEZEDATE),
                    x.FREEZETYPE,
                    x.CREATEDBY,
                    x.TRANSACTIONPAYMENTMODE,
                    y.NAME,
                    x.STARTDATE,
                    x.ENDDATE

                })
                .Where(p => p.ISACTIVE == 1 && p.FREEZETYPE == 1)
                .GroupBy(p => new { p.FREEZEDATE,p.CREATEDBY, p.NAME, p.STARTDATE, p.ENDDATE})
                .Select(g => new
                {
                    g.Key.FREEZEDATE,
                    g.Key.CREATEDBY,
                    g.Key.NAME,
                    g.Key.STARTDATE,
                    g.Key.ENDDATE,
                    NoOfTransaction = g.Count()
                })
                .AsQueryable();

                //list = entities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && (x.STATUS == (decimal)Status.TRSMFZ || x.STATUS == (decimal)Status.TRSUMFZ  || x.STATUS == (decimal)Status.TRSNFFZ)).ToList();
                return list;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "AllTreasuryLastFreezeListLogic");
                return list;
            }
        }

        //Last Finance freeze list
        public IQueryable<object> AllFinanceLastFreezeListLogic()
        {
            IQueryable<object> list = null;
            try
            {
                list = entities.TBL_SYSTEMFREEZINGDETAIL.Join(entities.TBL_RECONCILEGLDETAIL, x => x.REC_DETAIL_ID, y => y.ID, (x, y) =>
                             new
                               {
                                   x.ISACTIVE,
                                   x.FREEZETYPE,
                                   x.FREEZEDATE,
                                   x.CREATEDBY,
                                   y.TRANSACTIONPAYMENTMODE,
                                   y.RECONCILEGLSUMMARYID

                               })
                               .Join(entities.TBL_RECONCILEGLSUMMARY, x => x.RECONCILEGLSUMMARYID, y => y.ID, (x, y)=>
                               new
                               {
                                   x.ISACTIVE,
                                   x.FREEZETYPE,
                                   x.FREEZEDATE,
                                   x.CREATEDBY,
                                   x.TRANSACTIONPAYMENTMODE,
                                   y.RSLPERIODID
                               })
                               .Join(entities.TBL_RSLPERIODMASTER, x => x.RSLPERIODID, y => y.ID, (x, y)=>
                               new
                               {
                                   x.ISACTIVE,
                                   x.FREEZETYPE,
                                   x.FREEZEDATE,
                                   x.CREATEDBY,
                                   x.TRANSACTIONPAYMENTMODE,
                                   y.STARTDATE,
                                   y.ENDDATE
                               })
                               .Join(entities.TBL_PAYMENTMODE, x => x.TRANSACTIONPAYMENTMODE, y => y.ID, (x, y) =>
                               new
                               {
                                   x.ISACTIVE,
                                   FREEZEDATE = DbFunctions.TruncateTime(x.FREEZEDATE),
                                   x.FREEZETYPE,
                                   x.CREATEDBY,
                                   x.TRANSACTIONPAYMENTMODE,
                                   y.NAME,
                                   x.STARTDATE,
                                   x.ENDDATE

                               })
                               .Where(p => p.ISACTIVE == 1 && p.FREEZETYPE == 2)
                               .GroupBy(p => new { p.FREEZEDATE, p.CREATEDBY, p.NAME, p.STARTDATE, p.ENDDATE })
                               .Select(g => new
                               {
                                   g.Key.FREEZEDATE,
                                   g.Key.CREATEDBY,
                                   g.Key.NAME,
                                   g.Key.STARTDATE,
                                   g.Key.ENDDATE,
                                   NoOfTransaction = g.Count()

                               })
                               .AsQueryable();
                return list;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "AllFinanceLastFreezeListLogic");
                return list;
            }
        }
        //Underremitance
        public IQueryable<object> UnderremitanceLogic()
        {
            IQueryable<object> result = null;
            try
            {
                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                 new {
                     x.ID,
                     y.NAME,
                     x.AMOUNT,
                     x.DOCUMENTNO,
                     x.MODIFIEDBY,
                     x.MODIFIEDDATETIME,
                     x.MODIFIEDLOCATION,
                     x.ISACTIVE,
                     x.UNDERREMITANCESTATUS,
                     x.STATUS,
                     x.REASONID

                 }).Join(entities.TBL_UNDERREMITANCEREASON, x => x.REASONID, y => y.ID, (x, y)=>
                 new {

                     Id = x.ID,
                     Bank = x.NAME,
                     Amount = x.AMOUNT,
                     DocumentNo = x.DOCUMENTNO,
                     CreatedBy = x.MODIFIEDBY,
                     CreatedDate = x.MODIFIEDDATETIME,
                     CreatedLocation = x.MODIFIEDLOCATION,
                     IsActive = x.ISACTIVE,
                     UnderemitanceStatus = x.UNDERREMITANCESTATUS,
                     Status = x.STATUS,
                     Reason = y.REASON

                 })
                 .Where(x => x.IsActive == 1 && x.UnderemitanceStatus == 1 && x.Status == (decimal)Status.URT) 
                 .OrderBy(x => x.CreatedDate)
                 .AsQueryable();
                return result;
            }catch(Exception e)
            {
                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "UnderremitanceLogic");
                return result;
            }
        }
        //cc upload
        public IQueryable<object> CcOfflineLogic()
        {
            IQueryable<object> result = null;
            try
            {
                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_BANKMASTER, x => x.TRANSACTIONBANKID, y => y.ID, (x, y) =>
                 new {
                     Id = x.ID,
                     Bank = y.NAME,
                     Amount = x.AMOUNT,
                     DocumentNo = x.DOCUMENTNO,
                     CreatedBy = x.MODIFIEDBY,
                     CreatedDate = x.MODIFIEDDATETIME,
                     CreatedLocation = x.MODIFIEDLOCATION,
                     IsActive = x.ISACTIVE,
                     ManualPunchStatus = x.MNUALPUNCHSTATUS,
                     TransactionDate = x.TRANSACTIONDATE,
                     STATUS=x.STATUS

                 })                
                 .Where(x => x.IsActive == 1 && x.ManualPunchStatus == 1 && (x.STATUS == 0 || x.STATUS == 5 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60 || x.STATUS == 135 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 320 || x.STATUS == 290 || x.STATUS == 505 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 325 || x.STATUS == 525))
                 .OrderBy(x => x.CreatedDate)
                 .AsQueryable();
                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "CcOfflineLogic");
                return result;
            }
        }
        //Transaction Booking 
        public IQueryable<object> TransactionBookingLogic()
        {
            IQueryable<object> result = null;
            try
            {
                result = entities.TBL_TRANSACTIONBOOKING.Join(entities.TBL_BANKMASTER, x => x.BANKID, y => y.ID, (x, y) =>
                 new {
                     Id = x.ID,
                     Bank = y.NAME,
                     Amount = x.AMOUNT,
                     DocumentNo = x.DOCUMENTNO,
                     POI = x.POINO,
                     CreatedBy = x.CREATEDBY,
                     CreatedDate = x.CREATEDDATETIME,
                     CreatedLocation = x.CREATEDLOCATION,
                     IsActive = x.ISACTIVE,
                     Status = x.STATUS

                 })
                 .Where(x => x.IsActive == 1 && x.Status == (decimal)Status.TNXBK)
                 .OrderBy(x => x.CreatedDate)
                 .AsQueryable();
                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "TransactionBookingLogic");
                return result;
            }
        }
        //Transaction Reserve
        public IQueryable<object> TransactionReserveStatusLogic()
        {
            IQueryable<object> result = null;
            try
            {
              
                result = entities.TBL_RECONCILEGLDETAIL.Join(entities.TBL_RECONCILEGLSUMMARY, x => x.RECONCILEGLSUMMARYID, y => y.ID, (x, y) =>
                new
                {
                    x.RESERVEDBY,
                    x.RESSTATUS,
                    x.MODIFIEDDATETIME,
                    x.MODIFIEDLOCATION,
                    x.ISACTIVE,
                    x.TRANSACTIONPAYMENTMODE,
                    y.RSLPERIODID,
                    x.SITEID
                })
                .Join(entities.TBL_PAYMENTMODE, x => x.TRANSACTIONPAYMENTMODE, y => y.ID, (x, y) =>
                new
                {
                    x.RESERVEDBY,
                    x.RESSTATUS,
                    x.MODIFIEDDATETIME,
                    x.MODIFIEDLOCATION,
                    x.ISACTIVE,
                    x.RSLPERIODID,
                    y.NAME,
                    x.SITEID
                })
                .Join(entities.TBL_RSLPERIODMASTER, x => x.RSLPERIODID, y => y.ID, (x, y) =>
                new
                {
                    x.RESERVEDBY,
                    x.RESSTATUS,
                    x.MODIFIEDDATETIME,
                    x.MODIFIEDLOCATION,
                    x.ISACTIVE,
                    x.NAME,
                    y.STARTDATE,
                    y.ENDDATE,
                    x.SITEID
                })
                .Join(entities.TBL_SITEMASTER, x => x.SITEID, y => y.ID, (x, y)=>
                new
                {
                    x.RESERVEDBY,
                    x.RESSTATUS,
                    x.MODIFIEDDATETIME,
                    x.MODIFIEDLOCATION,
                    x.ISACTIVE,
                    x.NAME,
                    x.STARTDATE,
                    x.ENDDATE,
                    y.SITECODE,
                    SITENAME = y.NAME
                })
                .Where(x => x.ISACTIVE == 1 && x.RESSTATUS == 1)
                .GroupBy(p => new { p.RESERVEDBY, p.STARTDATE, p.ENDDATE, p.NAME, p.MODIFIEDLOCATION, p.SITECODE, p.SITENAME })
                .Select(q => new
                {
                    ReservedBy = q.Key.RESERVEDBY,
                    //ReservedDate = q.Key.MODIFIEDDATETIME,
                    ReservedLocation = q.Key.MODIFIEDLOCATION,
                    StartDate = q.Key.STARTDATE,
                    EndDate = q.Key.ENDDATE,
                    Mode = q.Key.NAME,
                    SiteId = q.Key.SITECODE,
                    SiteName = q.Key.SITENAME,
                    TCount = q.Count()

                }).AsQueryable();
                

                return result;
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "TransactionReserveStatusLogic");
                return result;
            }
        }

        public IQueryable<object> BankStatementVsMerchStatementBarChartLogic()
        {
            IQueryable<object> result = null;

            try
            {
                DateTime today = DateTime.Now;
                DateTime pDay1 = today.AddMonths(-3);
                DateTime pDay2 = today.AddMonths(-6);
                DateTime pDay3 = today.AddMonths(-12);

                var BS_count0to3 = entities.TBL_BSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE >= pDay1 && x.UPLOAD_DATE <= today).Sum(x => x.AMOUNT);
                var BS_count3to6 = entities.TBL_BSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE >= pDay2 && x.UPLOAD_DATE <= pDay1).Sum(x => x.AMOUNT);
                var BS_count6to12 = entities.TBL_BSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE >= pDay3 && x.UPLOAD_DATE <= pDay2).Sum(x => x.AMOUNT);
                var BS_count_over1yr = entities.TBL_BSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE < pDay3).Sum(x => x.AMOUNT);

                var MS_count0to3 = entities.TBL_MSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE >= pDay1 && x.UPLOAD_DATE <= today).Sum(x => x.AMOUNT);
                var MS_count3to6 = entities.TBL_MSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE >= pDay2 && x.UPLOAD_DATE <= pDay1).Sum(x => x.AMOUNT);
                var MS_count6to12 = entities.TBL_MSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE >= pDay3 && x.UPLOAD_DATE <= pDay2).Sum(x => x.AMOUNT);
                var MS_count_over1yr = entities.TBL_MSUPLOAD_SUMMERY.Where(x => x.UPLOAD_DATE < pDay3).Sum(x => x.AMOUNT);

                if (BS_count0to3 == null)
                    BS_count0to3 = 0;
                if (BS_count3to6 == null)
                    BS_count3to6 = 0;
                if (BS_count6to12 == null)
                    BS_count6to12 = 0;
                if (BS_count_over1yr == null)
                    BS_count_over1yr = 0;

                if (MS_count0to3 == null)
                    MS_count0to3 = 0;
                if (MS_count3to6 == null)
                    MS_count3to6 = 0;
                if (MS_count6to12 == null)
                    MS_count6to12 = 0;
                if (MS_count_over1yr == null)
                    MS_count_over1yr = 0;

                result = entities.TBL_RECONCILEGLDETAIL.Select(g => new
                {
                    BS_COUNT0TO3 = BS_count0to3,
                    BS_COUNT3TO6 = BS_count3to6,
                    BS_COUNT6TO12 = BS_count6to12,
                    BS_COUNT_OVER1YR = BS_count_over1yr,

                    MS_COUNT0TO3 = MS_count0to3,
                    MS_COUNT3TO6 = MS_count3to6,
                    MS_COUNT6TO12 = MS_count6to12,
                    MS_COUNT_OVER1YR = MS_count_over1yr

                })
                .Take(1)
                .AsQueryable();

                return result;

            }
            catch (Exception e)
            {

                Logger.LogWriter("SITS.SB.FCAO.BL.Control", e, "Dashboard", "BankStatementVsMerchStatementBarChartLogic");
                return result;
            }
        }
     
    }
                
}
