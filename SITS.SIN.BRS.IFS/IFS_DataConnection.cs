using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using System.Configuration;
namespace SITS.SIN.BRS.IFS
{
   public class IFS_DataConnection
    {
        public static OracleConnection OracleConnectionString
        {
            get
            {
                OracleConnection staticConnection = new OracleConnection();
                AppSettingsReader configReader = new AppSettingsReader();
                staticConnection.ConnectionString = (string)configReader.GetValue("IFS_CONNECTION", typeof(string));
                return staticConnection;
            }
        }
    }
}
