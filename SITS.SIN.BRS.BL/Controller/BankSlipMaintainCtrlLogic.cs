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
    public class BankSlipMaintainCtrlLogic
    {

        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_SITEMASTER> GetActiveSites()
        {
            
            var tBL_SITEMASTERList = new List<TBL_SITEMASTER>();
            var SiteNameList = new List<TBL_SITEMASTER>();

            try
            {
                tBL_SITEMASTERList = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1).ToList();
                SiteNameList = tBL_SITEMASTERList.OrderBy(x => x.NAME).ToList();
                return SiteNameList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankSlipMaintainCtrlLogic", "GetActiveSites");
                return SiteNameList;
            }
        }

        public List<TBL_BANKMASTER> GetActiveBankMaster()
        {
            var tBL_BANKMASTERList = new List<TBL_BANKMASTER>();
            
            try
            {
               
                tBL_BANKMASTERList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1).ToList();

                return tBL_BANKMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankSlipMaintainCtrlLogic", "GetActiveBankMaster");
                return tBL_BANKMASTERList;
            }
        }
        public List<TBL_BANKSLIPMASTER> GetAllBankSlipDetail()
        {
            var tBL_BANKSLIPMASTERList = new List<TBL_BANKSLIPMASTER>();

            try
            {

                tBL_BANKSLIPMASTERList = sBRSEntities.TBL_BANKSLIPMASTER.ToList();

                return tBL_BANKSLIPMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankSlipMaintainCtrlLogic", "GetAllBankSlipDetail");
                return tBL_BANKSLIPMASTERList;
            }
        }
        public TBL_BANKSLIPMASTER GetSlipDetailById(int Id)
        {
            var tBL_BANKSLIPMASTER = new TBL_BANKSLIPMASTER();

            try
            {

                tBL_BANKSLIPMASTER = sBRSEntities.TBL_BANKSLIPMASTER.Where(x => x.ID == Id).FirstOrDefault();

                return tBL_BANKSLIPMASTER;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankSlipMaintainCtrlLogic", "GetSlipDetailById");
                return tBL_BANKSLIPMASTER;
            }
        }
        

        public bool CheckAndSaveBankSlip(int id,int bankId, string startNo,string endNo, int IsActive)
        {
            var ExistingSlipNoList = new List<TBL_BANKSLIPMASTER>();
            bool valid = true;
            int pStNo = Convert.ToInt32(startNo);
            int pENo = Convert.ToInt32(endNo);
            try

            {
                if (IsActive==1)
                {
                    if (id == 0)
                    {
                        ExistingSlipNoList = sBRSEntities.TBL_BANKSLIPMASTER.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId).ToList();
                        if (ExistingSlipNoList.Count != 0)
                        {
                            foreach (var item in ExistingSlipNoList)
                            {
                                int stNo = Convert.ToInt32(item.STARTNO);
                                int eNo = Convert.ToInt32(item.ENDNO);
                                if (((pStNo >= stNo && pStNo <= eNo) || (pENo >= stNo && pENo <= eNo)) || (pStNo <= stNo && pENo >= eNo))
                                {
                                    valid = false;
                                    if (valid == false)
                                    {
                                        return valid;
                                    }
                                }

                            }
                        }
                    }
                    else
                    {
                        ExistingSlipNoList = sBRSEntities.TBL_BANKSLIPMASTER.Where(x => x.ISACTIVE == 1 && x.BANKMASTERID == bankId).ToList();
                        if (ExistingSlipNoList.Count != 0)
                        {
                            foreach (var item in ExistingSlipNoList)
                            {
                                if (item.ID != id)
                                {
                                    int stNo = Convert.ToInt32(item.STARTNO);
                                    int eNo = Convert.ToInt32(item.ENDNO);
                                    if (((pStNo >= stNo && pStNo <= eNo) || (pENo >= stNo && pENo <= eNo)) || (pStNo <= stNo && pENo >= eNo))
                                    {
                                        valid = false;
                                        if (valid == false)
                                        {
                                            return valid;
                                        }
                                    }
                                }


                            }
                        }
                    }
               
                }
                return valid;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.EKR.Logic.Controllers", ex, "BankSlipMaintainCtrlLogic", "CheckAndSaveBankSlip");
                return false;
            }
        }
        public bool SaveBankSlipMaster(int Id, int SiteId, int BankID, string startNo, string endNo, string Note,string CurrentUser,string CurrentLocation,int IsActive)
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
                            var tblBANKSLIPMASTER = new TBL_BANKSLIPMASTER();

                            tblBANKSLIPMASTER = new TBL_BANKSLIPMASTER { SITEMASTERID = SiteId, BANKMASTERID = BankID, STARTNO= startNo,ENDNO=endNo, NOTE = Note, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive, };

                            sBRSEntities.TBL_BANKSLIPMASTER.Add(tblBANKSLIPMASTER);
                            sBRSEntities.SaveChanges();
                            AuditTrail.UpdateAuditTrails("BankSlip Maintain Data Saved",
                            "STARTNO:" + startNo + "; RecordId:" + tblBANKSLIPMASTER.ID + "; Table:TBL_BANKSLIPMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                            CurrentUser, CurrentLocation);
                        }
                        else
                        {
                            var tblBANKSLIPMASTER = sBRSEntities.TBL_BANKSLIPMASTER.Find(Id);
                            if (tblBANKSLIPMASTER != null)
                            {
                                tblBANKSLIPMASTER.ISACTIVE = IsActive;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tblBANKSLIPMASTER.ISACTIVE + ": New-Val:" +
                                          IsActive + ";";
                                tblBANKSLIPMASTER.SITEMASTERID = SiteId;
                                datachange = datachange + "Field:SITEMASTERID :Pre-Val:" + tblBANKSLIPMASTER.SITEMASTERID + ": New-Val:" +
                                          SiteId + ";";
                                tblBANKSLIPMASTER.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tblBANKSLIPMASTER.NOTE + ": New-Val:" +
                                          Note + ";";
                                tblBANKSLIPMASTER.BANKMASTERID = BankID;
                                datachange = datachange + "Field:BANKMASTERID :Pre-Val:" + tblBANKSLIPMASTER.BANKMASTERID + ": New-Val:" +
                                        BankID + ";";
                                tblBANKSLIPMASTER.STARTNO = startNo;
                                datachange = datachange + "Field:STARTNO :Pre-Val:" + tblBANKSLIPMASTER.STARTNO + ": New-Val:" +
                                       startNo + ";";
                                tblBANKSLIPMASTER.ENDNO = endNo;
                                datachange = datachange + "Field:ENDNO :Pre-Val:" + tblBANKSLIPMASTER.ENDNO + ": New-Val:" +
                                      endNo + ";";
                                tblBANKSLIPMASTER.MODIFIEDDATETIME = DateTime.Now;
                                tblBANKSLIPMASTER.MODIFIEDBY = CurrentUser;
                                tblBANKSLIPMASTER.MODIFIEDLOCATION = CurrentLocation;

                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("BankSlip Maintain Data Changed",
                           "STARTNO:" + startNo + "; RecordId:" + tblBANKSLIPMASTER.ID + "; Table:TBL_BANKSLIPMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange,CurrentUser, CurrentLocation);
                            }
                           
                        }


                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankSlipMaintainCtrlLogic", "SaveBankSlipMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankSlipMaintainCtrlLogic", "SaveBankSlipMaster");
                return false;
            }
        }

        
    }
}
