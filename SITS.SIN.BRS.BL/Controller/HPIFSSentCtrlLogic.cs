using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class HPIFSSentCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveHPBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {

                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.ISHPACC == 1).ToList();

                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "HPIFSSentCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }






      

        public List<HPBookingEntity> ReserveTransActions(int BankId, string FStartDate, string FEndDate)
        {
            var HPBookingList = new List<TBL_HPBOOKING>();
            var HPBookingEntityList = new List<HPBookingEntity>();

            try
            {
                CultureInfo provider = CultureInfo.InvariantCulture;
                DateTime FStartDt = DateTime.ParseExact(FStartDate, "yyyy-MM-dd", provider);
                DateTime FEndDt = DateTime.ParseExact(FEndDate, "yyyy-MM-dd", provider);

                HPBookingList = sBRSEntities.TBL_HPBOOKING.Where(x => x.ISACTIVE == 1 && x.BANKID == BankId && x.CREATEDDATETIME <= FEndDt && x.CREATEDDATETIME >= FStartDt).ToList();



                if (HPBookingList.Count > 0)
                {
                    foreach (var item in HPBookingList)
                    {
                        var tblTransBooking = sBRSEntities.TBL_TRANSACTIONBOOKING.FirstOrDefault(x => (x.STATUS == 150 || x.STATUS == 350 || x.STATUS == 355 || x.STATUS == 360 || x.STATUS == 380 || x.STATUS == 385 || x.STATUS == 390 || x.STATUS == 280 || x.STATUS == 710 || x.STATUS == 715 || x.STATUS == 720 || x.STATUS == 725) && x.HPBOOKINGID == item.ID);

                        if (tblTransBooking == null)
                        {
                            var hPBookingEntity = new HPBookingEntity();
                            hPBookingEntity.ID = Convert.ToInt32(item.ID);
                            hPBookingEntity.BOOKINGNO = item.POINO;
                            hPBookingEntity.TOTALAMOUNT = Convert.ToDecimal(item.AMOUNT);
                            hPBookingEntity.BOOKEDDATE = Convert.ToDateTime(item.CREATEDDATETIME);
                            hPBookingEntity.CREATEDBY = item.CREATEDBY;
                            if (item.ISIFSSEND == 1)
                            {
                                hPBookingEntity.STATUS = "IFS Sent";
                            }
                            else
                            {
                                hPBookingEntity.STATUS = "Pending";
                            }
                            
                            HPBookingEntityList.Add(hPBookingEntity);
                        }
                      
                    }
                }
                return HPBookingEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "HPIFSSentCtrlLogic", "ReserveTransActions");
                return HPBookingEntityList;
            }
        }

        public List<TransEntity> GetSuggestedTransList(int ID)
        {

            var SuggestedTransEntityList = new List<TransEntity>();

            try
            {
                var tblTranBookingList = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.ISACTIVE == 1 && x.HPBOOKINGID == ID).ToList();
                if (tblTranBookingList.Count > 0)
                {
                    foreach (var item in tblTranBookingList)
                    {
                        var suggestedTransEntity = new TransEntity();
                        suggestedTransEntity.AMOUNT = Convert.ToDecimal(item.AMOUNT);
                        suggestedTransEntity.BOOKINGNO = item.POINO;
                        suggestedTransEntity.BOOKEDDATE = Convert.ToDateTime(item.CREATEDDATETIME);
                        suggestedTransEntity.BankName = item.TBL_BANKMASTER.NAME + "-" + item.TBL_BANKMASTER.GLCODE;
                        suggestedTransEntity.ORIGACCNO = item.DOCUMENTNO;
                        suggestedTransEntity.CUSTOMERID = item.CUSTOMERID;
                        if (item.ISHP == 1 && item.ISHPBAL == 1)
                        {
                            suggestedTransEntity.TYPE = "F586";
                        }
                        else
                        {
                            suggestedTransEntity.TYPE = "HP";
                        }
                        suggestedTransEntity.ISHPBAL = Convert.ToInt32(item.ISHPBAL);
                        SuggestedTransEntityList.Add(suggestedTransEntity);

                     
                    }
                }

                return SuggestedTransEntityList.OrderBy(x=>x.ISHPBAL).ToList();
            }

            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "TransactionMatchingCtrlLogic", "GetSuggestedTransList");
                return SuggestedTransEntityList;
            }
        }
        public List<ExportEntity> SentToIFS(List<SelectedDetailEntity> FilteredPendinList, string userId, string department, string employeeType)
        {
            List<ExportEntity> ExportEntityList = new List<ExportEntity>();
            try
            {

                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (FilteredPendinList.Count > 0)
                        {

                            foreach (var item in FilteredPendinList)
                            {
                                ExportEntity exportEntity = new ExportEntity();
                                var HPBooking = sBRSEntities.TBL_HPBOOKING.FirstOrDefault(x => x.ID == item.ItemId);
                                if (HPBooking != null)
                                {
                                    HPBooking.STATUS = 121;
                                    HPBooking.ISIFSSEND = 1;
                                    HPBooking.MODIFIEDBY = userId;
                                    HPBooking.MODIFIEDLOCATION = department;
                                    HPBooking.MODIFIEDDATETIME = DateTime.Now;

                                    var tbl_transBooking = sBRSEntities.TBL_TRANSACTIONBOOKING.Where(x => x.HPBOOKINGID == item.ItemId).ToList();
                                    foreach (var Ritem in tbl_transBooking)
                                    {
                                        Ritem.ISIFSSEND = 1;
                                        var balItem = sBRSEntities.TBL_HPBAL.FirstOrDefault(x => x.BOOKINGID == Ritem.ID);
                                        if (balItem != null)
                                        {
                                            balItem.STATUS = 121;
                                            balItem.ISCLEAR = 1;
                                        }
                                        exportEntity.Amount = Convert.ToDecimal(Ritem.AMOUNT);
                                        exportEntity.BookingNo = Ritem.POINO;
                                        exportEntity.BookedDate =Ritem.CREATEDDATETIME.Value.ToShortDateString();
                                        exportEntity.BankName = Ritem.TBL_BANKMASTER.NAME + "-" + Ritem.TBL_BANKMASTER.GLCODE;
                                        exportEntity.AccountNo = Ritem.DOCUMENTNO.Insert(3, "-");
                                        exportEntity.DocumentNo = sBRSEntities.TBL_BSUPLOADDETAIL.Find(Ritem.STATEMENTID).DOCUMENTNO;
                                        exportEntity.CustomerId = Ritem.CUSTOMERID;
                                        if (Ritem.ISHP == 1 && Ritem.ISHPBAL == 1)
                                        {
                                            exportEntity.Type = "F586";
                                        }
                                        else
                                        {
                                            exportEntity.Type = "HP";
                                        }
                                       

                                        ExportEntityList.Add(exportEntity);
                                    }
                                   

                                }


                            }

                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return ExportEntityList;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "SentToIFS-Transaction");
                        transaction.Rollback();
                        return ExportEntityList;
                    }

                }
            }
            catch (Exception ex)
            {

                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "OverSixMonthBatchCtrlLogic", "SentToIFS");
                return ExportEntityList;
            }

        }
        public struct SelectedDetailEntity
        {
            public int ItemId { get; set; }
        }

        public struct HPBookingEntity
        {
            public int ID { get; set; }
            public string BOOKINGNO { get; set; }
            public decimal TOTALAMOUNT { get; set; }
            public bool IsSelected { get; set; }
            public string CREATEDBY { get; set; }
            public DateTime BOOKEDDATE { get; set; }
            public string STATUS { get; set; }
            public string REMARK { get; set; }


        }

        public struct TransEntity
        {
            public int ID { get; set; }
            public string ORIGACCNO { get; set; }
            public decimal AMOUNT { get; set; }
            public string CUSTOMERID { get; set; }
            public string BOOKINGNO { get; set; }
            public DateTime BOOKEDDATE { get; set; }
            public string BankName { get; set; }
            public string TYPE { get; set; }
            public int ISHPBAL { get; set; }


        }

        public struct ExportEntity
        {
            
            public string AccountNo { get; set; }
            public string DocumentNo { get; set; }
            public decimal Amount { get; set; }
            public string CustomerId { get; set; }
            public string BookingNo { get; set; }
            public string BookedDate { get; set; }
            public string BankName { get; set; }
            public string Type { get; set; }
        }

    }
}
