using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.BL.Models;
using SITS.EKR.Logic.Utility;
using Oracle.DataAccess.Client;
using System.Data;
using SITS.SIN.BRS.Utility.Utility;
namespace SITS.SIN.BRS.BL.Controller
{
   
    public class UserBankAccessCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TBL_BANKMASTER> GetBankAccount()
        {
            List<TBL_BANKMASTER> listbankAccount = new List<TBL_BANKMASTER>();
            try
            {
                listbankAccount = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                return listbankAccount;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserBankAccessCtrlLogic", "GetBankAccount");
                return listbankAccount;
            }
        }

        public List<UserBankAccessDet> GetBankAccesDetByUser(string userid)
        {
            List<UserBankAccessDet> ListUserBankAccess = new List<UserBankAccessDet>();
            try
            {
                var ListBankAccess = sBRSEntities.TBL_USERBANKACCESS.Where(x => x.ISACTIVE == 1 && x.NAME==userid).ToList();
                ListUserBankAccess.AddRange(ListBankAccess.Select(item => new UserBankAccessDet
                {
                    ID=Convert.ToInt32(item.ID),
                    NAME = item.NAME,
                    BANKNAME = item.TBL_BANKMASTER.NAME,
                    BANKMASTERID =Convert.ToInt32(item.BANKMASTERID)
                }));
                return ListUserBankAccess;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserBankAccessCtrlLogic", "GetBankAccount");
                return ListUserBankAccess;
            }
        }

        public bool RemoveBankAccessById(int CntcPId, string CurrentUser, string CurrentLocation)
        {
            try
            {
                // eKREntities.Configuration.ProxyCreationEnabled = false;
                var tBL_USERBANKACCESS = sBRSEntities.TBL_USERBANKACCESS.Where(x => x.ID == CntcPId).FirstOrDefault();
                tBL_USERBANKACCESS.ISACTIVE = 0;
                tBL_USERBANKACCESS.MODIFIEDBY = CurrentUser;
                tBL_USERBANKACCESS.MODIFIEDLOCATION = CurrentLocation;
                tBL_USERBANKACCESS.MODIFIEDDATETIME = DateTime.Now;
                sBRSEntities.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserBankAccessCtrlLogic", "RemoveBankAccessById");
                return false;
            }
        }

        public bool SaveUserBankAccess(List<UserBankAccessDet> AddedUserList, string CurrentUser, string CurrentLocation)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        var tBL_USERBANKACCESS = new TBL_USERBANKACCESS();
                        foreach (var item in AddedUserList)
                        {
                            if (item.ID == 0)
                            {
                                tBL_USERBANKACCESS = new TBL_USERBANKACCESS { NAME = item.NAME, BANKMASTERID = item.BANKMASTERID, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                sBRSEntities.TBL_USERBANKACCESS.Add(tBL_USERBANKACCESS);
                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("User Bank Access Data Saved",
                      "NAME:" + tBL_USERBANKACCESS.NAME + "; RecordId:" + tBL_USERBANKACCESS.ID + "; Table:TBL_USERBANKACCESS" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation, CurrentUser, CurrentLocation);
                            }
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserBankAccessCtrlLogic", "SaveUserBankAccess-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserBankAccessCtrlLogic", "SaveUserBankAccess");
                return false;
            }
        }
        public struct UserBankAccessDet
        {
            public int ID { get; set; }
            public string NAME { get; set; }
            public string BANKNAME { get; set; }
            public int BANKMASTERID { get; set; }
        }
    }
}
