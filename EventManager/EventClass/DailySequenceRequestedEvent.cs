using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequenceTracker
{
    internal class DailySequenceRequestedEvent
    {
        internal DateTime _startDate { get; set; }
        internal DateTime _endDate { get; set; }

        public DailySequenceRequestedEvent()
        {

        }
        internal DailySequenceRequestedEvent(DateTime startDate, DateTime endDate): this()
        {
            _startDate = startDate;
            _endDate = endDate;
        }
    }
}
