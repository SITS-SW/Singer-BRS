using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace SITS.Services.Ldap
{
    public class Settings
    {
        public static string Server = ConfigurationManager.AppSettings["Server"];
        public static string Domain = ConfigurationManager.AppSettings["Domain"];
        public static int Port =Convert.ToInt32( ConfigurationManager.AppSettings["Port"]);
        public static string ServiceAccountDn = ConfigurationManager.AppSettings["ServiceAccountDn"];
        public static string ServiceAccountUserName = ConfigurationManager.AppSettings["ServiceAccountUserName"];
        public static string ServiceAccountPassword = ConfigurationManager.AppSettings["ServiceAccountPassword"];
        public static string SearchBase = ConfigurationManager.AppSettings["SearchBase"];
    }
}
