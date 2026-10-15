using Oracle.ManagedDataAccess.Client;
using System.Configuration;


namespace SITS.SIN.BRS.DA
{
    public class IFSViewDbContext
    {
        public static OracleConnection OracleConnectionString
        {
            get
            {
                OracleConnection staticConnection = new OracleConnection();
                AppSettingsReader configReader = new AppSettingsReader();
                staticConnection.ConnectionString = (string)configReader.GetValue("IFS_Views", typeof(string));
                return staticConnection;
            }
        }
    }
}
