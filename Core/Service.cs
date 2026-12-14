using Oracle.ManagedDataAccess.Client;
using SequenceTracker.Data;
using System;
using System.Data;
using System.Diagnostics;
using System.Reflection;

namespace SequenceTracker.Core
{
    internal class Service
    {
        private static volatile Service _instance;
        private static readonly object _lock = new object();
        internal AutoRefreshService _autoRefreshService;

        public static Service Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Service();
                    }
                }

                return _instance;
            }
        }

        internal DataTable _dtDailySequence;
        internal DataTable _dtHourlySequence;
        internal DataTable _dtCarTypes;
        internal int? _hourlyProdDate;

        public Service()
        {
            _autoRefreshService = new AutoRefreshService();
        }

        #region Events
        internal event EventHandler<SearchEventArgs> DailySequenceUpdated;
        internal event EventHandler<SearchEventArgs> HourlySequenceUpdated;
        #endregion

        #region EventHandlers
        internal void OnDailySequenceRequested(object sender, SearchEventArgs e)
        {
            if (e._startDate == null || e._endDate == null | e._endDate < e._startDate)
            {
                Debug.WriteLine($"{DateTime.Now} | Service.{MethodBase.GetCurrentMethod().Name} | Invalid Date Information[Start Date: {e._startDate} End Date: {e._endDate}]");
                return;
            }

            OracleParameter[] parameters = new OracleParameter[2];
            parameters[0] = new OracleParameter("startDate", e._startDate.ToString("yyyyMMdd"));
            parameters[1] = new OracleParameter("endDate", e._endDate.ToString("yyyyMMdd"));

            DataTable dt = new DataTable();
            dt = OracleManager.Instance.GetData(DataAccessObject.GetDailySequence(), parameters, "WCS");

            if(dt != null)
            {
                _dtDailySequence = dt;
                DailySequenceUpdated?.Invoke(this, e);
            }
            else
            {
                Debug.WriteLine($"{DateTime.Now} | Service.{MethodBase.GetCurrentMethod().Name} | No data returned for given production date [StartDate: {e._startDate} | EndDate: {e._endDate}]");
            }
        }
        internal void OnHourlySequenceRequested(object sender, SearchEventArgs e)
        {   
            OracleParameter[] parameters = new OracleParameter[1];
            parameters[0] = new OracleParameter("PRODDATE", e._prodDate);

            DataTable dt = new DataTable();
            dt = OracleManager.Instance.GetData(DataAccessObject.GetHourlySequence(), parameters, "WCS");
            
            if(dt != null)
            {
                _dtHourlySequence = dt;
                _hourlyProdDate = e._prodDate;
                HourlySequenceUpdated?.Invoke(this, e);
            }
            else
            {
                Debug.WriteLine($"{DateTime.Now} | Service.{MethodBase.GetCurrentMethod().Name} | No data returned for given production date {e._prodDate}");
                return;
            }
        }
        internal void OnCartypesRequested(object sender, EventArgs e)
        {
            OracleParameter[] parameters = new OracleParameter[0];

            DataTable dt = new DataTable();
            dt = OracleManager.Instance.GetData(DataAccessObject.GetCarTypes(), parameters, "WCS");

            if(dt != null)
            {
                _dtCarTypes = dt;
            }
            else
            {
                Debug.WriteLine($"{DateTime.Now} | Service.{MethodBase.GetCurrentMethod().Name} | Unable to get CarTypes Info");
                return;
            }
        }
        #endregion
    }
}
