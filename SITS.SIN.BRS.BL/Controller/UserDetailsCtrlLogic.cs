using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserDetailsCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public bool SaveUser(int ID, string UserId, string IfsUserName, string FirstName, string LastName, string ContactNo, string Email, string Department, string Designation, int IsActive, string CurrentUser, string CurrentLocation, DateTime? ExpDate)
        {
            // var datachange = string.Empty;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (ID == 0)
                        {
                            var tblBrUsers = new TBL_BRUSERS();

                            tblBrUsers = new TBL_BRUSERS
                            {
                                USERID = UserId?.Trim(),
                                IFSUSERNAME = IfsUserName?.Trim(),
                                FIRSTNAME = FirstName?.Trim(),
                                LASTNAME = LastName?.Trim(),
                                CONTACTNO = ContactNo?.Trim(),
                                EMAIL = Email?.Trim(),
                                DEPARTMENT = Department?.Trim(),
                                DESIGNATION = Designation?.Trim(),
                                ISACTIVE = IsActive,
                                CREATEDLOCATION = CurrentLocation,
                                MODIFIEDBY = CurrentUser,
                                MODIFIEDDATETIME = DateTime.Now,
                                MODIFIEDLOCATION = CurrentLocation,
                                CREATEDBY = CurrentUser,
                                CREATEDDATETIME = DateTime.Now,
                                STATUS = 0,//new
                                EXPIRATIONDATE = ExpDate
                            };
                            sBRSEntities.TBL_BRUSERS.Add(tblBrUsers);
                            sBRSEntities.SaveChanges();
                        }
                        else
                        {
                            var tblBrUsers = sBRSEntities.TBL_BRUSERS.Find(ID);

                            if (tblBrUsers != null)
                            {
                                tblBrUsers.IFSUSERNAME = IfsUserName?.Trim();
                                //  datachange = datachange + "Field:IFSUSERNAME :Pre-Val:" + tblBrUsers.IFSUSERNAME + ": New-Val:" + IfsUserName.Trim() + ";";
                                tblBrUsers.FIRSTNAME = FirstName?.Trim();
                                //  datachange = datachange + "Field:FIRSTNAME :Pre-Val:" + tblBrUsers.FIRSTNAME + ": New-Val:" + FirstName.Trim() + ";";
                                tblBrUsers.LASTNAME = LastName?.Trim();
                                //   datachange = datachange + "Field:LASTNAME :Pre-Val:" + tblBrUsers.LASTNAME + ": New-Val:" + LastName.Trim() + ";";
                                tblBrUsers.CONTACTNO = ContactNo?.Trim();
                                //   datachange = datachange + "Field:CONTACTNO :Pre-Val:" + tblBrUsers.CONTACTNO + ": New-Val:" + ContactNo.Trim() + ";";
                                tblBrUsers.EMAIL = Email?.Trim();
                                //  datachange = datachange + "Field:EMAIL :Pre-Val:" + tblBrUsers.EMAIL + ": New-Val:" + Email.Trim() + ";";
                                tblBrUsers.DEPARTMENT = Department?.Trim();
                                //  datachange = datachange + "Field:DEPARTMENT :Pre-Val:" + tblBrUsers.DEPARTMENT + ": New-Val:" + Department.Trim() + ";";
                                tblBrUsers.DESIGNATION = Designation?.Trim();
                                //  datachange = datachange + "Field:DESIGNATION :Pre-Val:" + tblBrUsers.DESIGNATION + ": New-Val:" + Designation.Trim() + ";";
                                tblBrUsers.ISACTIVE = IsActive;
                                //   datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tblBrUsers.ISACTIVE + ": New-Val:" + IsActive + ";";

                                tblBrUsers.MODIFIEDDATETIME = DateTime.Now;
                                tblBrUsers.MODIFIEDBY = CurrentUser;
                                tblBrUsers.MODIFIEDLOCATION = CurrentLocation;
                                tblBrUsers.STATUS = 1;//edit
                                tblBrUsers.EXPIRATIONDATE = ExpDate;
                                sBRSEntities.SaveChanges();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserDetailsCtrlLogic", "SaveUser-Transaction");
                        transaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserDetailsCtrlLogic", "SaveUser");
                return false;
            }
        }

        public bool CheckUserExists(string UserId)
        {
            try
            {
                return sBRSEntities.TBL_BRUSERS.Any(u => u.USERID.ToLower() == UserId.Trim().ToLower());
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "UserDetailsCtrlLogic", "CheckUserExists");
                throw;
            }

        }



        public TBL_BRUSERS GetUserDatailsByUserId(string userId)
        {
            var itemEntity = new TBL_BRUSERS();
            try
            {
                var tbl_brusers = sBRSEntities.TBL_BRUSERS.Where(x => x.USERID.ToLower() == userId.ToLower()).FirstOrDefault();
                if (tbl_brusers != null)
                {
                    itemEntity.ID = tbl_brusers.ID;
                    itemEntity.USERID = tbl_brusers.USERID;
                    itemEntity.FIRSTNAME = tbl_brusers.FIRSTNAME;
                    itemEntity.LASTNAME = tbl_brusers.LASTNAME;
                    itemEntity.IFSUSERNAME = tbl_brusers.IFSUSERNAME;
                    itemEntity.CONTACTNO = tbl_brusers.CONTACTNO;
                    itemEntity.EMAIL = tbl_brusers.EMAIL;
                    itemEntity.DEPARTMENT = tbl_brusers.DEPARTMENT;
                    itemEntity.DESIGNATION = tbl_brusers.DESIGNATION;
                    itemEntity.ISACTIVE = tbl_brusers.ISACTIVE;
                    itemEntity.EXPIRATIONDATE = tbl_brusers.EXPIRATIONDATE;
                }

                return itemEntity;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserDetailsCtrlLogic",
                    "GetUserDatailsByUserId");
                throw;
            }
        }
    }
}
