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
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.Controllers
{
    public class UserLoginManageController : Controller
    {
        UserDetailsCtrlLogic userDetailsCtrlLogic = new UserDetailsCtrlLogic();
        UserPasswordCtrlLogic userPasswordCtrlLogic = new UserPasswordCtrlLogic();
        UserLoginManageCtrlLogic userLoginManageCtrlLogic = new UserLoginManageCtrlLogic();
        RunLdap runLdap = new RunLdap();
        // GET: UserLoginManage
        [AuthorizeUser(AccessLevel = "UserDetails")]
        public ActionResult UserLoginManage()
        {
            return View();
        }

        public JsonResult GetActiveBrUsers()
        {
            return Json(userLoginManageCtrlLogic.GetActiveBrUsersList(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ResetUserPassword(string userId)
        {
            // You might need to fetch the distinguished name from your business logic
            var user = userDetailsCtrlLogic.GetUserDatailsByUserId(userId);
            string userDistinguishedName = $"uid={userId},ou=people,o=singer,dc=com";
            string newPassword = GenerateRandomPassword();
            bool isPasswordChanged = runLdap.ChangeUserPassword(userDistinguishedName, newPassword);

            if (isPasswordChanged)
            {
                // Update password history
                userPasswordCtrlLogic.AddPasswordToHistory(userId, HashPassword(newPassword), newPassword);
                // Send email alert
                string UserEmailAddress = user.EMAIL;//get user email from claims LDAP
                bool emailSent= SendPasswordResetEmail(userId, UserEmailAddress, newPassword); // Replace "user@example.com" with the actual user's email address
                if (!emailSent)
                {
                    // Email failed — reset to default password so admin can inform user manually
                    string defaultPassword = "123456";
                    string userDn = $"uid={userId},ou=people,o=singer,dc=com";

                    // Update LDAP password to default
                    runLdap.ChangeUserPassword(userDn, defaultPassword);

                    // Update password history with default password
                    userPasswordCtrlLogic.AddPasswordToHistory(userId, HashPassword(defaultPassword), defaultPassword);

                    // Log the failure
                    Logger.LogWriter2("SITS.SIN.BRS.Controllers", "", "UserDetailsController",
                        $"Email delivery failed for user '{userId}'. Default password assigned. Admin must inform user manually.");

                    return Json(new
                    {
                        success = true,
                        emailFailed = true,
                        message = $"User '{userId}' Password Reset Succesfully, but the Reset email could not be sent. Default password '123456' has been assigned. Please inform the user manually."
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = true,
                        emailFailed = false,
                        message = "User password reset and email sent."
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new { success = false, message = "Failed to reset password." }, JsonRequestBehavior.AllowGet);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private static string GenerateRandomPassword()
        {
            Random random = new Random();
            int randomNumber = random.Next(10000000, 100000000); // 8 digits
            return randomNumber.ToString();
        }

        private bool SendPasswordResetEmail(string userId, string userEmail, string newPassword)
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
                    mailMessage.Subject = "Password Reset Notification – Bank Reconciliation System";
                    mailMessage.SubjectEncoding = Encoding.UTF8;
                    mailMessage.BodyEncoding = Encoding.UTF8;
                    mailMessage.IsBodyHtml = true;

                    mailMessage.Body = $@"
                                    <html>
                                      <body style='font-family: Arial, Helvetica, sans-serif; color:#333; line-height:1.6;'>

                                        <p>Dear <strong>{userId}</strong>,</p>

                                        <p>
                                          As per your request <em>(or due to account lockout after four invalid login attempts)</em>,
                                          your password for the <strong>Bank Reconciliation System</strong> has been reset by the Administrator.
                                        </p>

                                        <p><strong>New Temporary Password:</strong></p>
                                        <p style='font-size:16px; font-weight:bold;'>{newPassword}</p>

                                        <p><strong>Security Protocol:</strong></p>
                                        <ul>
                                          <li>You must change this password the next time you log in.</li>
                                          <li>Avoid using personal information (birthdays, names, etc.) or dictionary words.</li>
                                          <li>
                                            If your account was locked due to invalid attempts, please contact the
                                            <strong>ITD</strong> if you require further assistance with reactivation.
                                          </li>
                                        </ul>

                                        <p style='margin-top:20px;'>
                                          <strong>Tip from Singer IT Team:</strong><br/>                                         
                                          When you choose your new password today, try to use at least
                                          <strong>12 characters</strong>.<br/>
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
                // var err = ex.ToString();
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserLoginManageController", "SendPasswordResetEmail");
                //Console.WriteLine("SMTP Error: " + ex.ToString());
                return false; 
            }
            catch (Exception ex)
            {
                // log general error
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserLoginManageController", "SendPasswordResetEmail");
                // Console.WriteLine("Error sending email: " + ex.Message);
                return false; 
            }
        }

    }
}