using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SequenceTracker
{
    internal class DataGridView_DB : DataGridView
    {

        //Constructor
        //-------------------------------------------------------
        public DataGridView_DB()
        {
            this.DoubleBuffered = true;
            this.AutoGenerateColumns = true;
        }
    }
}
