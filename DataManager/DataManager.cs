using Oracle.ManagedDataAccess.Client;
using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;



namespace SequenceTracker
{
    internal class DataManager
    {

        private static readonly DataManager _Instance = new DataManager();
        public static DataManager Instance
        {
            get
            {
                return _Instance;
            }
        }

		#region Fields
		internal DataTable _dailySequenceCount = new DataTable();
		internal DataTable _hourlySequenceCount = new DataTable();
		internal AutoRefreshService _autoRefreshService = new AutoRefreshService();
        #endregion


        #region Initiailization
        internal void Initialize()
        {
			InitializeDataTable();
			_autoRefreshService.Initialize();
        }

		internal void InitializeDataTable()
		{
            string _oracleQuerry;
            OracleParameter[] _parameters;

            (_oracleQuerry, _parameters) = GetCarTypes();

            OracleManager.Instance.getDataEnqueue(_oracleQuerry, _parameters, "WCS", InitializeDailySequenceCount);
        }

        internal void Subscribe()
        {
            EventAggregator.Instance.Subscribe<DailySequenceRequestedEvent>(OnSearchRequested);
			EventAggregator.Instance.Subscribe<HourlySequenceRequestedEvent>(OnHourlySequenceRequested);
        }

        #endregion
        #region EventHandlers
        internal void OnSearchRequested(DailySequenceRequestedEvent searchRequestedEvent)
        {
			string _oracleQuerry;
			OracleParameter[] _parameters;

			(_oracleQuerry, _parameters) = GetDailySequenceCount(searchRequestedEvent._startDate, searchRequestedEvent._endDate);

			OracleManager.Instance.getDataEnqueue(_oracleQuerry, _parameters, "WCS", UpdateDailySequenceCount);
        }

		internal void OnHourlySequenceRequested(HourlySequenceRequestedEvent hourlySequenceRequestedEvent)
		{
			string _oracleQuerry;
			OracleParameter[] _parameters;
            (_oracleQuerry, _parameters) = GetHourlySequenceCount(hourlySequenceRequestedEvent._prodDate);

            OracleManager.Instance.getDataEnqueue(_oracleQuerry, _parameters, "WCS", UpdateHourlySequenceCount);
        }
        #endregion
        #region SQL Querries


		internal (string, OracleParameter[] parameters) GetCarTypes()
		{
			string _oracleQuerry = @"SELECT CarTypeNo, '1' AS JisLine, SubStr(BodyType, 1, 2) AS BodyType, 'Line1-' || CarType AS LineCarType 
   FROM GlovisFinal1.CarTypeMapping
  UNION ALL 
 SELECT CarTypeNo, '2' AS JisLine, SubStr(BodyType, 1, 2) AS BodyType, 'Line2-' || CarType AS LineCarType 
   FROM GlovisFinal2.CarTypeMapping";

			OracleParameter[] _parameters = new OracleParameter[0];

            return (_oracleQuerry, _parameters);
		}

