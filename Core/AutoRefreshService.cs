using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SequenceTracker
{
    internal class AutoRefreshService
    {
        internal System.Windows.Forms.Timer _timer;
        internal Stopwatch _stopwatch;

        private readonly int _timerCheckInterval;
        private readonly int _autoRefreshInterval;

        internal bool autoRefreshEnabled = false;

        internal bool AutoRefreshEnabled
        {
            get
            {
                return autoRefreshEnabled;
            }
            set
            {
                if(value != autoRefreshEnabled)
                {
                    autoRefreshEnabled = value;

                    if(autoRefreshEnabled == true)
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

        public AutoRefreshService()
        {
            _timer = new System.Windows.Forms.Timer();
            _stopwatch = new Stopwatch();

            if (!int.TryParse(ConfigurationManager.AppSettings["TimerCheckInterval"], out _timerCheckInterval))
            {
                _timerCheckInterval = 5000;
                Debug.WriteLine($"{DateTime.Now} | AutoRefreshService.{MethodBase.GetCurrentMethod().Name} | Could not parse _timerCheckInterval - default ({_timerCheckInterval})");
            }

            if (!int.TryParse(ConfigurationManager.AppSettings["AutoRefreshInterval"], out _autoRefreshInterval))
            {
                _autoRefreshInterval = 1000;
                Debug.WriteLine($"{DateTime.Now} | AutoRefreshService.{MethodBase.GetCurrentMethod().Name} | Could not parse _autoRefreshInterval - default ({_autoRefreshInterval})");
            }

            _timer.Interval = _timerCheckInterval;
            _timer.Tick += OnTimerTick;
        }

        #region Events
        internal event EventHandler AutoRefreshInvoked;
        #endregion

        internal void OnTimerTick(object sender, EventArgs e)
        {
            if(_stopwatch.ElapsedMilliseconds > _autoRefreshInterval)
            {
                AutoRefreshInvoked?.Invoke(this, EventArgs.Empty);
                _stopwatch?.Restart();
            }
        }
    }
}
