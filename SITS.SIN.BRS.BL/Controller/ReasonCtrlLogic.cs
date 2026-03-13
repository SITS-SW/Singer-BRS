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
    public class ReasonCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public bool SaveReasonSetup(int Id, string Reason, string Note, string CurrentUser, string CurrentLocation,int IsEmail, int IsActive)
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
                            var tBL_UNDERREMITANCEREASON = new TBL_UNDERREMITANCEREASON();
                            var tBL_SERIALSEQUENCE = sBRSEntities.TBL_SERIALSEQUENCE.Where(x=> x.TYPE=="Reason").FirstOrDefault();
                            var reasonId = "00" + tBL_SERIALSEQUENCE.SEQUENCE;
                            tBL_UNDERREMITANCEREASON = new TBL_UNDERREMITANCEREASON {REASONID= reasonId, REASON = Reason, NOTE = Note, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now,ISEMAIL=IsEmail, ISACTIVE = IsActive, };
                            sBRSEntities.TBL_UNDERREMITANCEREASON.Add(tBL_UNDERREMITANCEREASON);
                            tBL_SERIALSEQUENCE.SEQUENCE = tBL_SERIALSEQUENCE.SEQUENCE + 1;
                            sBRSEntities.SaveChanges();

                            AuditTrail.UpdateAuditTrails("Under Remitance Reason Data Saved",
                         "REASONID:" + reasonId + "; RecordId:" + tBL_UNDERREMITANCEREASON.ID + "; Table:TBL_UNDERREMITANCEREASON" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                         CurrentUser, CurrentLocation);
                            
                        }
                        else
                        {
                            var tBL_UNDERREMITANCEREASON = sBRSEntities.TBL_UNDERREMITANCEREASON.Find(Id);
                            if (tBL_UNDERREMITANCEREASON != null)
                            {
                                tBL_UNDERREMITANCEREASON.ISACTIVE = IsActive;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tBL_UNDERREMITANCEREASON.ISACTIVE + ": New-Val:" +
                                           IsActive + ";";
                                tBL_UNDERREMITANCEREASON.REASON = Reason;
                                datachange = datachange + "Field:REASON :Pre-Val:" + tBL_UNDERREMITANCEREASON.REASON + ": New-Val:" +
                                           Reason + ";";
                                tBL_UNDERREMITANCEREASON.ISEMAIL = IsEmail;
                                datachange = datachange + "Field:ISEMAIL :Pre-Val:" + tBL_UNDERREMITANCEREASON.ISEMAIL + ": New-Val:" +
                                          IsEmail + ";";
                                tBL_UNDERREMITANCEREASON.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tBL_UNDERREMITANCEREASON.NOTE + ": New-Val:" +
                                          Note + ";";
                                tBL_UNDERREMITANCEREASON.MODIFIEDDATETIME = DateTime.Now;
                                tBL_UNDERREMITANCEREASON.MODIFIEDBY = CurrentUser;
                                tBL_UNDERREMITANCEREASON.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("Under Remitance Reason Data Changed",
                             "REASONID:" + tBL_UNDERREMITANCEREASON.REASONID + "; RecordId:" + tBL_UNDERREMITANCEREASON.ID + "; Table:TBL_UNDERREMITANCEREASON" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                            }
                           


                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReasonCtrlLogic", "SaveReasonSetup-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "ReasonCtrlLogic", "SaveReasonSetup");
                return false;
            }
        }
        public List<TBL_UNDERREMITANCEREASON> GetAllReasonSetup()
        {
            var tBL_UNDERREMITANCEREASONList = new List<TBL_UNDERREMITANCEREASON>();
            var tBL_UNDERREMITANCEREASONListRet = new List<TBL_UNDERREMITANCEREASON>();
            try
            {

                tBL_UNDERREMITANCEREASONList = sBRSEntities.TBL_UNDERREMITANCEREASON.ToList();
                tBL_UNDERREMITANCEREASONListRet = tBL_UNDERREMITANCEREASONList.OrderBy(x => x.REASON).ToList();
                return tBL_UNDERREMITANCEREASONListRet;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "ReasonCtrlLogic", "GetAllAraeMaster");
                return tBL_UNDERREMITANCEREASONListRet;
            }
        }

        public TBL_UNDERREMITANCEREASON GetReasonSetupByID(int Id)
        {
            var tBL_UNDERREMITANCEREASON = new TBL_UNDERREMITANCEREASON();
            try
            {
                tBL_UNDERREMITANCEREASON = sBRSEntities.TBL_UNDERREMITANCEREASON.Where(x =>
                   x.ID == Id).FirstOrDefault();
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "ReasonCtrlLogic",
                    "GetReasonSetupByID");
            }
            return tBL_UNDERREMITANCEREASON;
        }
    }
}