        internal (string, OracleParameter[]) GetDailySequenceCount(DateTime startDate, DateTime endDate)
        {
            OracleParameter[] _parameters = new OracleParameter[2];
            _parameters[0] = new OracleParameter("startDate", startDate.ToString("yyyyMMdd"));
            _parameters[1] = new OracleParameter("endDate", endDate.ToString("yyyyMMdd"));

            string _SQL = @"WITH DATES AS (
	SELECT TO_CHAR((TO_DATE(:startDate, 'yyyyMMdd') + LEVEL - 1), 'yyyyMMdd') AS PRODDATE
	FROM DUAL
	CONNECT BY LEVEL <= TO_DATE(:endDate, 'yyyyMMdd') - TO_DATE(:startDate, 'yyyyMMdd') + 1
),
CARTYPES AS (
	SELECT 1 AS JISLINE, CARTYPENO, CARTYPE, BODYTYPE
	FROM GLOVISFINAL1.CARTYPEMAPPING
	UNION ALL
	SELECT 2 AS JISLINE, CARTYPENO, CARTYPE, BODYTYPE
	FROM GLOVISFINAL2.CARTYPEMAPPING
),
SEQUENCES AS (
	SELECT JISSTATIONCODE, SUBSTR(JISORDERDATE, 1, 8) AS PRODDATE, JISLINE, SUBSTR(BODYNUM, 1, 2) AS BODYTYPE, COUNT(SUBSTR(BODYNUM, 1, 2)) AS COUNT
	FROM IF_SEQINFO
	WHERE To_Date(SUBSTR(JISORDERDATE, 1, 8), 'yyyyMMdd') BETWEEN To_Date(:startDate, 'yyyyMMdd') AND To_Date(:endDate, 'yyyyMMdd')
	GROUP BY JISSTATIONCODE, SUBSTR(JISORDERDATE, 1, 8), JISLINE, SUBSTR(BODYNUM, 1, 2)
),
COUNTS AS (
	SELECT D.PRODDATE, 
		(
			SELECT COUNT
			FROM SEQUENCES S JOIN CARTYPES C ON C.BODYTYPE = S.BODYTYPE AND C.JISLINE = S.JISLINE
			WHERE D.PRODDATE = S.PRODDATE AND 
					S.JISLINE = '1' AND 
					S.BODYTYPE = (SELECT BODYTYPE FROM CARTYPES WHERE CARTYPENO = '1' AND JISLINE = '1')
		) AS LINE1_CARTYPE1,
		(
			SELECT COUNT
			FROM SEQUENCES S JOIN CARTYPES C ON C.BODYTYPE = S.BODYTYPE AND C.JISLINE = S.JISLINE
			WHERE D.PRODDATE = S.PRODDATE AND 
					S.JISLINE = '1' AND 
					S.BODYTYPE = (SELECT BODYTYPE FROM CARTYPES WHERE CARTYPENO = '2' AND JISLINE = '1')
		) AS LINE1_CARTYPE2,
		(
			SELECT COUNT
			FROM SEQUENCES S JOIN CARTYPES C ON C.BODYTYPE = S.BODYTYPE AND C.JISLINE = S.JISLINE
			WHERE D.PRODDATE = S.PRODDATE AND 
					S.JISLINE = '1' AND 
					S.BODYTYPE = (SELECT BODYTYPE FROM CARTYPES WHERE CARTYPENO = '3' AND JISLINE = '1')
		) AS LINE1_CARTYPE3,
		(
			SELECT COUNT
			FROM SEQUENCES S JOIN CARTYPES C ON C.BODYTYPE = S.BODYTYPE AND C.JISLINE = S.JISLINE
			WHERE D.PRODDATE = S.PRODDATE AND 
					S.JISLINE = '2' AND 
					S.BODYTYPE = (SELECT BODYTYPE FROM CARTYPES WHERE CARTYPENO = '1' AND JISLINE = '2')
		) AS LINE2_CARTYPE1,
		(
			SELECT COUNT
			FROM SEQUENCES S JOIN CARTYPES C ON C.BODYTYPE = S.BODYTYPE AND C.JISLINE = S.JISLINE
			WHERE D.PRODDATE = S.PRODDATE AND 
					S.JISLINE = '2' AND 
					S.BODYTYPE = (SELECT BODYTYPE FROM CARTYPES WHERE CARTYPENO = '2' AND JISLINE = '2')
		) AS LINE2_CARTYPE2,
		(
			SELECT COUNT
			FROM SEQUENCES S JOIN CARTYPES C ON C.BODYTYPE = S.BODYTYPE AND C.JISLINE = S.JISLINE
			WHERE D.PRODDATE = S.PRODDATE AND 
					S.JISLINE = '2' AND 
					S.BODYTYPE = (SELECT BODYTYPE FROM CARTYPES WHERE CARTYPENO = '3' AND JISLINE = '2')
		) AS LINE2_CARTYPE3
	FROM Dates D
)
SELECT C.PRODDATE, 
		NVL(C.LINE1_CARTYPE1, 0) AS LINE1_CARTYPE1,
		NVL(C.LINE1_CARTYPE2, 0) AS LINE1_CARTYPE2,
		NVL(C.LINE1_CARTYPE3, 0) AS LINE1_CARTYPE3,
		NVL(C.LINE1_CARTYPE1, 0) + NVL(C.LINE1_CARTYPE2, 0) + NVL(C.LINE1_CARTYPE3, 0) AS LINE1_TOTAL, 
		NVL(C.LINE2_CARTYPE1, 0) AS LINE2_CARTYPE1,
		NVL(C.LINE2_CARTYPE2, 0) AS LINE2_CARTYPE2,
		NVL(C.LINE2_CARTYPE3, 0) AS LINE2_CARTYPE3,
		NVL(C.LINE2_CARTYPE1, 0) + NVL(C.LINE2_CARTYPE2, 0) + NVL(C.LINE2_CARTYPE3, 0) AS LINE2_TOTAL, 
		NVL(C.LINE1_CARTYPE1, 0) + NVL(C.LINE1_CARTYPE2, 0) + NVL(C.LINE1_CARTYPE3, 0) + NVL(C.LINE2_CARTYPE1, 0) + NVL(C.LINE2_CARTYPE2, 0) + NVL(C.LINE2_CARTYPE3, 0) AS TOTAL
FROM COUNTS C";

