using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class MerchantIdCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_SITEMASTER> GetSiteMasterList()
        {
            var tbl_SITEMASTERList = new List<TBL_SITEMASTER>();

            try
            {

                tbl_SITEMASTERList = sBRSEntities.TBL_SITEMASTER.Where(x=> x.ISACTIVE==1 ).ToList();

                return tbl_SITEMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantIdCtrlLogic", "GetSiteMasterList");
                return tbl_SITEMASTERList;
            }
        }

        public List<TBL_BANKMASTER> GetBankMasterList()
        {
            var tbl_BANKMASTERList = new List<TBL_BANKMASTER>();

            try
            {

                tbl_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tbl_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantIdCtrlLogic", "GetBankMasterList");
                return tbl_BANKMASTERList;
            }
        }

        public List<TBL_MERCHANTMACHINETYPE> GetMachineTypeList()
        {
            var tbl_MERCHANTMACHINETYPEList = new List<TBL_MERCHANTMACHINETYPE>();

            try
            {

                tbl_MERCHANTMACHINETYPEList = sBRSEntities.TBL_MERCHANTMACHINETYPE.Where(x => x.ISACTIVE == 1).ToList();

                return tbl_MERCHANTMACHINETYPEList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantIdCtrlLogic", "GetMachineTypeList");
                return tbl_MERCHANTMACHINETYPEList;
            }
        }
        public List<TBL_BANKINFREEMONDET> GetInfeeMonths(int bankId)
        {
            var tBL_BANKINFREEMONDETList = new List<TBL_BANKINFREEMONDET>();

            try
            {

                tBL_BANKINFREEMONDETList = sBRSEntities.TBL_BANKINFREEMONDET.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId).OrderBy(x=> x.INFREEMONTHS).ToList();

                return tBL_BANKINFREEMONDETList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantIdCtrlLogic", "GetInfeeMonths");
                return tBL_BANKINFREEMONDETList;
            }
        }

        public bool SaveMerchantId(int Id, int SiteId, int BankID, int MachineTypeID,string MerchantID, string MercahantName, decimal CommisionPercentage, string Note, string CurrentUser, string CurrentLocation, int IsActive, int InFreeStatus, int InfreeMonths)
        {
            var datachange = string.Empty;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (Id == 0)
                        {
                            var tblMerchantIdMaster = new TBL_MERCHANTIDMASTER();

                            tblMerchantIdMaster = new TBL_MERCHANTIDMASTER { SITEID = SiteId, BANKID = BankID, MACHINETYPEID = MachineTypeID, MERCHANTID = MerchantID, NAME = MercahantName, COMMISSIONRATE= CommisionPercentage, NOTE = Note, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive,ISINSFREE=InFreeStatus,INSFREEMONTHS= InfreeMonths };
                            sBRSEntities.TBL_MERCHANTIDMASTER.Add(tblMerchantIdMaster);
                            sBRSEntities.SaveChanges();
                            AuditTrail.UpdateAuditTrails("Merchant ID Master Data Saved",
                          "MERCHANTID:" + MerchantID + "; RecordId:" + tblMerchantIdMaster.ID + "; Table:TBL_MERCHANTIDMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                          CurrentUser, CurrentLocation);
                        }
                        else
                        {
                            var tblMerchantIdMaster = sBRSEntities.TBL_MERCHANTIDMASTER.Find(Id);
                            if (tblMerchantIdMaster != null)
                            {
                                tblMerchantIdMaster.ISACTIVE = IsActive;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tblMerchantIdMaster.ISACTIVE + ": New-Val:" +
                                            IsActive + ";";
                                tblMerchantIdMaster.NAME = MercahantName;
                                datachange = datachange + "Field:NAME :Pre-Val:" + tblMerchantIdMaster.NAME + ": New-Val:" +
                                            MercahantName + ";";
                                tblMerchantIdMaster.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tblMerchantIdMaster.NOTE + ": New-Val:" +
                                           Note + ";";
                                tblMerchantIdMaster.BANKID = BankID;
                                datachange = datachange + "Field:BANKID :Pre-Val:" + tblMerchantIdMaster.BANKID + ": New-Val:" +
                                           BankID + ";";
                                tblMerchantIdMaster.SITEID = SiteId;
                                datachange = datachange + "Field:SITEID :Pre-Val:" + tblMerchantIdMaster.SITEID + ": New-Val:" +
                                          SiteId + ";";
                                tblMerchantIdMaster.MACHINETYPEID = MachineTypeID;
                                datachange = datachange + "Field:MACHINETYPEID :Pre-Val:" + tblMerchantIdMaster.MACHINETYPEID + ": New-Val:" +
                                          MachineTypeID + ";";
                                tblMerchantIdMaster.MERCHANTID = MerchantID;
                                datachange = datachange + "Field:MERCHANTID :Pre-Val:" + tblMerchantIdMaster.MERCHANTID + ": New-Val:" +
                                         MerchantID + ";";
                                tblMerchantIdMaster.COMMISSIONRATE = CommisionPercentage;
                                datachange = datachange + "Field:COMMISSIONRATE :Pre-Val:" + tblMerchantIdMaster.COMMISSIONRATE + ": New-Val:" +
                                         CommisionPercentage + ";";
                                tblMerchantIdMaster.ISINSFREE = InFreeStatus;
                                tblMerchantIdMaster.INSFREEMONTHS = InfreeMonths;
                                tblMerchantIdMaster.CREATEDBY = CurrentUser;
                                tblMerchantIdMaster.CREATEDDATETIME = DateTime.Now;
                                tblMerchantIdMaster.CREATEDLOCATION = CurrentLocation;
                                tblMerchantIdMaster.MODIFIEDDATETIME = DateTime.Now;
                                tblMerchantIdMaster.MODIFIEDBY = CurrentUser;
                                tblMerchantIdMaster.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("Comapany Master Data Changed",
                              "BRN:" + MerchantID + "; RecordId:" + tblMerchantIdMaster.ID + "; Table:TBL_BANKSLIPMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                            }
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "MerchantIdCtrlLogic", "SaveMerchantId-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "MerchantIdCtrlLogic", "SaveMerchantId");
                return false;
            }
        }
        public TBL_MERCHANTIDMASTER GetMerchantIdDetailById(int SelectedId)
        {

            var tBL_MERCHANTIDMASTER = new TBL_MERCHANTIDMASTER();
            try
            {
                // eKREntities.Configuration.ProxyCreationEnabled = false;
                tBL_MERCHANTIDMASTER = sBRSEntities.TBL_MERCHANTIDMASTER.Where(x => x.ID == SelectedId).FirstOrDefault();

                return tBL_MERCHANTIDMASTER;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantIdCtrlLogic", "GetMerchantIdDetailById");
                return tBL_MERCHANTIDMASTER;
            }
        }
        public List<MerchantMasterEntity> GetAllMerchants()
        {


            var MerchantMasterEntityList = new List<MerchantMasterEntity>();
            try
            {

                var merchantMasterList = sBRSEntities.TBL_MERCHANTIDMASTER.ToList();
                MerchantMasterEntityList.AddRange(merchantMasterList.Select(item => new MerchantMasterEntity
                {

                    tBL_MERCHANTIDMASTER = item,
                    tBL_SITEMASTER = item.TBL_SITEMASTER,
                    tBL_BANKMASTER = item.TBL_BANKMASTER,
                    tBL_MERCHANTMACHINETYPE=item.TBL_MERCHANTMACHINETYPE

                }));
                return MerchantMasterEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "MerchantIdCtrlLogic", "GetAllMerchants");
                return MerchantMasterEntityList;
            }
        }

        public string CheckMerchantID(int id,int IsActive, string merchantID )
        {
            string Status = "";
            try
            {
                if (IsActive == 1)
                {
                    var MerchantIDList = new List<TBL_MERCHANTIDMASTER>();
                    if (id == 0)
                    {
                        MerchantIDList = sBRSEntities.TBL_MERCHANTIDMASTER.Where(x => x.ISACTIVE == 1 && x.MERCHANTID == merchantID).ToList();
                    }
                    if (MerchantIDList != null)
                    {
                        if (MerchantIDList.Count == 0)
                        {
                            Status = "";
                        }
                        else
                        {
                            Status = "MerchantIDDuplicate";
                            return Status;
                        }
                    }
                    return Status;
                }
                return Status;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "MerchantIdCtrlLogic", "CheckMerchantID");
                return Status = "error";
            }
        }

        public struct MerchantMasterEntity
        {
            public TBL_MERCHANTIDMASTER tBL_MERCHANTIDMASTER { get; set; }
            public TBL_SITEMASTER tBL_SITEMASTER { get; set; }
            public TBL_BANKMASTER tBL_BANKMASTER { get; set; }
            public TBL_MERCHANTMACHINETYPE tBL_MERCHANTMACHINETYPE { get; set; }

        }
    }
}
