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
    public class CompanyMasterCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public bool SaveCompany(int Id, string CompanyName, string BRNumber, string TelephoneNo, string Email, string Address, string Note, string CurrentUser, string CurrentLocation, int IsActive)
        {
            var datachange = string.Empty;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (Id==0)
                        {
                           var tblCompanyMaster = new TBL_COMPANYMASTER();

                            tblCompanyMaster = new TBL_COMPANYMASTER { NAME = CompanyName, BRN = BRNumber, TELEPHONENO = TelephoneNo, EMAIL = Email,ADDRESS=Address, NOTE=Note, CREATEDLOCATION = CurrentLocation,  MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME=DateTime.Now, ISACTIVE = IsActive, };

                            sBRSEntities.TBL_COMPANYMASTER.Add(tblCompanyMaster);
                            sBRSEntities.SaveChanges();
                            AuditTrail.UpdateAuditTrails("Company Master Data Saved",
                          "BRN:" + BRNumber + "; RecordId:" + tblCompanyMaster.ID + "; Table:TBL_COMPANYMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation,
                          CurrentUser, CurrentLocation);
                        }
                        else
                        {
                            var tblCompanyMaster = sBRSEntities.TBL_COMPANYMASTER.Find(Id);
                            if (tblCompanyMaster != null)
                            {
                                tblCompanyMaster.ISACTIVE = IsActive;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tblCompanyMaster.ISACTIVE + ": New-Val:" +
                                         IsActive + ";";
                                tblCompanyMaster.NAME = CompanyName;
                                datachange = datachange + "Field:NAME :Pre-Val:" + tblCompanyMaster.NAME + ": New-Val:" +
                                        CompanyName + ";";
                                tblCompanyMaster.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tblCompanyMaster.NOTE + ": New-Val:" +
                                       Note + ";";
                                tblCompanyMaster.TELEPHONENO = TelephoneNo;
                                datachange = datachange + "Field:TELEPHONENO :Pre-Val:" + tblCompanyMaster.TELEPHONENO + ": New-Val:" +
                                      TelephoneNo + ";";
                                tblCompanyMaster.BRN = BRNumber;
                                datachange = datachange + "Field:BRN :Pre-Val:" + tblCompanyMaster.BRN + ": New-Val:" +
                                      BRNumber + ";";
                                tblCompanyMaster.EMAIL = Email;
                                datachange = datachange + "Field:EMAIL :Pre-Val:" + tblCompanyMaster.EMAIL + ": New-Val:" +
                                    Email + ";";
                                tblCompanyMaster.ADDRESS = Address;
                                datachange = datachange + "Field:ADDRESS :Pre-Val:" + tblCompanyMaster.ADDRESS + ": New-Val:" +
                                   Address + ";";
                                tblCompanyMaster.CREATEDBY = CurrentUser;
                                tblCompanyMaster.CREATEDDATETIME = DateTime.Now;
                                tblCompanyMaster.CREATEDLOCATION = CurrentLocation;
                                tblCompanyMaster.MODIFIEDDATETIME = DateTime.Now;
                                tblCompanyMaster.MODIFIEDBY = CurrentUser;
                                tblCompanyMaster.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();
                                AuditTrail.UpdateAuditTrails("Comapany Master Data Changed",
                               "BRN:" + BRNumber + "; RecordId:" + tblCompanyMaster.ID + "; Table:TBL_BANKSLIPMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange, CurrentUser, CurrentLocation);
                            }
                           


                        }

                      
                     
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "CompanyMasterCtrlLogic", "SaveCompany-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "CompanyMasterCtrlLogic", "SaveCompany");
                return false;
            }
        }


        public TBL_COMPANYMASTER GetCompanyDetail()
        {
            var tbl_CompanyMaster = new TBL_COMPANYMASTER();
            try
            {
                tbl_CompanyMaster = sBRSEntities.TBL_COMPANYMASTER.Where(x => x.ISACTIVE == 1).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "CompanyMasterCtrlLogic", "GetCompanyDetail");
            }
            return tbl_CompanyMaster;
        }
    }
}
