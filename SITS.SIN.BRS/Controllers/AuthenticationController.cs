using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SITS.LDAP.Services;
using SITS.SIN.BRS.DA;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Web.Script.Serialization;
using System.Security.Claims;
using SITS.SIN.BRS.Utility.Utility;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using SITS.SIN.BRS.Helper;
using Oracle.DataAccess.Client;
using Novell.Directory.Ldap;
using System.DirectoryServices;
using System.DirectoryServices.Protocols;
using System.Net;
using System.Collections;
using SITS.Services.Ldap;
using System.Security.Cryptography;
using System.Text;

namespace SITS.SIN.BRS.Controllers
{
    public class DeserilaizeHelp
    {
        public string type { get; set; }
        public string value { get; set; }
    }

    public class AuthenticationController : Controller
    {
        RunLdap runLdap = new RunLdap();
        UserAllocationCtrlLogic userAllocationCtrlLogic = new UserAllocationCtrlLogic();
        AuthenticationCRTLLogic authenticationCRTLLogic = new AuthenticationCRTLLogic();
        UserPasswordCtrlLogic userPasswordCtrlLogic = new UserPasswordCtrlLogic();
        // GET: Authentication
        public ActionResult Index()
        {
            //try
            //{
            //    string const2 =
            //    "SERVER=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST =10.0.0.167)(PORT=1521))(CONNECT_DATA=(SID=Developm)));uid=BRAER;pwd=BRAERP;";
            //    string constr = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=10.0.0.167)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=Development)));User Id=BRAERP;Password=BRAERP;";

            //    string queryString = "SELECT * FROM INFO_SERVICES_RPV";
            //    using (OracleConnection connection = new OracleConnection(constr))
            //    {

            //        OracleCommand command = new OracleCommand(queryString, connection);
            //        connection.Open();
            //        OracleDataReader reader;
            //        reader = command.ExecuteReader();





            //        // Always call Read before accessing data.
            //        while (reader.Read())
            //        {
            //            object CASH_BOOK_ID = !DBNull.Value.Equals(reader["S1"]) ? reader["S1"].ToString() : string.Empty;
            //        }

            //        // Always call Close when done reading.
            //        reader.Close();
            //    }
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e);
            //    throw;
            //}
            return View();
        }

        public JsonResult GetBaseUrl()
        {
            try
            {
                var baseurl = ConfigurationManager.AppSettings["IISApp"];
                return Json(baseurl, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.Controllers", e, "AuthenticationController", "GetBaseUrl");
                return Json("/", JsonRequestBehavior.AllowGet);
            }
        }
        public struct Employee
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string EmployeeType { get; set; }
            public string Email { get; set; }
            public string MobileNo { get; set; }
            public string Department { get; set; }
            public string UserId { get; set; }
        }
        public class EmployeeDoc
        {
            public string Name { get; set; }
            public string EmployeeType { get; set; }
            public string LastName { get; set; }
            public string BranchID { get; set; }
            public string UserId { get; set; }
            public string BranchCode { get; set; }
            public string BranchName { get; set; }
            public string HierachyID { get; set; }
            public string Email { get; set; }
            public string Department { get; set; }
            public string MobileNo { get; set; }
            public string FirstName { get; set; }
            public bool IsAuthenticated { get; set; }
            public List<string> Permissions { get; set; } = new List<string>();
            public string SysMessage { get; set; }
        }



