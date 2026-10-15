using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class BankBinCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            var BankList = new List<TBL_BANKMASTER>();
            try
            {
                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();
                BankList = tBL_BANKMASTERList.OrderBy(x => x.ID).Where(x => x.ISACTIVE == 1).ToList();
                return BankList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankBinCtrlLogic", "GetActiveBankMaster");
                return BankList;
            }
        }
       
        public List<TBL_BANKBINMASTER> GetBinsByBank(int bankId)
        {


            var BankBinMasterList = new List<TBL_BANKBINMASTER>();
            try
            {
                BankBinMasterList = sBRSEntities.TBL_BANKBINMASTER.Where(x =>  x.BANKID == bankId).ToList();
                return BankBinMasterList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankBinCtrlLogic", "GetBinsByBank");
                return BankBinMasterList;
            }
        }

        public bool RemoveBinById(int HId, string CurrentUser, string CurrentLocation)
        {
            try
            {

                // eKREntities.Configuration.ProxyCreationEnabled = false;
                var tBL_BANKBINMASTER = sBRSEntities.TBL_BANKBINMASTER.Where(x => x.ID == HId && x.ISACTIVE==1).FirstOrDefault();
                tBL_BANKBINMASTER.ISACTIVE = 0;
                tBL_BANKBINMASTER.MODIFIEDBY = CurrentUser;
                tBL_BANKBINMASTER.MODIFIEDLOCATION = CurrentLocation;
                tBL_BANKBINMASTER.MODIFIEDDATETIME = DateTime.Now;
                sBRSEntities.SaveChanges();
               

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankBinCtrlLogic", "RemoveBinById");
                return false;
            }
        }

        public bool SaveBinMaster(List<TBL_BANKBINMASTER> BankBinList, int bankId, string CurrentUser, string CurrentLocation)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {

                        var tBL_BANKBINMASTER = new TBL_BANKBINMASTER();
                        foreach (var item in BankBinList)
                        {
                            if (item.ID == 0)
                            {
                                tBL_BANKBINMASTER = new TBL_BANKBINMASTER { BIN = item.BIN, BANKID = bankId, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = 1 };
                                sBRSEntities.TBL_BANKBINMASTER.Add(tBL_BANKBINMASTER);
                                sBRSEntities.SaveChanges();
                               
                            }
                            else
                            {
                                var tbLBinMaster = sBRSEntities.TBL_BANKBINMASTER.FirstOrDefault(x => x.ID == item.ID);
                                if (tbLBinMaster != null)
                                {
                                    tbLBinMaster.BIN = item.BIN;
                                }
                            }
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankBinCtrlLogic", "SaveBinMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankBinCtrlLogic", "SaveBinMaster");
                return false;
            }
        }
    }
}
