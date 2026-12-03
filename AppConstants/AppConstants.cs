using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SequenceTracker
{
    internal static class AppConstants
    {   
        //Dictionaries
        //-------------------------------------------------------------------------------------------
        public static readonly Dictionary<string, Color> Colors = new Dictionary<string, Color>()
        {   

            //Graphs
            //--------------------------------------------------------
            { "LINE_1_CARTYPE_1", ColorTranslator.FromHtml("#0080ff")},
            { "LINE_1_CARTYPE_2", ColorTranslator.FromHtml("#ffff00")},
            { "LINE_1_CARTYPE_3", ColorTranslator.FromHtml("#5a4ca5")},
            { "LINE_1_TOTAL", ColorTranslator.FromHtml("#ab0501")},
            { "LINE_2_CARTYPE_1", ColorTranslator.FromHtml("#043f77")},
            { "LINE_2_CARTYPE_2", ColorTranslator.FromHtml("#f7ac07")},
            { "LINE_2_CARTYPE_3", ColorTranslator.FromHtml("#ff00ff")},
            { "LINE_2_TOTAL", ColorTranslator.FromHtml("#008140")},
            { "TOTAL", ColorTranslator.FromHtml("#34ebc3")}
        };

        public static readonly Dictionary<string, Font> Fonts = new Dictionary<string, Font>()
        {   
            //DGV
            //-------------------------------------------------------------------------------------------------
            { "TABLE_HEADER", new Font(new FontFamily("Arial"), 14, FontStyle.Bold, GraphicsUnit.Pixel)},
            { "TABLE_TAB", new Font(new FontFamily("Arial"), 12, FontStyle.Bold, GraphicsUnit.Pixel)}
        };

        public static readonly Dictionary<LINE, string> Lines = new Dictionary<LINE, string>()
        {
            { LINE.FINAL_1, "P370"},
            { LINE.FINAL_2, "P375"},
            { LINE.TRIM_1, "P370"},
            { LINE.TRIM_2, "P375"},
            { LINE.DOOR_1, "P370"},
            { LINE.DOOR_2, "P375"}
        };

        public static Dictionary<string, string> CARTYPES = new Dictionary<string, string>()
        {
            { "LINE1_CARTYPE1", "LINE1_CARTYPE1"},
            { "LINE1_CARTYPE2", "LINE1_CARTYPE2"},
            { "LINE1_CARTYPE3", "LINE1_CARTYPE3"},
            { "LINE2_CARTYPE1", "LINE2_CARTYPE1"},
            { "LINE2_CARTYPE2", "LINE2_CARTYPE2"},
            { "LINE2_CARTYPE3", "LINE2_CARTYPE3"}
        };

        public static readonly Dictionary<string,int> ProductionTime = new Dictionary<string, int>()
        {
            { "PRODUCTION_START", 6},
            { "PRODUCTION_END", 25}
        };
    }

    //Enumerators
    //---------------------------------------------------------------------------------------------------
    internal enum LINE
    {
        FINAL_1 = 1,
        FINAL_2 = 2,
        TRIM_1 = 3,
        TRIM_2 = 4,
        DOOR_1 = 5,
        DOOR_2 = 6
    }
}
