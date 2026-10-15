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

namespace SITS.SIN.BRS.Controllers
{
    public class UserPasswordController : Controller
    {
        RunLdap runLdap = new RunLdap();
        UserPasswordCtrlLogic userPasswordCtrlLogic = new UserPasswordCtrlLogic();

        // GET: UserPassword
        [AuthorizeUser(AccessLevel = "UserPassword")]
        public ActionResult UserPassword()
        {
            ViewBag.Username = User.UserId();
            return View();
        }

        public JsonResult ValidateUser(string UserName, string Password)
        {
            var IsAutenticated = runLdap.ValidateCredentials(UserName, Password);
            return Json(IsAutenticated, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult ChangeUserPassword(string userId, string newPassword)
        //{
        //    // You might need to fetch the distinguished name from your business logic
        //    //var user = userDetailsCtrlLogic.GetUserDatailsByUserId(userId);
        //    string userDistinguishedName = $"uid={userId},ou=people,o=singer,dc=com";

        //    // Check password history
        //    var passwordHistory = userPasswordCtrlLogic.GetUserPasswordHistory(userId);
        //    if (passwordHistory.Any(p => VerifyPassword(p, newPassword)))
        //    {
        //        return Json(new { success = false, message = "New password cannot match any of the last 4 passwords." }, JsonRequestBehavior.AllowGet);
        //    }

        //    bool isPasswordChanged = runLdap.ChangeUserPassword(userDistinguishedName, newPassword);
        //    if (isPasswordChanged)
        //    {
        //        // Update password history
        //        userPasswordCtrlLogic.AddPasswordToHistory(userId, HashPassword(newPassword), newPassword);
        //        // Send email alert
        //        string UserEmailAddress = User.Email();//get user email from claims LDAP
        //        var checkPasswordExpiration = userPasswordCtrlLogic.CheckPasswordExpiration(userId);
        //        SendPasswordChangeEmail(userId, UserEmailAddress, checkPasswordExpiration.RemainingDays); // Replace "user@example.com" with the actual user's email address
        //    }

        //    //return Json(isPasswordChanged, JsonRequestBehavior.AllowGet);
        //    return Json(new { success = true, message = "User password Updated Successfully !\nPlease sign in to your account agin." }, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult ChangeUserPassword(string userId, string newPassword)
        {
            string userDistinguishedName = $"uid={userId},ou=people,o=singer,dc=com";

            var passwordHistory = userPasswordCtrlLogic.GetUserPasswordHistory(userId);
            if (passwordHistory.Any(p => VerifyPassword(p, newPassword)))
            {
                return Json(new { success = false, emailFailed = false, message = "New password cannot match any of the last 4 passwords." }, JsonRequestBehavior.AllowGet);
            }

            bool isPasswordChanged = runLdap.ChangeUserPassword(userDistinguishedName, newPassword);
            if (isPasswordChanged)
            {
                userPasswordCtrlLogic.AddPasswordToHistory(userId, HashPassword(newPassword), newPassword);
                string userEmailAddress = User.Email();
                var checkPasswordExpiration = userPasswordCtrlLogic.CheckPasswordExpiration(userId);
                bool emailSent = SendPasswordChangeEmail(userId, userEmailAddress, checkPasswordExpiration.RemainingDays);

                if (!emailSent)
                {
                    return Json(new
                    {
                        success = true,
                        emailFailed = true,
                        message = $"User '{userId}' password updated successfully, but the notification email could not be sent. Please contact your administrator."
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { success = true, emailFailed = false, message = "User password Updated Successfully !\nPlease sign in to your account again." }, JsonRequestBehavior.AllowGet);
        }

        private bool SendPasswordChangeEmail(string userId, string userEmail, int remainingDays)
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
                    mailMessage.Subject = "Password Change Notification – Bank Reconciliation System";
                    mailMessage.SubjectEncoding = Encoding.UTF8;
                    mailMessage.BodyEncoding = Encoding.UTF8;
                    mailMessage.IsBodyHtml = true;

                    mailMessage.Body = $@"
                                    <html>
                                      <body style='font-family: Arial, Helvetica, sans-serif; color:#333; line-height:1.6;'>

                                        <p>Dear <strong>{userId}</strong>,</p>

                                        <p>
                                          Your password has been <strong>successfully changed</strong>.
                                        </p>

                                        <p>
                                          Please note that your updated password will expire in
                                          <strong>{remainingDays} days</strong>. You will be required to change it upon expiry.
                                        </p>

                                        <p>
                                          If you did not request this change, please contact the
                                          <strong>Administrator Support Team</strong> immediately.
                                        </p>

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
                //Console.WriteLine("SMTP Error: " + ex.Message);
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserPasswordController", "SendPasswordChangeEmail");
                return false;
            }
            catch (Exception ex)
            {
                // log general error
                //Console.WriteLine("Error sending email: " + ex.Message);
                Logger.LogWriter3("SITS.SIN.BRS.Controllers", ex, "UserPasswordController", "SendPasswordChangeEmail");
                return false;
            }
        }

        public JsonResult GetPasswordConfig()
        {
            return Json(userPasswordCtrlLogic.GetAllPasswordConfigs(), JsonRequestBehavior.AllowGet);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private bool VerifyPassword(string hashedPassword, string inputPassword)
        {
            return hashedPassword == HashPassword(inputPassword);
        }

    }
}