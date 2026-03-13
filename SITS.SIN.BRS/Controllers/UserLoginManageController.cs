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
    public class UserLoginManageController : Controller
    {
        UserDetailsCtrlLogic userDetailsCtrlLogic = new UserDetailsCtrlLogic();
        UserPasswordCtrlLogic userPasswordCtrlLogic = new UserPasswordCtrlLogic();
        RunLdap runLdap = new RunLdap();
        // GET: UserLoginManage
        [AuthorizeUser(AccessLevel = "UserDetails")]
        public ActionResult UserLoginManage()
        {
            return View();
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
                SendPasswordResetEmail(userId, UserEmailAddress, newPassword); // Replace "user@example.com" with the actual user's email address
            }

            return Json(isPasswordChanged, JsonRequestBehavior.AllowGet);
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

        private void SendPasswordResetEmail(string userId, string userEmail, string newPassword)
        {
            try
            {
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
                }
            }
            catch (SmtpException ex)
            {
                // log SMTP-specific error
                Console.WriteLine("SMTP Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                // log general error
                Console.WriteLine("Error sending email: " + ex.Message);
            }
        }

    }
}