			return (_SQL, _parameters);
        }

        internal (string, OracleParameter[]) GetHourlySequenceCount(int prodDate)
        {
            OracleParameter[] _parameters = new OracleParameter[3];
            _parameters[0] = new OracleParameter("startTime", AppConstants.ProductionTime["PRODUCTION_START"]);
            _parameters[1] = new OracleParameter("endTime", AppConstants.ProductionTime["PRODUCTION_END"]);
            _parameters[2] = new OracleParameter("prodDate", prodDate);

			string _SQL = @"WITH Temp AS (
 	SELECT TO_CHAR(:startTime + LEVEL - 1, 'FM00') || ':00 - ' || TO_CHAR(:startTime + LEVEL) || ':00' AS TIME
 	FROM dual
 	CONNECT BY LEVEL <= (:endTime - :startTime)
),
SeqInfo AS (
	SELECT t.JISSTATIONCODE, SUBSTR(t.JISORDERDATE, 1, 8) AS ProductionDate, SUBSTR(TO_CHAR(t.TIMESEQ, 'YYYYMMDDHH24'), 9, 2) AS TIME, t.JISLINE, SUBSTR(BODYNUM, 1, 2) AS BODYTYPE, COUNT(SUBSTR(BODYNUM, 1, 2)) AS COUNT
	FROM IF_SEQINFO t
	WHERE SUBSTR(t.JISORDERDATE, 1, 8) IN (:prodDate)
	GROUP BY t.JISLINE, SUBSTR(TO_CHAR(t.TIMESEQ, 'YYYYMMDDHH24'), 9, 2), SUBSTR(TO_CHAR(t.TIMESEQ, 'YYYYMMDDHH24'), 1, 8), SUBSTR(BODYNUM, 1, 2), t.JISSTATIONCODE, SUBSTR(t.JISORDERDATE, 1, 8)
),
CARTYPES AS (
	SELECT 1 AS JISLINE, CARTYPENO, CARTYPE, BODYTYPE
	FROM GLOVISFINAL1.CARTYPEMAPPING
	UNION ALL
	SELECT 2 AS JISLINE, CARTYPENO, CARTYPE, BODYTYPE
	FROM GLOVISFINAL2.CARTYPEMAPPING
),
SEQCOUNT AS (
	SELECT t.TIME AS TIME,
		(SELECT S.COUNT
		FROM SEQINFO S JOIN CARTYPES C ON (S.BODYTYPE = C.BODYTYPE AND S.JISLINE = C.JISLINE)
		WHERE S.JISLINE = 1 AND C.CARTYPENO = 1 AND S.TIME = SUBSTR(t.TIME, 1, 2)
		) AS LINE1_CARTYPE1,
		(SELECT S.COUNT
		FROM SEQINFO S JOIN CARTYPES C ON (S.BODYTYPE = C.BODYTYPE AND S.JISLINE = C.JISLINE)
		WHERE S.JISLINE = 1 AND C.CARTYPENO = 2 AND S.TIME = SUBSTR(t.TIME, 1, 2)
		)AS LINE1_CARTYPE2,
		(SELECT S.COUNT
		FROM SEQINFO S JOIN CARTYPES C ON (S.BODYTYPE = C.BODYTYPE AND S.JISLINE = C.JISLINE)
		WHERE S.JISLINE = 1 AND C.CARTYPENO = 3 AND S.TIME = SUBSTR(t.TIME, 1, 2)
		)AS LINE1_CARTYPE3,
		(SELECT S.COUNT
		FROM SEQINFO S JOIN CARTYPES C ON (S.BODYTYPE = C.BODYTYPE AND S.JISLINE = C.JISLINE)
		WHERE S.JISLINE = 2 AND C.CARTYPENO = 1 AND S.TIME = SUBSTR(t.TIME, 1, 2)
		)AS LINE2_CARTYPE1,
		(SELECT S.COUNT
		FROM SEQINFO S JOIN CARTYPES C ON (S.BODYTYPE = C.BODYTYPE AND S.JISLINE = C.JISLINE)
		WHERE S.JISLINE = 2 AND C.CARTYPENO = 2 AND S.TIME = SUBSTR(t.TIME, 1, 2)
		)AS LINE2_CARTYPE2,
		(SELECT S.COUNT
		FROM SEQINFO S JOIN CARTYPES C ON (S.BODYTYPE = C.BODYTYPE AND S.JISLINE = C.JISLINE)
		WHERE S.JISLINE = 2 AND C.CARTYPENO = 3 AND S.TIME = SUBSTR(t.TIME, 1, 2)
		)AS LINE2_CARTYPE3
	FROM Temp t
)
SELECT 
	S.TIME, 
	NVL(S.LINE1_CARTYPE1, 0) AS LINE1_CARTYPE1, 
	NVL(S.LINE1_CARTYPE2, 0) AS LINE1_CARTYPE2, 
	NVL(S.LINE1_CARTYPE3, 0) AS LINE1_CARTYPE3,
	NVL(S.LINE1_CARTYPE1, 0) + NVL(S.LINE1_CARTYPE2, 0) + NVL(S.LINE1_CARTYPE3, 0) AS LINE1_TOTAL,
	NVL(S.LINE2_CARTYPE1, 0) AS LINE2_CARTYPE1, 
	NVL(S.LINE2_CARTYPE2, 0) AS LINE2_CARTYPE2, 
	NVL(S.LINE2_CARTYPE3, 0) AS LINE2_CARTYPE3,
	NVL(S.LINE2_CARTYPE1, 0) + NVL(S.LINE2_CARTYPE2, 0) + NVL(S.LINE2_CARTYPE3, 0) AS LINE2_TOTAL,
	NVL(S.LINE1_CARTYPE1, 0) + NVL(S.LINE1_CARTYPE2, 0) + NVL(S.LINE1_CARTYPE3, 0) + NVL(S.LINE2_CARTYPE1, 0) + NVL(S.LINE2_CARTYPE2, 0) + NVL(S.LINE2_CARTYPE3, 0) AS TOTAL
FROM SEQCOUNT S
ORDER BY S.TIME ASC";

