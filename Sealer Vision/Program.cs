using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;

namespace FAVIS
{
    static class Program
    {
        public static lblPosition_2 MainForm;
        
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Process[] Myprocess;
            Myprocess = Process.GetProcessesByName("Sealer");
            // Test to see if the process is responding.
            if (Myprocess.Length > 1)
            {
                MessageBox.Show("This Program is Already Running...");
            }
            else
            {
                MainForm = new lblPosition_2();
                Application.Run(MainForm);
            }
        }
    }
}
