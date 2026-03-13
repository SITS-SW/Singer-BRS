using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class ModeChangeCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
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
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ModeChangeCtrlLogic", "GetPaymentMode");
                return tblPaymentModeList;
            }
        }

        public List<ModeChangeEntity> RetrieveRecItems(int ModeId, string DocumentNo, string VoucherNo, string currentUser, string currentLocation, string employeeType)
        {
            var ModeChangeList = new List<ModeChangeEntity>();
            var BatchReferenceEntityList = new List<ModeChangeEntity>();
            var RecItemDetatilList = new List<TBL_RECONCILEGLDETAIL>();
            var ReferenceMode = "";
            try
            {
                if (ModeId != 0 && DocumentNo != "" && VoucherNo != "")
                {
                    RecItemDetatilList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONPAYMENTMODE == ModeId && x.DOCUMENTNO == DocumentNo && x.VOUCHERNO == VoucherNo && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 5 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 135 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60) && x.RESSTATUS != 1).ToList();
                }
                else if (ModeId != 0 && DocumentNo != "" && VoucherNo == "")
                {
                    RecItemDetatilList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONPAYMENTMODE == ModeId && x.DOCUMENTNO == DocumentNo && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 5 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 135 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60) && x.RESSTATUS != 1).ToList();
                }
                else if (ModeId != 0 && DocumentNo == "" && VoucherNo != "")
                {
                    RecItemDetatilList = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.ISACTIVE == 1 && x.ISDELETE == 0 && x.TRANSACTIONPAYMENTMODE == ModeId && x.VOUCHERNO == VoucherNo && (x.STATUS == 290 || x.STATUS == 790 || x.STATUS == 600 || x.STATUS == 605 || x.STATUS == 610 || x.STATUS == 615 || x.STATUS == 620 || x.STATUS == 630 || x.STATUS == 790 || x.STATUS == 525 || x.STATUS == 5 || x.STATUS == 305 || x.STATUS == 310 || x.STATUS == 315 || x.STATUS == 135 || x.STATUS == 320 || x.STATUS == 325 || x.STATUS == 505 || x.STATUS == 25 || x.STATUS == 45 || x.STATUS == 60) && x.RESSTATUS != 1).ToList();
                }

                if (RecItemDetatilList.Count > 0)
                {
                    foreach (var item in RecItemDetatilList)
                    {
                        var modeChangeEntity = new ModeChangeEntity();
                        modeChangeEntity.RecID = Convert.ToInt32(item.ID);
                        modeChangeEntity.SiteCode = sBRSEntities.TBL_SITEMASTER.Find(item.SITEID).SITECODE;
                        modeChangeEntity.BankName = sBRSEntities.TBL_BANKMASTER.Find(item.TRANSACTIONBANKID).NAME;
                        modeChangeEntity.TransactionDate = item.TRANSACTIONDATE.ToString();
                        modeChangeEntity.DocumentNo = item.DOCUMENTNO;
                        modeChangeEntity.VoucherNo = item.VOUCHERNO;
                        modeChangeEntity.Amount = Convert.ToDecimal(item.AMOUNT);
                        ModeChangeList.Add(modeChangeEntity);
                    }
                }
                return ModeChangeList;

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.BRS.Logic.Controllers", ex, "ModeChangeCtrlLogic", "RetrieveRecItems");
                return ModeChangeList;
            }
        }
        public bool SaveModeChange(List<ModeChangeEntity> ModeChangeList, int CurrentModeid, int NewModeId, string currentUser, string currentLocation, string employeeType)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var BatchMasterId = 0;
                        var CBMode = "";
                        var NewStatus = 0;

                        if (ModeChangeList.Count > 0)
                        {
                            foreach (var recItem in ModeChangeList)
                            {
                                var RecDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Find(recItem.RecID);
                                if (RecDetail != null)
                                {

                                    if (CurrentModeid == 1)
                                    {
                                        if (NewModeId == 2)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                            }
                                            else if (RecDetail.STATUS == 60)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 25;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 25;
                                            }
                                            else if (RecDetail.STATUS == 315 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 615 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 3)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                            }
                                            else if (RecDetail.STATUS == 60)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 5;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 5;
                                            }
                                            else if (RecDetail.STATUS == 315 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 615 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 4)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                            }
                                            else if (RecDetail.STATUS == 60)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 45;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 45;
                                            }
                                            else if (RecDetail.STATUS == 315 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 615 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                    }
                                    else if (CurrentModeid == 2)
                                    {
                                        if (NewModeId == 1)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                            }
                                            else if (RecDetail.STATUS == 25)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 60;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 60;
                                            }
                                            else if (RecDetail.STATUS == 305 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 605 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 3)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                            }
                                            else if (RecDetail.STATUS == 25)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 5;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 5;
                                            }
                                            else if (RecDetail.STATUS == 305 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 605 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 4)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                            }
                                            else if (RecDetail.STATUS == 25)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 45;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 45;
                                            }
                                            else if (RecDetail.STATUS == 305 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 605 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                    }
                                    else if (CurrentModeid == 3)
                                    {
                                        if (NewModeId == 1)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                            }
                                            else if (RecDetail.STATUS == 5)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 60;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 60;
                                            }
                                            else if (RecDetail.STATUS == 135 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 600 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 2)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                            }
                                            else if (RecDetail.STATUS == 5)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 25;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 25;
                                            }
                                            else if (RecDetail.STATUS == 135 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 600 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 4)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                            }
                                            else if (RecDetail.STATUS == 5)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 45;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 45;
                                            }
                                            else if (RecDetail.STATUS == 135 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 600 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 4;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "WU";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                    }
                                    else if (CurrentModeid == 4)
                                    {
                                        if (NewModeId == 1)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                            }
                                            else if (RecDetail.STATUS == 45)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 60;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 60;
                                            }
                                            else if (RecDetail.STATUS == 310 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 610 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 1;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CREDIT CARD";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 2)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                            }
                                            else if (RecDetail.STATUS == 45)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 25;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 25;
                                            }
                                            else if (RecDetail.STATUS == 310 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 610 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 2;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "CHECK";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                        else if (NewModeId == 3)
                                        {
                                            if (RecDetail.STATUS == 290 || RecDetail.STATUS == 790)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                            }
                                            else if (RecDetail.STATUS == 45)
                                            {
                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 5;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 5;
                                            }
                                            else if (RecDetail.STATUS == 310 || RecDetail.STATUS == 320 || RecDetail.STATUS == 325 || RecDetail.STATUS == 505)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 290;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 290;
                                            }
                                            else if (RecDetail.STATUS == 610 || RecDetail.STATUS == 620 || RecDetail.STATUS == 630 || RecDetail.STATUS == 525)
                                            {

                                                RecDetail.TRANSACTIONPAYMENTMODE = 3;
                                                RecDetail.STATUS = 790;
                                                var cbDetail = sBRSEntities.TBL_CASHBOOK_DETAILS.Find(RecDetail.CASHBOOKID);
                                                cbDetail.DOCUMENT_TYPE = "BS";
                                                cbDetail.STATUS = 790;
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ModeChangeCtrlLogic", "SaveModeChange-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ModeChangeCtrlLogic", "SaveModeChange");
                return false;
            }
        }

        public struct ModeChangeEntity
        {
            public int RecID { get; set; }
            public bool IsSelected { get; set; }
            public string DocumentNo { get; set; }
            public string VoucherNo { get; set; }
            public string TransactionDate { get; set; }
            public string SiteCode { get; set; }
            public decimal Amount { get; set; }
            public string BankName { get; set; }
        }
    }
}
