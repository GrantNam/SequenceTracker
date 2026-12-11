using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequenceTracker
{
    internal class SearchEventArgs : EventArgs
    {
        internal DateTime _startDate;
        internal DateTime _endDate;
        internal int _prodDate;

        internal bool _isAutoRefresh;

        public SearchEventArgs() { }

        //EventArgs for Daily Sequence Search
        public SearchEventArgs(DateTime startDate, DateTime endDate, bool isAutoRefresh)
        {
            _startDate = startDate;
            _endDate = endDate;
            _isAutoRefresh = isAutoRefresh;
        }

        //eventArgs for Hourly Sequence Search
        public SearchEventArgs(int prodDate, bool isAutoRefresh)
        {
            _prodDate = prodDate;
            _isAutoRefresh = isAutoRefresh;
        }

        public SearchEventArgs(bool isAutoRefresh)
        {
            _isAutoRefresh = isAutoRefresh;
        }
    }
}
