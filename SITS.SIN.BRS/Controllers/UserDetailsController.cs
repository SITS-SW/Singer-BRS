using Microsoft.Extensions.Logging;
using SITS.EKR.Logic.Utility;
using SITS.LDAP.Services;
using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using static SITS.LDAP.Services.RunLdap;

namespace SITS.SIN.BRS.Controllers
{
    public class UserDetailsController : Controller
    {
        UserDetailsCtrlLogic userDetailsCtrlLogic = new UserDetailsCtrlLogic();
        UserPasswordCtrlLogic userPasswordCtrlLogic = new UserPasswordCtrlLogic();
        RunLdap runLdap = new RunLdap();
        // GET: UserDetails

        [AuthorizeUser(AccessLevel = "UserDetails")]
        public ActionResult UserDetails()
        {
            return View();
        }

        public JsonResult SaveUserDetails(int ID, string UserId, string IfsUserName, string FirstName, string LastName, string ContactNo, string Email, string Department, string Designation, int IsActive, DateTime? ExpDate)
        {
            try
            {

                if (ID == 0)
                {
                    string generatedPassword = GenerateRandomPassword();
                    LdapUser ldapUser = new LdapUser
                    {
                        DistinguishedName = $"uid={UserId},ou=people,o=singer,dc=com",
                        Attributes = new List<LdapAttributeModel>
                        {
                            new LdapAttributeModel { Name = "objectClass", Value = "inetOrgPerson" },
                            new LdapAttributeModel { Name = "objectClass", Value = "organizationalPerson" },
                            new LdapAttributeModel { Name = "objectClass", Value = "person" },
                            new LdapAttributeModel { Name = "objectClass", Value = "top" },
                            new LdapAttributeModel { Name = "uid", Value = UserId },
                            new LdapAttributeModel { Name = "cn", Value = FirstName },
                            new LdapAttributeModel { Name = "sn", Value = LastName },
                            new LdapAttributeModel { Name = "mail", Value = Email },
                            new LdapAttributeModel { Name = "mobile", Value = ContactNo },
                            new LdapAttributeModel { Name = "employeeType", Value = Department},
                            new LdapAttributeModel { Name = "departmentNumber", Value = Department },
                            new LdapAttributeModel { Name = "userPassword", Value = generatedPassword },
                            new LdapAttributeModel { Name = "ou", Value = "ou=admin,o=singer,dc=com" }
                            //new LdapAttributeModel { Name = "title", Value = Designation }
                        }
                    };

                    bool isCreatedLdapUser = runLdap.CreateNewUser(ldapUser);//insert user to LDAP

                    if (isCreatedLdapUser)
                    {
                        bool isCreatedUser = userDetailsCtrlLogic.SaveUser(ID, UserId, IfsUserName, FirstName, LastName, ContactNo, Email, Department, Designation, IsActive, User.UserId(), User.Department(), ExpDate);

                        if (isCreatedUser)
                        {
                            userPasswordCtrlLogic.AddPasswordToHistory(UserId, HashPassword(generatedPassword), generatedPassword);

                            string userEmailAddress = Email;
                            bool emailSent = SendUserCreateEmail(UserId, userEmailAddress, generatedPassword);

                            if (!emailSent)
                            {
                                // Email failed — reset to default password so admin can inform user manually
                                string defaultPassword = "123456";
                                string userDn = $"uid={UserId},ou=people,o=singer,dc=com";

                                // Update LDAP password to default
                                runLdap.ChangeUserPassword(userDn, defaultPassword);

                                // Update password history with default password
                                userPasswordCtrlLogic.AddPasswordToHistory(UserId, HashPassword(defaultPassword), defaultPassword);

                                // Log the failure
                                Logger.LogWriter2("SITS.SIN.BRS.Controllers", "", "UserDetailsController",
                                    $"Email delivery failed for user '{UserId}'. Default password assigned. Admin must inform user manually.");

                                return Json(new
                                {
                                    success = true,
                                    emailFailed = true,
                                    message = $"User '{UserId}' created successfully, but the activation email could not be sent. Default password '123456' has been assigned. Please inform the user manually."
                                }, JsonRequestBehavior.AllowGet);
                            }

                            return Json(new
                            {
                                success = true,
                                emailFailed = false,
                                message = "User created successfully and activation email sent."
                            }, JsonRequestBehavior.AllowGet);
                        }

                        return Json(new { success = false, message = "Failed to save user to database." }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        // Handle the case where the LDAP user was not created successfully
                        return Json(new { success = false, message = "Failed to create user." }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    string userDistinguishedName = $"uid={UserId},ou=people,o=singer,dc=com";

                    bool isUserDetailsUpdated = runLdap.UpdateUserDetails(userDistinguishedName, FirstName, LastName, Email, ContactNo, Department);

                    if (isUserDetailsUpdated)
                    {
                        var updated = userDetailsCtrlLogic.SaveUser(ID, UserId, IfsUserName, FirstName, LastName, ContactNo, Email, Department, Designation, IsActive, User.UserId(), User.Department(), ExpDate);
                        if (updated)
                        {
                            return Json(new
                            {
                                success = true,
                                emailFailed = false,
                                message = "User updated successfully"
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { success = false, message = "Failed to update user." }, JsonRequestBehavior.AllowGet);
                        }


                    }
                    else
                    {
                        return Json(new { success = false, message = "Failed to update user." }, JsonRequestBehavior.AllowGet);

                    }
                }

            }
            catch (Exception ex)
            {
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserDetailsController", "SaveUserDetails");
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        public JsonResult CheckUserExists(int ID, string UserId)
        {
            bool exists;

            if (ID == 0)
            {
                exists = userDetailsCtrlLogic.CheckUserExists(UserId);
            }
            else
            {
                exists = false;
            }

            return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetUserDatailsByUserId(string UserId)
        {
            return Json(userDetailsCtrlLogic.GetUserDatailsByUserId(UserId), JsonRequestBehavior.AllowGet);
        }

        private static string GenerateRandomPassword()
        {
            Random random = new Random();
            int randomNumber = random.Next(10000000, 100000000); // 8 digits
            return randomNumber.ToString();
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private bool SendUserCreateEmail(string userId, string userEmail, string newPassword)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var smtp = ConfigurationManager.AppSettings["SMTP"];
                var userName = ConfigurationManager.AppSettings["SMTP-USERNAME"];
                var password = ConfigurationManager.AppSettings["SMTP-PASSWORD"];
                var port = ConfigurationManager.AppSettings["SMTP-PORT"];
                var sendMail = ConfigurationManager.AppSettings["SMTP-EMAIL"];

                using (var smtpClient = new SmtpClient(smtp))
                using (var mailMessage = new MailMessage())
                {
                    smtpClient.Port = Convert.ToInt32(port);
                    smtpClient.Credentials = new NetworkCredential(userName, password);
                    smtpClient.EnableSsl = true;
                    smtpClient.Timeout = 20000;

                    mailMessage.From = new MailAddress(sendMail);
                    mailMessage.To.Add(userEmail);
                    mailMessage.Subject = "Action Required: Your New System Access Credentials – Bank Reconciliation System";
                    mailMessage.SubjectEncoding = Encoding.UTF8;
                    mailMessage.BodyEncoding = Encoding.UTF8;
                    mailMessage.IsBodyHtml = true;

                    mailMessage.Body = $@"
                                    <html>
                                      <body style='font-family: Arial, Helvetica, sans-serif; color:#333; line-height:1.6;'>

                                        <p>Dear <strong>{userId}</strong>,</p>

                                        <p>
                                          Your account for the <strong>Bank Reconciliation System</strong> has been successfully created.
                                          To ensure secure access, please use the temporary credentials below for your first-time login:
                                        </p>

                                        <ul>
                                          <li><strong>Username:</strong> {userId}</li>
                                          <li><strong>Temporary Password:</strong> {newPassword}</li>
                                        </ul>

                                        <p><strong>Security Instructions:</strong></p>
                                        <ul>
                                          <li>Upon login, you will be required to change this password immediately.</li>
                                          <li>Your new password must be at least <strong>eight (8) characters</strong> long and include a mix of letters, numbers, and symbols.</li>
                                          <li>Avoid using personal information (birthdays, names, etc.) or dictionary words.</li>
                                          <li>
                                            Do not share this password with anyone; the system administrator will only communicate
                                            passwords to the intended user.
                                          </li>
                                        </ul>

                                        <p style='margin-top:20px;'>
                                          <strong>Tip from Singer IT Team:</strong><br/>
                                          When you choose your new password today, try to use at least <strong>12 characters</strong>.<br/>
                                          <em>(Remember: It must still include numbers, symbols, and mixed case letters.)</em>
                                        </p>

                                        <p>Thank you!</p>

                                        <p style='margin-top:30px; font-size:12px; color:#666;'>
                                          This is an automatic e-mail message generated by Singer IT.
                                        </p>
                                 
                                      </body>
                                    </html>";


                    smtpClient.Send(mailMessage);
                    return true; // Email sent successfully
                }
            }
            catch (SmtpException ex)
            {
                // log SMTP-specific error
                //Console.WriteLine("SMTP Error: " + ex.Message);
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserDetailsController", "SendUserCreateEmail");
                return false;
            }
            catch (Exception ex)
            {
                // log general error
                //Console.WriteLine("Error sending email: " + ex.Message);
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserDetailsController", "SendUserCreateEmail");
                return false;
            }
        }

    }
}