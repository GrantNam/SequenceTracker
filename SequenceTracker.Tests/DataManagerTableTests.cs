using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Xunit;

namespace SequenceTracker.Tests
{
    // These tests feed DataManager hand-built DataTables, the same shape Oracle would return,
    // so the column-mapping logic is tested without a database.
    [Collection(GlobalStateCollection.Name)]
    public class DataManagerTableTests : IDisposable
    {
        private readonly Dictionary<string, string> _originalCarTypes;

        public DataManagerTableTests()
        {
            // xUnit creates a new instance of this class per test: snapshot the static map here...
            _originalCarTypes = new Dictionary<string, string>(AppConstants.CARTYPES);
        }

        public void Dispose()
        {
            // ...and restore it afterwards so one test's mapping can't leak into another.
            AppConstants.CARTYPES.Clear();
            foreach (var pair in _originalCarTypes)
            {
                AppConstants.CARTYPES[pair.Key] = pair.Value;
            }
        }

        // Shape of the GetCarTypes() result: JISLINE comes back as the string '1' / '2'.
        private static DataTable CarTypeRows(params (string jisLine, int carTypeNo, string lineCarType)[] rows)
        {
            var dt = new DataTable();
            dt.Columns.Add("CARTYPENO", typeof(decimal));
            dt.Columns.Add("JISLINE", typeof(string));
            dt.Columns.Add("BODYTYPE", typeof(string));
            dt.Columns.Add("LINECARTYPE", typeof(string));
            foreach (var r in rows)
            {
                dt.Rows.Add(r.carTypeNo, r.jisLine, "XX", r.lineCarType);
            }
            return dt;
        }

        // Shape of the GetDailySequenceCount() result.
        private static DataTable DailyCountTable()
        {
            var dt = new DataTable();
            foreach (var name in new[]
            {
                "PRODDATE",
                "LINE1_CARTYPE1", "LINE1_CARTYPE2", "LINE1_CARTYPE3", "LINE1_TOTAL",
                "LINE2_CARTYPE1", "LINE2_CARTYPE2", "LINE2_CARTYPE3", "LINE2_TOTAL",
                "TOTAL"
            })
            {
                dt.Columns.Add(name, name == "PRODDATE" ? typeof(string) : typeof(decimal));
            }
            dt.Rows.Add("20261207", 10m, 20m, 30m, 60m, 1m, 2m, 3m, 6m, 66m);
            return dt;
        }

        private static string[] ColumnNames(DataTable dt)
        {
            return dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        }

        [Fact]
        public void InitializeDailySequenceCount_MapsEachCarTypeRowToDisplayName()
        {
            var dataManager = new DataManager();

            dataManager.InitializeDailySequenceCount(CarTypeRows(
                ("1", 1, "Line1-NE"),
                ("2", 3, "Line2-MX5")));

            Assert.Equal("Line1-NE", AppConstants.CARTYPES["LINE1_CARTYPE1"]);
            Assert.Equal("Line2-MX5", AppConstants.CARTYPES["LINE2_CARTYPE3"]);
            // Entries not in the result keep their previous value.
            Assert.Equal("LINE1_CARTYPE2", AppConstants.CARTYPES["LINE1_CARTYPE2"]);
        }

        [Fact]
        public void InitializeDailySequenceCount_EmptyResult_LeavesMapUnchanged()
        {
            var dataManager = new DataManager();

            dataManager.InitializeDailySequenceCount(CarTypeRows());

            Assert.Equal(_originalCarTypes, AppConstants.CARTYPES);
        }

        [Fact]
        public void UpdateDailySequenceCount_RenamesCarTypeColumns_AndKeepsOthers()
        {
            var dataManager = new DataManager();
            dataManager.InitializeDailySequenceCount(CarTypeRows(
                ("1", 1, "Line1-A"), ("1", 2, "Line1-B"), ("1", 3, "Line1-C"),
                ("2", 1, "Line2-A"), ("2", 2, "Line2-B"), ("2", 3, "Line2-C")));

            dataManager.UpdateDailySequenceCount(DailyCountTable());

            Assert.Equal(
                new[]
                {
                    "PRODDATE",
                    "Line1-A", "Line1-B", "Line1-C", "LINE1_TOTAL",
                    "Line2-A", "Line2-B", "Line2-C", "LINE2_TOTAL",
                    "TOTAL"
                },
                ColumnNames(dataManager._dailySequenceCount));
        }