            return (_SQL, _parameters);
        }
        #endregion

        #region methods
        internal void UpdateDailySequenceCount(DataTable dt)
		{	
			if(dt == null) { return; }

			lock (_dailySequenceCount)
			{
                _dailySequenceCount.Dispose();
                _dailySequenceCount = dt.Copy();
				
				foreach(DataColumn column in _dailySequenceCount.Columns)
				{
					if(column.ColumnName.Contains("LINE") && column.ColumnName.Contains("CARTYPE"))
					{
						column.ColumnName = AppConstants.CARTYPES[column.ColumnName];
						continue;
					}
				}
            }

			EventAggregator.Instance.Publish(new DailySequenceUpdatedEvent());
		}

        internal void UpdateHourlySequenceCount(DataTable dt)
        {
            if (dt == null) { return; }

            lock (_hourlySequenceCount)
            {
                _hourlySequenceCount.Dispose();
                _hourlySequenceCount = dt.Copy();

                foreach (DataColumn column in _hourlySequenceCount.Columns)
                {
                    if (column.ColumnName.Contains("LINE") && column.ColumnName.Contains("CARTYPE"))
                    {
                        column.ColumnName = AppConstants.CARTYPES[column.ColumnName];
                        continue;
                    }
                }
            }

            EventAggregator.Instance.Publish(new HourlySequenceUpdatedEvent());
        }

        internal void InitializeDailySequenceCount(DataTable dt)
		{
			try
			{
				foreach (DataRow row in dt.Rows)
				{
					string _columnName = "LINE" + Convert.ToInt32(row["JISLINE"]) + "_CARTYPE" + row["CARTYPENO"].ToString();
					AppConstants.CARTYPES[_columnName] = row["LINECARTYPE"].ToString();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[{nameof(InitializeDailySequenceCount)}] {ex.Message}");
			}
		}
        #endregion
    }
}
