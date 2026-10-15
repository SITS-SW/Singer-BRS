using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class UserPasswordCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();


        public List<TBL_PASSWORD_CONFIG> GetAllPasswordConfigs()
        {
            var passwordConfigList = new List<TBL_PASSWORD_CONFIG>();
            try
            {
                passwordConfigList = sBRSEntities.TBL_PASSWORD_CONFIG.ToList();
                return passwordConfigList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserPasswordCtrlLogic", "GetAllPasswordConfigs");
                return passwordConfigList;
            }
        }

        public List<string> GetUserPasswordHistory(string userId)
        {
            var passwordHistory = new List<string>();
            try
            {
                passwordHistory = sBRSEntities.TBL_PASSWORDHISTORY // Replace with your actual table name
                    .Where(p => p.USERID == userId)
                    .OrderByDescending(p => p.CREATEDDATETIME)
                    .Select(p => p.HASHEDPASSWORD)
                    .Take(4)
                    .ToList();

                return passwordHistory;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserPasswordCtrlLogic", "GetUserPasswordHistory");
                return passwordHistory;
            }
        }

        public void AddPasswordToHistory(string userId, string hashedPassword, string newPassword)
        {
            try
            {
                // Fetch the last 4 password entries for the user
                var history = sBRSEntities.TBL_PASSWORDHISTORY // Replace with your actual table name
                    .Where(p => p.USERID == userId)
                    .OrderByDescending(p => p.CREATEDDATETIME)
                    .Take(4)
                    .ToList();

                // Ensure only 4 entries are kept
                if (history.Count == 4)
                {
                    var oldestPassword = history.Last();
                    sBRSEntities.TBL_PASSWORDHISTORY.Remove(oldestPassword);
                }

                // Calculate expiration date
                DateTime createdDateTime = DateTime.Now;
                DateTime expiredDateTime;

                int daysToExpire = (!string.IsNullOrEmpty(newPassword) && newPassword.Length >= 12)
                                    ? 60
                                    : 30;

                expiredDateTime = createdDateTime.AddDays(daysToExpire);


                // Add the new password hash to the history
                sBRSEntities.TBL_PASSWORDHISTORY.Add(new TBL_PASSWORDHISTORY
                {
                    USERID = userId,
                    HASHEDPASSWORD = hashedPassword,
                    CREATEDDATETIME = createdDateTime,
                    EXPIREDDATETIME = expiredDateTime //DateTime.Now // Ensure you include the CreatedDate if required
                });

                sBRSEntities.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "UserPasswordCtrlLogic", "AddPasswordToHistory");
            }
        }

        public PasswordExpiryStatus CheckPasswordExpiration(string userId)
        {
            try
            {
                // Get latest password
                var lastPassword = sBRSEntities.TBL_PASSWORDHISTORY
                    .Where(p => p.USERID.ToLower() == userId.ToLower())
                    .OrderByDescending(p => p.ID)
                    .FirstOrDefault();

                // Get password config
                var passwordConfig = sBRSEntities.TBL_PASSWORD_CONFIG.FirstOrDefault();

                int warningDays = passwordConfig?.PASSWORD_EXPIRY_WARNING_DAYS != null
                    ? Convert.ToInt32(passwordConfig.PASSWORD_EXPIRY_WARNING_DAYS)
                    : 0;

                if (lastPassword == null || !lastPassword.EXPIREDDATETIME.HasValue)
                {
                    return new PasswordExpiryStatus
                    {
                        IsExpired = true,
                        RemainingDays = 0,
                        WarningDays = warningDays
                    };
                }

                var now = DateTime.Now;
                var expiry = lastPassword.EXPIREDDATETIME.Value;

                if (expiry <= now)
                {
                    return new PasswordExpiryStatus
                    {
                        IsExpired = true,
                        RemainingDays = 0,
                        WarningDays = warningDays
                    };
                }

                int remainingDays = (expiry.Date - now.Date).Days;

                return new PasswordExpiryStatus
                {
                    IsExpired = false,
                    RemainingDays = remainingDays,
                    WarningDays = warningDays
                };
            }
            catch (Exception ex)
            {
                Logger.LogWriter(
                    "SITS.SIN.BRS.BL.Controller",
                    ex,
                    "UserPasswordCtrlLogic",
                    "CheckPasswordExpiration"
                );
                throw;
            }
        }

        public class PasswordExpiryStatus
        {
            public bool IsExpired { get; set; }
            public int RemainingDays { get; set; }
            public int WarningDays { get; set; }
        }

    }
}
