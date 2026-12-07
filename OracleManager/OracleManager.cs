using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace SequenceTracker
{
    internal class OracleManager
    {   
        //TaskQueue
        private readonly ConcurrentQueue<Action> taskQueue = new ConcurrentQueue<Action>();

        //Thread
        //--------------------------------------------
        internal Thread _workerThread;

        //Events
        //--------------------------------------------
        AutoResetEvent _oracleSignal = new AutoResetEvent(false);

        //Flags
        //--------------------------------------------
        internal bool threadRunning = false;

        //Constructor
        //--------------------------------------------
        public OracleManager()
        {
        }

        private static readonly OracleManager _Instance = new OracleManager();
        public static OracleManager Instance
        {
            get
            {
                return _Instance;
            }
        }

        //Initialization
        //---------------------------------------------
        internal void Initialize()
        {
            Start();
        }

        //Thread Control
        //-----------------------------------------------
        internal void Start()
        {
            _workerThread = new Thread(ThreadWork);
            threadRunning = true;
            _workerThread.Start();
        }
        internal void Stop()
        {
            threadRunning = false;
            _workerThread.Abort();
        }
        internal void ThreadWork()
        {
            Action task;

            Console.WriteLine("Oracle Thread Running...\n\n");

            while (threadRunning)
            {
                while (taskQueue.TryDequeue(out task))
                {
                    try
                    {
                        task();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[{nameof(ThreadWork)}] {ex.Message}");
                    }
                }

                _oracleSignal.WaitOne();
            }
        }

        internal void Signal()
        {
            _oracleSignal.Set();
        }

        public void AddTask(Action task)
        {
            if (!threadRunning)
            {
                threadRunning = true;
            }
            taskQueue.Enqueue(task);
            Signal();
        }
        internal void GetDataEnqueue(string SQL, OracleParameter[] parameters, string oracleSchema, Action<DataTable> callback)
        {
            Action task = () =>
            {
                DataTable callbackData = new DataTable();

                callback(GetData(SQL, parameters, oracleSchema));
            };

            AddTask(task);
        }

        internal DataTable GetData(string SQL, OracleParameter[] parameters, string oracleSchema)
        {
            DataTable _dataTable = new DataTable();

            try
            {
                string ConnectionString = ConfigurationManager.ConnectionStrings[oracleSchema].ConnectionString;

                using (OracleConnection connection = new OracleConnection(ConnectionString))
                {

                    using (OracleDataAdapter adapter = new OracleDataAdapter(SQL, ConnectionString))
                    {
                        adapter.SelectCommand.BindByName = true;

                        foreach (OracleParameter parameter in parameters)
                        {
                            adapter.SelectCommand.Parameters.Add(parameter);
                        }

                        adapter.Fill(_dataTable);
                    }
                }
            }
            catch (OracleException ex)
            {
                Console.WriteLine($"[{nameof(GetData)}] {ex.Message}");
            }

            return _dataTable;
        }
        internal bool IsEmptyTaskQueue()
        {
            if(taskQueue == null)
            {
                throw new Exception("TaskQueue is null");
            }

            return taskQueue.IsEmpty;
        }
    } 
}
