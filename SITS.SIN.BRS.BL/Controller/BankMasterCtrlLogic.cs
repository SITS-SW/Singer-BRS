using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class BankMasterCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();
        public List<TBL_BANKMASTER> GetAllBankMaster()
        {


            var BankMasterList = new List<TBL_BANKMASTER>();
            try
            {


                BankMasterList = sBRSEntities.TBL_BANKMASTER.ToList();
                return BankMasterList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetAllBankMaster");
                return BankMasterList;
            }
        }

        public List<TBL_INTERESTMONTHS> GetMonthList()
        {


            var tBL_INTERESTMONTHSList = new List<TBL_INTERESTMONTHS>();
            try
            {


                tBL_INTERESTMONTHSList = sBRSEntities.TBL_INTERESTMONTHS.Where(x => x.ISACTIVE == 1).ToList();
                return tBL_INTERESTMONTHSList.OrderBy(x => x.MONTHS).ToList();
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetAllBankMaster");
                return tBL_INTERESTMONTHSList;
            }
        }

        public List<TBL_BANKCONTACTPERSON> GetContactPersonList(int bankId)
        {


            var tblBANKCONTACTPERSONList = new List<TBL_BANKCONTACTPERSON>();
            try
            {


                tblBANKCONTACTPERSONList = sBRSEntities.TBL_BANKCONTACTPERSON.Where(x => x.BANKMASTERID == bankId && x.ISACTIVE == 1).ToList();
                return tblBANKCONTACTPERSONList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetContactPersonList");
                return tblBANKCONTACTPERSONList;
            }
        }

        public List<InsFeeList> GetInfeeList(int bankId)
        {


            var tBL_BANKINFREEMONDETListTB = new List<TBL_BANKINFREEMONDET>();
            var tBL_BANKINFREEMONDETList = new List<InsFeeList>();
            try
            {


                tBL_BANKINFREEMONDETListTB = sBRSEntities.TBL_BANKINFREEMONDET.Where(x => x.BANKMASTERID == bankId && x.ISACTIVE == 1).ToList();
                if (tBL_BANKINFREEMONDETListTB.Count> 0)
                {
                    foreach (var item in tBL_BANKINFREEMONDETListTB)
                    {
                        var isfeeItem = new InsFeeList();
                        isfeeItem.ID = item.ID;
                        isfeeItem.BANKMASTERID = Convert.ToDecimal( item.BANKMASTERID);
                        isfeeItem.INFREEMONTHS = Convert.ToDecimal(item.INFREEMONTHS);
                        isfeeItem.SMOTCRATE = Convert.ToDecimal(item.SMOTCRATE);
                        isfeeItem.SPOTCRATE = Convert.ToDecimal(item.SPOTCRATE);
                        isfeeItem.SHOCRATE = Convert.ToDecimal(item.SHOCRATE);
                        isfeeItem.SHOTCRATE = Convert.ToDecimal(item.SHOTCRATE);
                        isfeeItem.SMOCRATE = Convert.ToDecimal(item.SMOCRATE);



                        isfeeItem.STARTDATE = Convert.ToDateTime(item.STARTDAT).ToString("yyyy-MM-dd");
                        isfeeItem.ENDDATE = Convert.ToDateTime(item.ENDDATE).ToString("yyyy-MM-dd");
                        tBL_BANKINFREEMONDETList.Add(isfeeItem);
                    }
                    
    }
                return tBL_BANKINFREEMONDETList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetContactPersonList");
                return tBL_BANKINFREEMONDETList;
            }
        }

        public List<TBL_BANKCONTACTPERSON> InitializeContactPersonList()
        {


            var tBL_BANKCONTACTPERSONList = new List<TBL_BANKCONTACTPERSON>();
            try
            {


                tBL_BANKCONTACTPERSONList = sBRSEntities.TBL_BANKCONTACTPERSON.Where(x => x.ID == 0).ToList();
                return tBL_BANKCONTACTPERSONList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "InitializeContactPersonList");
                return tBL_BANKCONTACTPERSONList;
            }
        }

        public TBL_BANKMASTER GetBankDetailById(int DetailId)
        {


            var tBL_BANKMASTER = new TBL_BANKMASTER();
            try
            {
                // eKREntities.Configuration.ProxyCreationEnabled = false;
                tBL_BANKMASTER = sBRSEntities.TBL_BANKMASTER.Where(x => x.ID == DetailId).FirstOrDefault();

                return tBL_BANKMASTER;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetBankDetailById");
                return tBL_BANKMASTER;
            }
        }


        public bool RemoveInFeeById(int InFeeId)
        {
            try
            {

                // eKREntities.Configuration.ProxyCreationEnabled = false;
                var tBL_INTERESTMONTHS = sBRSEntities.TBL_BANKINFREEMONDET.Where(x => x.ID == InFeeId).FirstOrDefault();
                tBL_INTERESTMONTHS.ISACTIVE = 0;
                sBRSEntities.SaveChanges();
                //var month = tBL_INTERESTMONTHS.INFREEMONTHS;
                //var MxInFeeItem = sBRSEntities.TBL_BANKINFREEMONDET.Where(x => x.ISACTIVE == 1 && x.INFREEMONTHS == month).Max(x => x.ID);
                //var tblMaxItem = sBRSEntities.TBL_BANKINFREEMONDET.Find(MxInFeeItem);
                //if (tblMaxItem != null)
                //{
                //    tblMaxItem.ENDDATE = Convert.ToDateTime("9999-12-31");
                //}
                //sBRSEntities.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "RemoveInFeeById");
                return false;
            }
        }
        public bool RemovePersonById(int CntcPId)
        {
            try
            {

                // eKREntities.Configuration.ProxyCreationEnabled = false;
                var tBL_BANKCONTACTPERSON = sBRSEntities.TBL_BANKCONTACTPERSON.Where(x => x.ID == CntcPId).FirstOrDefault();
                tBL_BANKCONTACTPERSON.ISACTIVE = 0;
                sBRSEntities.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "BankMasterCtrlLogic", "GetBankDetailById");
                return false;
            }
        }
        public string CheckNSaveBankMaster(int ID, string BankCode, string GLCode, int IsActive, string AccNo)
        {
            string Status = "";
            try
            {
                if (IsActive == 1)
                {
                    var BankCodeList = new List<TBL_BANKMASTER>();
                    var BankGLCodeList = new List<TBL_BANKMASTER>();
                    var AccountNoList = new List<TBL_BANKMASTER>();
                    if (ID == 0)
                    {
                        BankCodeList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.BANKCODE == BankCode).ToList();
                        BankGLCodeList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.GLCODE == GLCode).ToList();
                        AccountNoList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.ACCOUNTNO == AccNo).ToList();
                    }
                    else
                    {

                        BankCodeList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.BANKCODE == BankCode && x.ID != ID).ToList();
                        BankGLCodeList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.GLCODE == GLCode && x.ID != ID).ToList();
                        AccountNoList = sBRSEntities.TBL_BANKMASTER.Where(x => x.ISACTIVE == 1 && x.ACCOUNTNO == AccNo && x.ID != ID).ToList();
                    }
                    if (BankGLCodeList != null)
                    {
                        if (BankGLCodeList.Count == 0)
                        {
                            Status = "";
                        }
                        else
                        {
                            Status = "GLCodeDuplicate";
                            return Status;
                        }

                    }
                    if (BankCodeList != null)
                    {
                        if (BankCodeList.Count == 0)
                        {
                            Status = "";
                        }
                        else
                        {
                            Status = "BankCodeDuplicate";
                            return Status;
                        }

                    }

                    if (AccountNoList != null)
                    {
                        if (AccountNoList.Count == 0)
                        {
                            Status = "";
                        }
                        else
                        {
                            Status = "AccNoDuplicate";
                            return Status;
                        }

                    }
                    return Status;
                }
                return Status;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "FiscalYearCtrlLogic", "SaveFiscalYear");
                return Status = "error";
            }
        }


        public bool SaveBankMaster(int Id, string BankCode, string BankName, string BShortCode, string BShortName, string GLCode, string AccountNo, string Branch, string Address, string Note, string CurrentUser, string CurrentLocation, int IsActive,int IsHpAcc, List<TBL_BANKCONTACTPERSON> CPList,List<InsFeeList> INFEEList)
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
                            var tBL_BANKMASTER = new TBL_BANKMASTER();

                            tBL_BANKMASTER = new TBL_BANKMASTER { BANKCODE = BankCode, NAME = BankName, BANKSHORTCODE = BShortCode, SHORTNAME = BShortName, GLCODE = GLCode, ACCOUNTNO = AccountNo, BRANCH = Branch, ADDRESS = Address, NOTE = Note, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive ,ISHPACC= IsHpAcc };

                            sBRSEntities.TBL_BANKMASTER.Add(tBL_BANKMASTER);
                            sBRSEntities.SaveChanges();
                            var tBL_BANKCONTACTPERSON = new TBL_BANKCONTACTPERSON();
                            var tBL_BANKINFREEMONDET = new TBL_BANKINFREEMONDET();

                            if (CPList.Count>0)
                            {
                                foreach (TBL_BANKCONTACTPERSON item in CPList)
                                {
                                    tBL_BANKCONTACTPERSON = new TBL_BANKCONTACTPERSON { NAME = item.NAME, TELEPHONENO = item.TELEPHONENO, EMAIL = item.EMAIL, BANKMASTERID = tBL_BANKMASTER.ID, NOTE = item.NOTE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive };
                                    sBRSEntities.TBL_BANKCONTACTPERSON.Add(tBL_BANKCONTACTPERSON);
                                }
                            }

                            if (INFEEList.Count > 0)
                            {
                                foreach (var item in INFEEList)
                                {
                                    tBL_BANKINFREEMONDET = new TBL_BANKINFREEMONDET { INFREEMONTHS = item.INFREEMONTHS, SHOCRATE = item.SHOCRATE, SHOTCRATE = item.SHOTCRATE, BANKMASTERID = tBL_BANKMASTER.ID, SMOCRATE = item.SMOCRATE, SMOTCRATE = item.SMOTCRATE, SPOCRATE = item.SPOCRATE, SPOTCRATE = item.SPOTCRATE, STARTDAT=Convert.ToDateTime(item.STARTDATE) ,ENDDATE= Convert.ToDateTime(item.ENDDATE),CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive };
                                    sBRSEntities.TBL_BANKINFREEMONDET.Add(tBL_BANKINFREEMONDET);
                                }
                            }

                           
                            AuditTrail.UpdateAuditTrails("Bank Master Data Saved",
                                 "BankCode:" + BankCode + "; RecordId:" + tBL_BANKMASTER.ID + "; Table:TBL_BANKMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation, CurrentUser, CurrentLocation);

                        }
                        else
                        {
                            var tBL_BANKMASTER = sBRSEntities.TBL_BANKMASTER.Find(Id);
                            if (tBL_BANKMASTER != null)
                            {
                                tBL_BANKMASTER.BANKCODE = BankCode;
                                datachange = datachange + "Field:BANKCODE :Pre-Val:" + tBL_BANKMASTER.BANKCODE + ": New-Val:" +
                                           BankCode + ";";
                                tBL_BANKMASTER.NAME = BankName;
                                datachange = datachange + "Field:NAME :Pre-Val:" + tBL_BANKMASTER.NAME + ": New-Val:" +
                                           BankName + ";";
                                tBL_BANKMASTER.BANKSHORTCODE = BShortCode;
                                datachange = datachange + "Field:BANKSHORTCODE :Pre-Val:" + tBL_BANKMASTER.BANKSHORTCODE + ": New-Val:" +
                                          BShortCode + ";";
                                tBL_BANKMASTER.SHORTNAME = BShortName;
                                datachange = datachange + "Field:SHORTNAME :Pre-Val:" + tBL_BANKMASTER.SHORTNAME + ": New-Val:" +
                                          BShortName + ";";
                                tBL_BANKMASTER.GLCODE = GLCode;
                                datachange = datachange + "Field:GLCODE :Pre-Val:" + tBL_BANKMASTER.GLCODE + ": New-Val:" +
                                          GLCode + ";";
                                tBL_BANKMASTER.ACCOUNTNO = AccountNo;
                                datachange = datachange + "Field:ACCOUNTNO :Pre-Val:" + tBL_BANKMASTER.ACCOUNTNO + ": New-Val:" +
                                        AccountNo + ";";
                                tBL_BANKMASTER.BRANCH = Branch;
                                datachange = datachange + "Field:BRANCH :Pre-Val:" + tBL_BANKMASTER.BRANCH + ": New-Val:" +
                                        Branch + ";";
                                tBL_BANKMASTER.ADDRESS = Address;
                                datachange = datachange + "Field:ADDRESS :Pre-Val:" + tBL_BANKMASTER.ADDRESS + ": New-Val:" +
                                       Address + ";";
                                tBL_BANKMASTER.ISACTIVE = IsActive;
                                tBL_BANKMASTER.ISHPACC = IsHpAcc;
                                datachange = datachange + "Field:ISACTIVE :Pre-Val:" + tBL_BANKMASTER.ISACTIVE + ": New-Val:" +
                                     IsActive + ";";
                                tBL_BANKMASTER.NOTE = Note;
                                datachange = datachange + "Field:NOTE :Pre-Val:" + tBL_BANKMASTER.NOTE + ": New-Val:" +
                                     Note + ";";
                                tBL_BANKMASTER.MODIFIEDDATETIME = DateTime.Now;
                                tBL_BANKMASTER.MODIFIEDBY = CurrentUser;
                                tBL_BANKMASTER.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();
                                var tBL_BANKCONTACTPERSON = new TBL_BANKCONTACTPERSON();
                                var tBL_BANKINFREEMONDET = new TBL_BANKINFREEMONDET();
                                if (CPList.Count>0)
                                {
                                    foreach (TBL_BANKCONTACTPERSON CPitem in CPList)
                                    {

                                        if (CPitem.ID == 0)
                                        {
                                            tBL_BANKCONTACTPERSON = new TBL_BANKCONTACTPERSON { NAME = CPitem.NAME, TELEPHONENO = CPitem.TELEPHONENO, EMAIL = CPitem.EMAIL, BANKMASTERID = tBL_BANKMASTER.ID, NOTE = CPitem.NOTE, CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive };
                                            sBRSEntities.TBL_BANKCONTACTPERSON.Add(tBL_BANKCONTACTPERSON);
                                        }
                                    }
                                }

                                if (INFEEList.Count>0)
                                {
                                    foreach (var item in INFEEList)
                                    {
                                        if (item.ID == 0)
                                        {
                                            tBL_BANKINFREEMONDET = new TBL_BANKINFREEMONDET { INFREEMONTHS = item.INFREEMONTHS, SHOCRATE = item.SHOCRATE, SHOTCRATE = item.SHOTCRATE, BANKMASTERID = tBL_BANKMASTER.ID, SMOCRATE = item.SMOCRATE, SMOTCRATE = item.SMOTCRATE, SPOCRATE = item.SPOCRATE, SPOTCRATE = item.SPOTCRATE, STARTDAT = Convert.ToDateTime(item.STARTDATE), ENDDATE = Convert.ToDateTime(item.ENDDATE), CREATEDLOCATION = CurrentLocation, MODIFIEDBY = CurrentUser, MODIFIEDDATETIME = DateTime.Now, MODIFIEDLOCATION = CurrentLocation, CREATEDBY = CurrentUser, CREATEDDATETIME = DateTime.Now, ISACTIVE = IsActive };
                                            sBRSEntities.TBL_BANKINFREEMONDET.Add(tBL_BANKINFREEMONDET);
                                        }
                                        else
                                        {
                                            var tBL_BANKINFREEMONDT = sBRSEntities.TBL_BANKINFREEMONDET.Find(item.ID);
                                            if (tBL_BANKINFREEMONDT != null)
                                            {
                                                tBL_BANKINFREEMONDT.ENDDATE = Convert.ToDateTime(item.ENDDATE);
                                            }
                                        }
                                    }
                                }
                               


                                AuditTrail.UpdateAuditTrails("Bank Master Data Changed",
                                  "BankCode:" + BankCode + "; RecordId:" + tBL_BANKMASTER.ID + "; Table:TBL_BANKMASTER" + "UserId:" + CurrentUser + "; Department:" + CurrentLocation + ";Data Changes :" + datachange,
                                  CurrentUser, CurrentLocation);
                            }


                        }
                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankMasterCtrlLogic", "SaveBankMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "BankMasterCtrlLogic", "SaveBankMaster");
                return false;
            }
        }
    }
}
public struct InsFeeList
{

    public decimal ID { get; set; }
    public decimal BANKMASTERID { get; set; }
    public decimal INFREEMONTHS { get; set; }
    public decimal SPOCRATE { get; set; }
    public decimal SMOTCRATE { get; set; }
    public decimal SPOTCRATE { get; set; }
    public decimal SHOCRATE { get; set; }
    public decimal SHOTCRATE { get; set; }
    public decimal SMOCRATE { get; set; }
    public string STARTDATE { get; set; }
    public string ENDDATE { get; set; }
}