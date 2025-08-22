using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FAVIS
{
    class Util
    {
        public static void Delay(Single DelayInMilliseconds)
        {

            DateTime STime = DateTime.Now;

            TimeSpan span;

            do
            {
                Application.DoEvents();

                System.Threading.Thread.Sleep(1);

                span = DateTime.Now - STime;

            } while (span.TotalMilliseconds < DelayInMilliseconds);

        }
    }
}
