using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Diagnostics;

namespace SequenceTracker.Data
{
    internal class OracleManager
    {
        private static volatile OracleManager _instance;
        private static readonly object _lock = new object();

        public static OracleManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if(_instance == null)
                    {
                        _instance = new OracleManager();
                    }
                }

                return _instance;
            }
        }

        internal DataTable GetData(string sql, OracleParameter[] parameters, string schema)
        {
            DataTable dt = new DataTable();
            string connectionString = DataAccessObject.GetConnectionString(schema);

            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    using (OracleCommand command = new OracleCommand(sql, conn))
                    {
                        command.BindByName = true;

                        if (parameters.Length > 0)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                Debug.WriteLine($"{DateTime.Now} | OracleManager.GetData | {ex.Message}");
            }

            return dt;
        }
    }
}
