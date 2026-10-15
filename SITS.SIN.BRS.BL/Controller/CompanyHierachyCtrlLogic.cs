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
    public class CompanyHierachyCtrlLogic
    {
        SBRSEntities entities = new SBRSEntities();

        //public bool CheckUserPermission(string user_id)
        //{
           
        //    //var result =  entities.TBL_BMS_USER_MODULE_ACCESS.Join(entities.TBL_BMS_MODULE_ACCESS, x => x.ACCESS_ROLE_ID, y => y.ACCESS_ROLE_ID, (x, y) => new
        //    //{
        //    //    x.USER_ID,
        //    //    x.IS_ALLOCATE,
        //    //    y.IS_EDIT,
        //    //    y.SYSTEM_MODULE_ID
        //    //}).Where(x => x.IS_ALLOCATE == 1 && x.SYSTEM_MODULE_ID == 1 && x.USER_ID == user_id && x.IS_EDIT == 1).ToList();

        //    //if(result.Count() != 0)
        //    //{
        //    //    return true;
        //    //}
        //    //else
        //    //{
        //    //    return false;
        //    //}
        //}
        public IQueryable<object> GetAllBranchMaster()
        {
            IQueryable<object> TBL_BMS_BRANCH_MASTER_List = null;

            try
            {
                //entities.Configuration.ProxyCreationEnabled = false;
                TBL_BMS_BRANCH_MASTER_List = entities.TBL_SITEMASTER.AsQueryable();
                

                return TBL_BMS_BRANCH_MASTER_List;
            }
            catch (Exception ex)
            {
                //Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AreaMasterCtrlLogic", "GetAllAraeMaster");
                return TBL_BMS_BRANCH_MASTER_List;
            }
        }

        public TBL_SITEMASTER UpdateBranchDetails(int id, string Address, string telephone1, string telephone2, string email, string manger, string remarks, string user, string location)
        {
            TBL_SITEMASTER tBL_BMS_BRANCH = new TBL_SITEMASTER();
            tBL_BMS_BRANCH = entities.TBL_SITEMASTER.Where(x => x.ID == id).FirstOrDefault();
            string p_value = "";
            using (var Audit = new AuditTrial1())
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(tBL_BMS_BRANCH);
                p_value = Audit.SystemLogging(json);
            }

            if (tBL_BMS_BRANCH != null)
            {
                tBL_BMS_BRANCH.ADDRESS = Address;
                tBL_BMS_BRANCH.TELEPHONE1 = telephone1;
                tBL_BMS_BRANCH.TELEPHONE2 = telephone2;
                tBL_BMS_BRANCH.BRANCHMEMAIL = email;
                tBL_BMS_BRANCH.MANAGERID = manger;
                tBL_BMS_BRANCH.NOTE = remarks;
                tBL_BMS_BRANCH.MODIFIEDDATETIME = DateTime.UtcNow;
                tBL_BMS_BRANCH.MODIFIEDBY = user;
                tBL_BMS_BRANCH.MODIFIEDLOCATION = location;
                entities.Configuration.AutoDetectChangesEnabled = true;
                entities.Entry(tBL_BMS_BRANCH).State = System.Data.Entity.EntityState.Modified;

                using (var Audit = new AuditTrial1())
                {
                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(tBL_BMS_BRANCH);
                    String n_value = Audit.SystemLogging(json);
                    Audit.UpdateAuditTrailsWithPreviousValues("Update Site Master", p_value, n_value, user, location);
                }
            }

            //List<TBL_BMS_USER_ALLOCATION> tBL_BMS_USER_ALLOCATION = new List<TBL_BMS_USER_ALLOCATION>();

            //tBL_BMS_USER_ALLOCATION = entities.TBL_BMS_USER_ALLOCATION.Where(x => x.BRANCH_ID == id).ToList();

            //if (tBL_BMS_USER_ALLOCATION != null)
            //{
            //    foreach (var item in tBL_BMS_USER_ALLOCATION)
            //    {
            //        item.ISALLOCATE = 0;
            //        item.MODIFIED_DATETIME = DateTime.Now;
            //        item.MODIFIED_LOCATION = location;
            //        item.MODIFIED_USER = user;

            //    }
            //    entities.SaveChanges();
            //}
            entities.SaveChanges();
            return tBL_BMS_BRANCH;
        }

        //public IQueryable<object> GetAllUsersList(string text)
        //{
            //IQueryable<object> TBL_BMS_USER_ALLOCATION_List = null;    

            //try
            //{
                //if (text.ToUpper() == "SINGER SRILANKA PLC")
                //{                
                //        TBL_BMS_USER_ALLOCATION_List = entities.TBL_BMS_USER_ALLOCATION.Where(x => x.COMPANY_ID == 1 && x.ISALLOCATE == 1)
                //        .Select(g => new {
                //            g.USER_NAME,
                //            g.WORK_CLASS,
                //            Type = "Company"
                //        })
                //        .AsQueryable();
                   
                //}
               

                //var branch = entities.TBL_BMS_BRANCH.FirstOrDefault(x => x.BRANCH_NAME == text);

                //if (branch != null)
                //{
                //    TBL_BMS_USER_ALLOCATION_List = entities.TBL_BMS_USER_ALLOCATION.Where(x => x.BRANCH_ID == branch.ID && x.ISALLOCATE == 1)
                //    .Select(g => new {
                //        g.USER_NAME,
                //        g.WORK_CLASS,
                //        Type = "Branch - " + branch.BRANCH_CODE
                //    })
                //    .AsQueryable();
                //}


                //var channel = entities.TBL_BMS_CHANNEL.FirstOrDefault(x => x.CHANNEL_NAME == text);

                //if (channel != null)
                //{
                //    TBL_BMS_USER_ALLOCATION_List = entities.TBL_BMS_USER_ALLOCATION.Where(x => x.CHANNEL_ID == channel.ID && x.ISALLOCATE == 1)
                //    .Select(g => new {

                //        g.USER_NAME,
                //        g.WORK_CLASS,
                //        Type = "Channel - " + channel.CHANNEL_CODE
                //    })
                //    .AsQueryable();
                //}

                //var area = entities.TBL_BMS_AREA.FirstOrDefault(x => x.AREA_NAME == text);

                //if (area != null)
                //{
                //    TBL_BMS_USER_ALLOCATION_List = entities.TBL_BMS_USER_ALLOCATION.Where(x => x.AREA_ID == area.ID && x.ISALLOCATE == 1)
                //    .Select(g => new {

                //        g.USER_NAME,
                //        g.WORK_CLASS,
                //        Type = "Area - " + area.AREA_CODE
                //    })
                //    .AsQueryable();
                //}

                //var district = entities.TBL_BMS_DISTRICT.FirstOrDefault(x => x.DISTRICT_NAME == text);

                //if (district != null)
                //{
                //    TBL_BMS_USER_ALLOCATION_List = entities.TBL_BMS_USER_ALLOCATION.Where(x => x.DISTRICT_ID == district.ID && x.ISALLOCATE == 1)
                //   .Select(g => new {

                //       g.USER_NAME,
                //       g.WORK_CLASS,
                //       Type = "District - " + district.DISTRICT_CODE
                //   })
                //   .AsQueryable();
                //}
               

                //return TBL_BMS_USER_ALLOCATION_List;
        //    }
        //    catch (Exception ex)
        //    {
        //        return TBL_BMS_USER_ALLOCATION_List;
        //    }
        //}
    }
}