        public JsonResult ValidateUser(string UserName, string Password)
        {

            try
            {
                //pds  List<LdapEntry> users = runLdap.getAlluserlist("sdf");
                var IsAutenticated = runLdap.ValidateCredentials(UserName, Password);
                //var fvgxfvg = runLdap.getAlluserlist("");
                ////var sBRSEntities = new SBRSEntities();
                Employee employee = new Employee();

                //test only when user management goes live uncomment if (IsAutenticated && isActiveUser)
                // var isActiveUser = authenticationCRTLLogic.IsActiveUser(UserName);
                if (IsAutenticated)
                {

                    var userDetails = runLdap.getUserdetails(UserName);
                    var Detaillist = JsonConvert.DeserializeObject<List<DeserilaizeHelp>>(userDetails);
                    employee.EmployeeType = Detaillist.Where(x => x.type.ToLower() == "employeetype").FirstOrDefault().value.ToString();
                    employee.FirstName = Detaillist.Where(x => x.type.ToLower() == "cn").FirstOrDefault().value.ToString();
                    employee.LastName = Detaillist.Where(x => x.type.ToLower() == "sn").FirstOrDefault().value.ToString();
                    employee.Email = Detaillist.Where(x => x.type.ToLower() == "mail").FirstOrDefault().value.ToString();
                    employee.Department = Detaillist.Where(x => x.type.ToLower() == "departmentnumber").FirstOrDefault().value.ToString();
                    employee.MobileNo = Detaillist.Where(x => x.type.ToLower() == "mobile").FirstOrDefault().value.ToString();
                    employee.UserId = Detaillist.Where(x => x.type.ToLower() == "uid").FirstOrDefault().value.ToString();
                    if (employee.EmployeeType != "Branch")
                    {



                        if (!string.IsNullOrEmpty(employee.EmployeeType) && !string.IsNullOrEmpty(employee.UserId) && !string.IsNullOrEmpty(employee.Department))
                        {
                            var ident = new ClaimsIdentity(
                                new[]
                                {

                            new Claim(ClaimTypes.NameIdentifier, employee.UserId),
                            new Claim(
                                "http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider",
                                "ASP.NET Identity", "http://www.w3.org/2001/XMLSchema#string"),
                            new Claim(ClaimTypes.Name,employee.FirstName),
                            new Claim(ClaimTypes.Role, employee.EmployeeType),
                            new Claim("EmployeeType", employee.EmployeeType),
                            new Claim("FirstName", employee.FirstName),
                            new Claim("LastName", employee.LastName),
                            new Claim("Email", employee.Email),
                            new Claim("Department", employee.Department),
                            new Claim("MobileNo", employee.MobileNo),
                            new Claim("UserId", employee.UserId)
                                },
                                DefaultAuthenticationTypes.ApplicationCookie);

                            HttpContext.GetOwinContext().Authentication.SignIn(
                                new AuthenticationProperties { IsPersistent = false }, ident);

                            AuditTrail.UpdateAuditTrails("LogIn", JsonConvert.SerializeObject(employee), employee.UserId, employee.Department);


                            return Json(true, JsonRequestBehavior.AllowGet);
                        }

                    }

                    return Json(false, JsonRequestBehavior.AllowGet);


                }
                else
                {

                    return Json(false, JsonRequestBehavior.AllowGet);

                }




            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Controllers", ex, "AuthenticationController", "ValidateUser");
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult ValidateUserDocCap(string UserName, string Password)
        {

            try
            {
                var IsAutenticated = runLdap.ValidateCredentials(UserName, Password);
                var isActiveUser = authenticationCRTLLogic.IsActiveUser(UserName);
                EmployeeDoc employeedoc = new EmployeeDoc();
                if (IsAutenticated && isActiveUser)
                {

                    var userDetails = runLdap.getUserdetails(UserName);
                    var Detaillist = JsonConvert.DeserializeObject<List<DeserilaizeHelp>>(userDetails);

                    employeedoc.Name = Detaillist.Where(x => x.type.ToLower() == "uid").FirstOrDefault().value.ToString();
                    employeedoc.EmployeeType = Detaillist.Where(x => x.type.ToLower() == "employeetype").FirstOrDefault().value.ToString();
                    employeedoc.FirstName = Detaillist.Where(x => x.type.ToLower() == "cn").FirstOrDefault().value.ToString();
                    employeedoc.LastName = Detaillist.Where(x => x.type.ToLower() == "sn").FirstOrDefault().value.ToString();
                    employeedoc.Email = Detaillist.Where(x => x.type.ToLower() == "mail").FirstOrDefault().value.ToString();
                    employeedoc.Department = Detaillist.Where(x => x.type.ToLower() == "departmentnumber").FirstOrDefault().value.ToString();
                    employeedoc.MobileNo = Detaillist.Where(x => x.type.ToLower() == "mobile").FirstOrDefault().value.ToString();
                    employeedoc.UserId = Detaillist.Where(x => x.type.ToLower() == "uid").FirstOrDefault().value.ToString();


                    var allocatedList = userAllocationCtrlLogic.GetRoleAccessDetByUser(employeedoc.UserId);
                    if (allocatedList != null && allocatedList.Count > 0)
                    {
                        employeedoc.IsAuthenticated = true;
                        var firstItem = allocatedList[0];

                        employeedoc.BranchID = firstItem.BRANCHID.ToString();
                        employeedoc.BranchCode = firstItem.BRANCHCODE;
                        employeedoc.BranchName = firstItem.BRANCHNAME;
                        employeedoc.Permissions = authenticationCRTLLogic.GetAllocatedScreenByUserRoles(2, employeedoc.EmployeeType);
                    }
                    else
                    {
                        employeedoc.IsAuthenticated = false;
                        employeedoc.SysMessage = "User Not Allocated!";
                    }
                    employeedoc.HierachyID = "Branch";


                    return Json(employeedoc, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    employeedoc.SysMessage = "User Authentication Fail!";
                    return Json(employeedoc, JsonRequestBehavior.AllowGet);

                }




            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Controllers", ex, "AuthenticationController", "ValidateUser");
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult CheckSessionSave()

        {
            try
            {
                if (User.UserId() == "")
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception)
            {

                return Json(false, JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult getAllusers(string filterString)

        {
            try
            {


            }
            catch (Exception)
            {

                throw;
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLayoutControlDetail()
        {

            return Json(authenticationCRTLLogic.GetLayoutControlDetail(User.FirstName(), User.LastName(), User.EmployeeType(), User.Department(), User.Email(), User.MobileNo(), User.UserId()), JsonRequestBehavior.AllowGet);

        }

        public JsonResult LogOut(string UserId)
        {
            try
            {
                authenticationCRTLLogic.ClearReservation(User.UserId());
                authenticationCRTLLogic.ClearMerchantCreditCardReservation(User.UserId());
                var AutheticationManager = HttpContext.GetOwinContext().Authentication;
                //  authenticationCRTLLogic.SaveUserLogOnLogOff(User.USER_ID(), User.BRANCH_ID(), "User Logout", User.WORK_CLASS());

                AutheticationManager.SignOut();
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Controllers", ex, "AuthenticationController", "LogOut");
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult CheckPasswordExpiration(string UserId)
        {
            try
            {
                var result = userPasswordCtrlLogic.CheckPasswordExpiration(UserId);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Controllers", ex, "AuthenticationController", "CheckPasswordExpiration");
                // Fail safe: treat as expired
                return Json(new
                {
                    IsExpired = true,
                    RemainingDays = 0,
                    WarningDays = 0
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}