        [Fact]
        public void UpdateDailySequenceCount_KeepsRowValues()
        {
            var dataManager = new DataManager();

            dataManager.UpdateDailySequenceCount(DailyCountTable());

            DataRow row = dataManager._dailySequenceCount.Rows[0];
            Assert.Equal("20261207", row["PRODDATE"]);
            Assert.Equal(60m, row["LINE1_TOTAL"]);
            Assert.Equal(66m, row["TOTAL"]);
        }

        [Fact]
        public void UpdateDailySequenceCount_StoresACopy_NotTheCallersTable()
        {
            var dataManager = new DataManager();
            var input = DailyCountTable();

            dataManager.UpdateDailySequenceCount(input);

            Assert.NotSame(input, dataManager._dailySequenceCount);
            // The caller's column names must not be renamed in place.
            Assert.Contains("LINE1_CARTYPE1", ColumnNames(input));
        }

        [Fact]
        public void UpdateDailySequenceCount_PublishesDailySequenceUpdatedEvent()
        {
            var dataManager = new DataManager();
            int published = 0;
            Action<DailySequenceUpdatedEvent> handler = e => published++;
            EventAggregator.Instance.Subscribe(handler);
            try
            {
                dataManager.UpdateDailySequenceCount(DailyCountTable());
            }
            finally
            {
                EventAggregator.Instance.Unsubscribe(handler);
            }

            Assert.Equal(1, published);
        }

        [Fact]
        public void UpdateDailySequenceCount_Null_KeepsOldDataAndDoesNotPublish()
        {
            var dataManager = new DataManager();
            dataManager.UpdateDailySequenceCount(DailyCountTable());
            DataTable before = dataManager._dailySequenceCount;

            int published = 0;
            Action<DailySequenceUpdatedEvent> handler = e => published++;
            EventAggregator.Instance.Subscribe(handler);
            try
            {
                dataManager.UpdateDailySequenceCount(null);
            }
            finally
            {
                EventAggregator.Instance.Unsubscribe(handler);
            }

            Assert.Same(before, dataManager._dailySequenceCount);
            Assert.Equal(0, published);
        }

        [Fact]
        public void UpdateHourlySequenceCount_Null_KeepsOldDataAndDoesNotPublish()
        {
            var dataManager = new DataManager();
            DataTable dt = new DataTable();

            dt.Columns.Add("Time", typeof(string));
            dt.Columns.Add("LINE1_CARTYPE1", typeof(int));
            dt.Columns.Add("LINE1_CARTYPE2", typeof(int));
            dt.Columns.Add("LINE1_CARTYPE3", typeof(int));
            dt.Columns.Add("LINE1_Total", typeof(int));
            dt.Columns.Add("LINE2_CARTYPE1", typeof(int));
            dt.Columns.Add("LINE2_CARTYPE2", typeof(int));
            dt.Columns.Add("LINE2_CARTYPE3", typeof(int));
            dt.Columns.Add("LINE2_Total", typeof(int));
            dt.Columns.Add("TOTAL", typeof(int));

            dt.Rows.Add("06:00 - 07:00", 5, 0, 0, 5, 1, 2, 0, 3, 0);

            dataManager.UpdateHourlySequenceCount(dt);

            DataTable before = dataManager._hourlySequenceCount;

            int published = 0;

            Action<HourlySequenceUpdatedEvent> handler = e => { published++; };

            EventAggregator.Instance.Subscribe(handler);

            try
            {
                dataManager.UpdateHourlySequenceCount(null);
            }
            finally
            {
                EventAggregator.Instance.Unsubscribe(handler);
            }

            Assert.Same(before, dataManager._hourlySequenceCount);
            Assert.Equal(0, published);
        }

        [Fact]
        public void UpdateHourlySequenceCount_RenamesColumns_AndPublishesHourlyEvent()
        {
            var dataManager = new DataManager();
            dataManager.InitializeDailySequenceCount(CarTypeRows(("2", 2, "Line2-B")));

            var input = new DataTable();
            input.Columns.Add("TIME", typeof(string));
            input.Columns.Add("LINE2_CARTYPE2", typeof(decimal));
            input.Columns.Add("TOTAL", typeof(decimal));
            input.Rows.Add("06:00 - 7:00", 5m, 5m);

            int published = 0;
            Action<HourlySequenceUpdatedEvent> handler = e => published++;
            EventAggregator.Instance.Subscribe(handler);
            try
            {
                dataManager.UpdateHourlySequenceCount(input);
            }
            finally
            {
                EventAggregator.Instance.Unsubscribe(handler);
            }

            Assert.Equal(new[] { "TIME", "Line2-B", "TOTAL" }, ColumnNames(dataManager._hourlySequenceCount));
            Assert.Equal(1, published);
        }
    }
}
