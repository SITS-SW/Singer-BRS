using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using SITS.SIN.BRS.DA;
using SITS.EKR.Logic.Utility;

namespace SITS.SIN.BRS.BL.Models
{
   public  class RecDataAccess
    {
       
        public string strErrmsg;
        public OracleConnection cnn;
        public OracleDataAdapter SQLAdapter;
        public OracleDataReader thisReader;
        public DataSet dsfree;
        public OracleCommand thisCommand;
        

        public RecDataAccess()
        {
            SBRSEntities sBRSEntities = new SBRSEntities();

            var connection = sBRSEntities.Database.Connection.ConnectionString;
            cnn = new OracleConnection(connection);
            thisCommand = cnn.CreateCommand();
            SQLAdapter = new OracleDataAdapter();

        }
        public DataSet ReadDataBySP(OracleParameter[] param, string spName)
        {
            DataSet dataSet = new DataSet();
            try
            {
                cnn.Open();
                OracleCommand cmd = cnn.CreateCommand();
                cmd.CommandText = spName;
                cmd.CommandType = CommandType.StoredProcedure;

                foreach (OracleParameter para in param)
                {
                    if (para.Direction == ParameterDirection.Output)
                    {
                        cmd.Parameters.Add(para.ParameterName, para.OracleDbType).Direction = ParameterDirection.Output;
                    }
                    else
                    {
                        cmd.Parameters.Add(para.ParameterName, para.OracleDbType).Value = para.Value;
                    }
                }
                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                adapter.Fill(dataSet);
                cnn.Close();
            }
            catch (Exception ex)
            {
                strErrmsg = ex.Message;
                throw ex;
            }
            return dataSet;
        }

        public bool dbUpdateBySP(OracleParameter[] param, string spName)
        {
            bool success = false;
            try
            {
                cnn.Open();
                OracleCommand cmd = cnn.CreateCommand();
                cmd.CommandTimeout = 5000;
                cmd.CommandText = spName;
                cmd.CommandType = CommandType.StoredProcedure;

                foreach (OracleParameter para in param)
                {
                    if (para.Direction == ParameterDirection.Output)
                    {
                        cmd.Parameters.Add(para.ParameterName, para.OracleDbType).Direction = ParameterDirection.Output;
                    }
                    else
                    {
                        cmd.Parameters.Add(para.ParameterName, para.OracleDbType).Value = para.Value;
                    }
                }

                cmd.ExecuteNonQuery();
                cnn.Close();

                success = true;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Models", ex, "RecDataAccess", "dbUpdateBySP");
                success = false;
            }
            return success;
        }
    }
}
