using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserAllocationCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();


        public List<TBL_BRUSERS> GetActiveBrUsersList()
        {
            var TBL_BRUSERS_LIST = new List<TBL_BRUSERS>();
            try
            {
                TBL_BRUSERS_LIST = sBRSEntities.TBL_BRUSERS.Where(x => x.ISACTIVE == 1 && x.DEPARTMENT == "Branch").OrderBy(x => x.USERID).ToList();
                return TBL_BRUSERS_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic", "GetActiveBrUsersList");
                return TBL_BRUSERS_LIST;
            }
        }

        public List<TBL_USERROLE> GetActiveUserRolesList()
        {
            var TBL_USERROLE_LIST = new List<TBL_USERROLE>();
            try
            {
                TBL_USERROLE_LIST = sBRSEntities.TBL_USERROLE.Where(x => x.ISACTIVE == 1 & x.SYSTEMID == 2).OrderBy(x => x.ID).ToList();//DOCCAP systemID = 2

                return TBL_USERROLE_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic", "GetActiveUserRolesList");
                return TBL_USERROLE_LIST;
            }
        }

        public List<TBL_SITEMASTER> GetActiveBranchList()
        {
            var TBL_SITEMASTER_LIST = new List<TBL_SITEMASTER>();

            try
            {
                TBL_SITEMASTER_LIST = sBRSEntities.TBL_SITEMASTER.Where(x => x.ISACTIVE == 1).OrderBy(x => x.NAME).ToList();
                return TBL_SITEMASTER_LIST;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic", "GetActiveBranchList");
                return TBL_SITEMASTER_LIST;
            }
        }

        public List<UserAllocateDetail> GetRoleAccessDetByUser(int userId)
        {
            List<UserAllocateDetail> ListUserAllocate = new List<UserAllocateDetail>();
            try
            {
                List<TBL_BRANCHUSERALLOCATION> ListAllocate;
                var brsUser = sBRSEntities.TBL_BRUSERS.FirstOrDefault(x => x.ID == userId);
                // Check if userId contains only numeric characters
                if (brsUser != null)
                {
                    string userID = brsUser.ID.ToString();



                    ListAllocate = sBRSEntities.TBL_BRANCHUSERALLOCATION.Where(x => x.ISACTIVE == 1 && x.ISALLOCATE == 1 && x.USER_ID == userID).ToList();
                    ListUserAllocate.AddRange(ListAllocate.Select(item => new UserAllocateDetail
                    {
                        ID = Convert.ToInt32(item.ID),
                        USERID = item.USER_ID,
                        USERNAME = item.USER_NAME,
                        ROLENAME = item.WORK_CLASS,
                        BRANCHID = Convert.ToInt32(item.BRANCH_ID),
                        BRANCHNAME = GetBranchNameById(Convert.ToInt32(item.BRANCH_ID)),
                        BRANCHCODE = GetBranchCodeById(Convert.ToInt32(item.BRANCH_ID)),
                        ISACTIVE = Convert.ToInt32(item.ISACTIVE),
                        ISALLOCATE = Convert.ToInt32(item.ISALLOCATE)

                    }));

                }

                return ListUserAllocate;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic", "GetRoleAccessDetByUser");
                return ListUserAllocate;
            }
        }
        //public bool SaveUserRoleAllocate(List<UserAllocateDetail> AddedUserList, string CurrentUser, string CurrentLocation)
        //{
        //    try
        //    {
        //        using (var transaction = sBRSEntities.Database.BeginTransaction())
        //        {
        //            try
        //            {
        //                var tBL_BRANCHUSERALLOCATION = new TBL_BRANCHUSERALLOCATION();

        //                foreach (var item in AddedUserList)
        //                {
        //                    if (item.ID == 0)
        //                    {
        //                        tBL_BRANCHUSERALLOCATION = new TBL_BRANCHUSERALLOCATION
        //                        {
        //                            USER_ID = item.USERID,
        //                            USER_NAME = item.USERNAME,
        //                            WORK_CLASS = item.ROLEID.ToString(),
        //                            BRANCH_ID = item.BRANCHID,
        //                            ISACTIVE = item.ISACTIVE,
        //                            ISALLOCATE = item.ISALLOCATE,
        //                            STATUS = 0,
        //                            CREATEDLOCATION = CurrentLocation,
        //                            MODIFIEDBY = CurrentUser,
        //                            MODIFIEDDATETIME = DateTime.Now,
        //                            MODIFIEDLOCATION = CurrentLocation,
        //                            CREATEDBY = CurrentUser,
        //                            CREATEDDATETIME = DateTime.Now
        //                        };

        //                        sBRSEntities.TBL_BRANCHUSERALLOCATION.Add(tBL_BRANCHUSERALLOCATION);

        //                        try
        //                        {
        //                            sBRSEntities.SaveChanges();
        //                        }
        //                        catch (DbEntityValidationException ex)
        //                        {
        //                            foreach (var eve in ex.EntityValidationErrors)
        //                            {
        //                                foreach (var ve in eve.ValidationErrors)
        //                                {
        //                                    Logger.LogWriter(
        //                                        "ValidationError",
        //                                        new Exception($"Entity: {eve.Entry.Entity.GetType().Name}, Property: {ve.PropertyName}, Error: {ve.ErrorMessage}"),
        //                                        "UserAllocationCtrlLogic",
        //                                        "SaveUserRoleAllocate"
        //                                    );
        //                                }
        //                            }

        //                            throw; // Re-throw so transaction rollback happens
        //                        }

        //                    }
        //                }

        //                sBRSEntities.SaveChanges();
        //                transaction.Commit();
        //                return true;
        //            }
        //            catch (DbEntityValidationException ex)
        //            {
        //                foreach (var eve in ex.EntityValidationErrors)
        //                {
        //                    foreach (var ve in eve.ValidationErrors)
        //                    {
        //                        Logger.LogWriter(
        //                            "ValidationError",
        //                            new Exception($"Entity: {eve.Entry.Entity.GetType().Name}, Property: {ve.PropertyName}, Error: {ve.ErrorMessage}"),
        //                            "UserAllocationCtrlLogic",
        //                            "SaveUserRoleAllocate"
        //                        );
        //                    }
        //                }

        //                throw; // Re-throw so transaction rollback happens
        //            }

        //            catch (Exception ex)
        //            {
        //                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserAllocationCtrlLogic", "SaveUserRoleAllocate-Transaction");
        //                transaction.Rollback();
        //                return false;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserAllocationCtrlLogic", "SaveUserRoleAllocate");
        //        return false;
        //    }
        //}

        public bool SaveUserRoleAllocate(List<UserAllocateDetail> AddedUserList, string CurrentUser, string CurrentLocation)
        {
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        var tBL_BRANCHUSERALLOCATION = new TBL_BRANCHUSERALLOCATION();
                        foreach (var item in AddedUserList)
                        {
                            if (item.ID == 0)
                            {
                                var allocatedUser = sBRSEntities.TBL_BRANCHUSERALLOCATION.FirstOrDefault(x => x.USER_ID.ToLower() == item.USERID.ToLower());
                                if (allocatedUser != null)
                                {


                                    allocatedUser.WORK_CLASS = null;
                                    allocatedUser.BRANCH_ID = item.BRANCHID;
                                    allocatedUser.ISACTIVE = 1;
                                    allocatedUser.ISALLOCATE = 1;
                                    allocatedUser.STATUS = 0; //new
                                    allocatedUser.MODIFIEDBY = CurrentUser;
                                    allocatedUser.MODIFIEDDATETIME = DateTime.Now;
                                    allocatedUser.MODIFIEDLOCATION = CurrentLocation;

                                }
                                else
                                {
                                    tBL_BRANCHUSERALLOCATION = new TBL_BRANCHUSERALLOCATION
                                    {
                                        USER_ID = item.USERID,
                                        USER_NAME = item.USERNAME,
                                        WORK_CLASS = null,
                                        BRANCH_ID = item.BRANCHID,
                                        ISACTIVE = item.ISACTIVE,
                                        ISALLOCATE = item.ISALLOCATE,
                                        STATUS = 0, //new
                                        CREATEDLOCATION = CurrentLocation,
                                        MODIFIEDBY = CurrentUser,
                                        MODIFIEDDATETIME = DateTime.Now,
                                        MODIFIEDLOCATION = CurrentLocation,
                                        CREATEDBY = CurrentUser,
                                        CREATEDDATETIME = DateTime.Now

                                    };
                                    sBRSEntities.TBL_BRANCHUSERALLOCATION.Add(tBL_BRANCHUSERALLOCATION);
                                }


                            }
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserAllocationCtrlLogic", "SaveUserRoleAllocate-Transaction");
                        transaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserAllocationCtrlLogic", "SaveUserRoleAllocate");
                return false;
            }
        }

        public string GetBranchNameById(int branchId)
        {
            var itemEntity = new TBL_SITEMASTER();
            try
            {
                var tbl_sitemaster = sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == branchId).FirstOrDefault();
                if (tbl_sitemaster != null)
                {
                    return tbl_sitemaster.NAME;
                }
                return null;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic",
                                    "GetBranchNameById");
                throw;
            }
        }

        public string GetBranchCodeById(int branchId)
        {
            var itemEntity = new TBL_SITEMASTER();
            try
            {
                var tbl_sitemaster = sBRSEntities.TBL_SITEMASTER.Where(x => x.ID == branchId).FirstOrDefault();
                if (tbl_sitemaster != null)
                {
                    return tbl_sitemaster.SITECODE;
                }
                return null;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic",
                                    "GetBranchCodeById");
                throw;
            }
        }

        public bool RemoveRoleAllocateById(int CntcPId, string CurrentUser, string CurrentLocation)
        {
            try
            {
                var tBL_BRANCHUSERALLOCATION = sBRSEntities.TBL_BRANCHUSERALLOCATION.Where(x => x.ID == CntcPId).FirstOrDefault();
                tBL_BRANCHUSERALLOCATION.ISACTIVE = 0;
                tBL_BRANCHUSERALLOCATION.STATUS = 0;//edit
                tBL_BRANCHUSERALLOCATION.MODIFIEDBY = CurrentUser;
                tBL_BRANCHUSERALLOCATION.MODIFIEDLOCATION = CurrentLocation;
                tBL_BRANCHUSERALLOCATION.MODIFIEDDATETIME = DateTime.Now;
                sBRSEntities.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserAllocationCtrlLogic", "RemoveRoleAllocateById");
                return false; ;
            }
        }

        public struct UserAllocateDetail
        {
            public int ID { get; set; }
            public string USERID { get; set; }
            public string USERNAME { get; set; }
            public int ROLEID { get; set; }
            public string ROLENAME { get; set; }
            public int BRANCHID { get; set; }
            public string BRANCHNAME { get; set; }
            public string BRANCHCODE { get; set; }
            public int ISACTIVE { get; set; }
            public int ISALLOCATE { get; set; }
        }

    }
}
