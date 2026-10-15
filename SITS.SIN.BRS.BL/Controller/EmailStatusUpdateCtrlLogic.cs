using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.EKR.Logic.Utility;
namespace SITS.SIN.BRS.BL.Controller
{

    public class EmailStatusUpdateCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TransactionEmailEntity> GetEmailStatusUpdate()

        {
            var listEmailStatus = new List<TransactionEmailEntity>();
            try
            {
                var listRecDetails = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(z => z.UNDERREMITANCESTATUS == 1 && z.REASONID != 0 && z.EMAIL_STATUS != 1).ToList();
                if (listRecDetails.Any())
                {
                    var listUnderremitence = sBRSEntities.TBL_UNDERREMITANCEREASON.Where(y => y.ISACTIVE == 1 && y.ISEMAIL == 1);
                    var listEmailUpdate = listRecDetails.Join(listUnderremitence, a => a.REASONID, b => b.ID, (a, b) => new { a.ID, a.DOCUMENTNO, b.REASON, a.TRANSACTIONDATE, a.TBL_SITEMASTER, a.TRANSACTIONPAYMENTMODE, a.AMOUNT, a.TBL_BANKMASTER }).ToList();
                    listEmailStatus.AddRange(listEmailUpdate.Select(item => new TransactionEmailEntity
                    {
                        RecID = Convert.ToInt32(item.ID),
                        DocumentNo = item.DOCUMENTNO,
                        Reason = item.REASON,
                        IsSelected = true,
                        TransactionDate = Convert.ToDateTime(item.TRANSACTIONDATE),
                        Amount = Convert.ToDecimal(item.AMOUNT),
                        TransactionMode = GetPaymentModeById(Convert.ToInt32(item.TRANSACTIONPAYMENTMODE)),
                        Site = item.TBL_SITEMASTER.SITECODE,
                        Bank = item.TBL_BANKMASTER.NAME
                    }));
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EmailStatusUpdateCtrlLogic", "GetEmailStatusUpdate");
            }
            return listEmailStatus;
        }

        public bool UpdateEmailStatus(List<TransactionEmailEntity> listTnxUpdateEmail, string currentUser, string currentLocation)
        {
            var success = false;
            List<TBL_RECONCILEGLDETAIL> reconcileDetail = new List<TBL_RECONCILEGLDETAIL>();
            using (var transaction = sBRSEntities.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in listTnxUpdateEmail)
                    {
                        reconcileDetail = sBRSEntities.TBL_RECONCILEGLDETAIL.Where(x => x.DOCUMENTNO == item.DocumentNo && x.UNDERREMITANCESTATUS == 1 && x.ID == item.RecID).ToList();
                        foreach (var updateRecDtl in reconcileDetail)
                        {
                            updateRecDtl.EMAIL_STATUS = 1;
                            updateRecDtl.MODIFIEDBY = currentUser;
                            updateRecDtl.MODIFIEDDATETIME = DateTime.Now;
                            updateRecDtl.MODIFIEDLOCATION = currentLocation;
                        }
                    }
                    sBRSEntities.SaveChanges();
                    transaction.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    success = false;
                    Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "EmailStatusUpdateCtrlLogic", "UpdateEmailStatus");
                }
            }

            return success;
        }
        public string GetPaymentModeById(int? id)
        {
            string mode = sBRSEntities.TBL_PAYMENTMODE.Where(x => x.ID == id && x.ISACTIVE == 1).FirstOrDefault().NAME;
            return mode;
        }
        public struct TransactionEmailEntity
        {
            public int RecID { get; set; }
            public string DocumentNo { get; set; }
            public bool IsSelected { get; set; }
            public string Reason { get; set; }
            public DateTime TransactionDate { get; set; }
            public decimal Amount { get; set; }
            public string TransactionMode { get; set; }
            public string Bank { get; set; }
            public string Site { get; set; }
        }

    }
}
