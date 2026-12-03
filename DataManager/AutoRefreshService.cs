using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SequenceTracker
{
    internal class AutoRefreshService
    {
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Stopwatch _stopwatch;

        private readonly int _autoRefreshInterval;
        private readonly int _timerCheckInterval;


        internal static bool isOnAutoRefresh = false;
        private bool _autoRefreshEnabled = false;
        internal bool autoRefreshEnabled
        {
            get 
            {
                return _autoRefreshEnabled;
            }
            set
            {
                if (_autoRefreshEnabled != value)
                {
                    _autoRefreshEnabled = value;

                    if (value == true)
                    {
                        _timer.Start();
                        _stopwatch.Start();
                    }
                    else
                    {
                        _timer.Stop();
                        _stopwatch.Stop();
                    }
                }
            }
        }

        #region Constructor
        public AutoRefreshService() 
        {
            _timer = new System.Windows.Forms.Timer();
            _stopwatch = new Stopwatch();
            bool autoRefreshInterval = int.TryParse(ConfigurationManager.AppSettings["AutoRefreshInterval"], out _autoRefreshInterval);
            bool timerCheckInterval = int.TryParse(ConfigurationManager.AppSettings["TimerCheckInterval"], out _timerCheckInterval);
            
            if (!autoRefreshInterval)
            {
                _autoRefreshInterval = 5000;
            }
            if (!timerCheckInterval)
            {
                _timerCheckInterval = 1000;
            }

            Initialize();
        }
        #endregion

        internal void Initialize()
        {
            _timer.Interval = _timerCheckInterval;
            _timer.Tick += OnTimerTick;
        }

        internal void OnTimerTick(object sender, EventArgs e)
        {
            if(!autoRefreshEnabled)
            {
                _stopwatch.Stop();
                _timer.Stop();
                isOnAutoRefresh = false;
                return;
            }

            if (_stopwatch.ElapsedMilliseconds > _autoRefreshInterval)
            {
                _stopwatch.Restart();

                if (!isOnAutoRefresh)
                {
                    isOnAutoRefresh = true;
                    EventAggregator.Instance.Publish(new AutoRefreshRequestedEvent());
                }
                else
                {
                    if (OracleManager.Instance.isTaskQueueEmpty())
                    {
                        EventAggregator.Instance.Publish(new AutoRefreshRequestedEvent());
                    }
                }
            }
        }
    }
}
