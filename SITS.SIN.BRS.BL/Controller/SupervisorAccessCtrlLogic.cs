using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class SupervisorAccessCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BRUSERS> GetActiveBrUsersList()
        {
            var TBL_BRUSERS_LIST = new List<TBL_BRUSERS>();
            try
            {
                TBL_BRUSERS_LIST = sBRSEntities.TBL_BRUSERS.Where(x => x.ISACTIVE == 1 && x.DEPARTMENT!="Branch").OrderBy(x => x.USERID).ToList();
                return TBL_BRUSERS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SupervisorAccessCtrlLogic", "GetActiveBrUsersList");
                return TBL_BRUSERS_LIST;
            }
        }


        public List<SupervisorAccessDet> GetSupervisorAccessByUser(string userId)
        {
            List<SupervisorAccessDet> ListSupervisorAccess = new List<SupervisorAccessDet>();
            try
            {
                var ListRoleAccess = sBRSEntities.TBL_APPROVER.Where(x => x.ISACTIVE == 1 && x.APPROVERID.ToLower() == userId.ToLower() && (x.APPROVERLEVEL =="TM" || x.APPROVERLEVEL == "TB")).ToList();

                ListSupervisorAccess.AddRange(ListRoleAccess.Select(item => new SupervisorAccessDet
                {
                    ID = Convert.ToInt32(item.ID),
                    USERID = item.APPROVERID,
                    APPROVERLEVEL = item.APPROVERLEVEL,
                    APPROVERTYPE = item.APPROVERTYPE
                }));

                return ListSupervisorAccess;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SupervisorAccessCtrlLogic", "GetSupervisorAccessByUser");
                return ListSupervisorAccess;
            }
        }

        public bool RemoveSupervisorById(int CntcPId, string CurrentUser, string CurrentLocation)
        {
            try
            {
                var tblApprover = sBRSEntities.TBL_APPROVER.Where(x => x.ID == CntcPId).FirstOrDefault();
                if (tblApprover != null)
                {
                    tblApprover.ISACTIVE = 0;
                    tblApprover.MODIFIEDBY = CurrentUser;
                    tblApprover.MODIFIEDLOCATION = CurrentLocation;
                    tblApprover.MODIFIEDDATETIME = DateTime.Now;
                }
                
                sBRSEntities.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "SupervisorAccessCtrlLogic", "RemoveSupervisorById");
                return false;
            }
        }

        public bool SaveSupervisorAccess(List<SupervisorAccessDet> AddedSueprVisorList, string CurrentUser, string CurrentLocation)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var tBL_APPROVER = new TBL_APPROVER();
                        foreach (var item in AddedSueprVisorList)
                        {
                            if (item.ID == 0)
                            {
                                var tblApprover = sBRSEntities.TBL_APPROVER.FirstOrDefault(x => x.APPROVERID.ToLower() == item.USERID.ToLower() && x.APPROVERLEVEL == item.APPROVERLEVEL);

                                if (tblApprover != null)
                                {
                                    tblApprover.ISACTIVE = 1;
                                    tblApprover.MODIFIEDBY = CurrentUser;
                                    tblApprover.MODIFIEDDATETIME = DateTime.Now;
                                    tblApprover.MODIFIEDLOCATION = CurrentLocation;
                                }
                                else
                                {


                                    tBL_APPROVER = new TBL_APPROVER
                                    {
                                        APPROVERID=item.USERID,
                                        APPROVERLEVEL=item.APPROVERLEVEL,
                                        APPROVERTYPE=item.APPROVERTYPE,
                                        ISACTIVE = 1,
                                        CREATEDLOCATION = CurrentLocation,
                                        MODIFIEDBY = CurrentUser,
                                        MODIFIEDDATETIME = DateTime.Now,
                                        MODIFIEDLOCATION = CurrentLocation,
                                        CREATEDBY = CurrentUser,
                                        CREATEDDATETIME = DateTime.Now

                                    };
                                    sBRSEntities.TBL_APPROVER.Add(tBL_APPROVER);
                                    sBRSEntities.SaveChanges();
                                }
                            }


                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SupervisorAccessCtrlLogic", "SaveSupervisorAccess-Transaction");
                        transaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "SupervisorAccessCtrlLogic", "SaveSupervisorAccess");
                return false;
            }
        }

        public struct SupervisorAccessDet
        {
            public int ID { get; set; }
            public string USERID { get; set; }
            public string APPROVERLEVEL { get; set; }
            public string APPROVERTYPE { get; set; }

        }
    }
}
