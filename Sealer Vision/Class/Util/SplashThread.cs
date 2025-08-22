using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace FAVIS
{
    class SplashThread
    {
        private Thread thread;
        private FormStart frmStart;
        private EventWaitHandle loaded;

        #region The functions related on Splash Form
        public SplashThread()
        {
            
            thread = new Thread(new ThreadStart(RunSplash));
            loaded = new EventWaitHandle(false, EventResetMode.ManualReset);
        }

        public void Open()
        {
            thread.Start();
        }

        public void Close()
        {
            loaded.WaitOne();

            frmStart.Invoke(new CloseCallback(frmStart.Close));
        }

        public void Join()
        {
            thread.Join();
        }

        public void UpdateProgressBar(int value)
        {
            loaded.WaitOne();
            frmStart.Invoke(new UpdateProgressCallback(frmStart.UpdateProgressBar), value);
        }

        public void SetStatus(string str)
        {
            frmStart.lbl_Status.Text = str;
        }

        private void RunSplash()
        {
            frmStart = new FormStart();
            frmStart.Load += new EventHandler(OnLoad);
            frmStart.ShowDialog();
        }

        void OnLoad(object sender, EventArgs e)
        {
            loaded.Set();
        }

        private delegate void CloseCallback();
        private delegate void UpdateProgressCallback(int value);
        private delegate void UpdateInitializingDesc_onList_Callback(string Description);

        #endregion
    }
}
