using System;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using Xunit;

namespace SequenceTracker.Tests
{
    // The query builders are pure: they only return SQL text and parameters.
    // No database connection is opened, so these run anywhere (including CI).
    public class DataManagerQueryTests
    {
        private static object ParamValue(OracleParameter[] parameters, string name)
        {
            return parameters.Single(p => p.ParameterName == name).Value;
        }

        [Fact]
        public void GetDailySequenceCount_FormatsDatesAsYyyyMMdd()
        {
            var dataManager = new DataManager();

            var (sql, parameters) = dataManager.GetDailySequenceCount(
                new DateTime(2026, 3, 5, 14, 30, 0),
                new DateTime(2026, 12, 7));

            Assert.Equal(2, parameters.Length);
            Assert.Equal("20260305", ParamValue(parameters, "startDate"));
            Assert.Equal("20261207", ParamValue(parameters, "endDate"));
        }

        [Fact]
        public void GetDailySequenceCount_SqlUsesEveryBindVariable()
        {
            // BindByName = true in OracleManager, so every parameter must appear in the SQL by name.
            var dataManager = new DataManager();

            var (sql, parameters) = dataManager.GetDailySequenceCount(DateTime.Today, DateTime.Today);

            foreach (var p in parameters)
            {
                Assert.Contains(":" + p.ParameterName, sql);
            }
        }

        [Fact]
        public void GetHourlySequenceCount_UsesProductionWindowFromAppConstants()
        {
            var dataManager = new DataManager();

            var (sql, parameters) = dataManager.GetHourlySequenceCount(20261207);

            Assert.Equal(3, parameters.Length);
            Assert.Equal(AppConstants.ProductionTime["PRODUCTION_START"], ParamValue(parameters, "startTime"));
            Assert.Equal(AppConstants.ProductionTime["PRODUCTION_END"], ParamValue(parameters, "endTime"));
            Assert.Equal(20261207, ParamValue(parameters, "prodDate"));
        }

        [Fact]
        public void GetHourlySequenceCount_SqlUsesEveryBindVariable()
        {
            var dataManager = new DataManager();

            var (sql, parameters) = dataManager.GetHourlySequenceCount(20261207);

            foreach (var p in parameters)
            {
                Assert.Contains(":" + p.ParameterName, sql);
            }
        }

        [Fact]
        public void GetCarTypes_HasNoParameters_AndReadsBothLines()
        {
            var dataManager = new DataManager();

            var (sql, parameters) = dataManager.GetCarTypes();

            Assert.Empty(parameters);
            Assert.Contains("GlovisFinal1.CarTypeMapping", sql);
            Assert.Contains("GlovisFinal2.CarTypeMapping", sql);
        }

        [Fact]
        public void ProductionWindow_EndsAfterItStarts()
        {
            // The hourly query generates (end - start) rows with CONNECT BY LEVEL.
            // If someone edits these constants so end <= start, the query silently returns nothing.
            Assert.True(AppConstants.ProductionTime["PRODUCTION_END"] > AppConstants.ProductionTime["PRODUCTION_START"]);
        }
    }
}
