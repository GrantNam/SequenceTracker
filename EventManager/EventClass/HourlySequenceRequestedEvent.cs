using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequenceTracker
{
    internal class HourlySequenceRequestedEvent
    {
        internal readonly int _prodDate;
        public HourlySequenceRequestedEvent() { }
        internal HourlySequenceRequestedEvent(int prodDate) : this()
        {
            _prodDate = prodDate;
        }
    }
}
