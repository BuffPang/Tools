using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Collector_Area_Item_Editor
{
    static class Program
    {
        public static Main mainForm;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            mainForm = new Main();
            Application.Run(mainForm);
        }
    }
}
