using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FAVIS
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();

            tmr_Start = new Timer();
            tmr_Start.Interval = 50;
            tmr_Start.Tick += new EventHandler(tmr_Start_Tick);

            CheckForIllegalCrossThreadCalls = false;

        }

        private void FormStart_Load(object sender, EventArgs e)
        {
            SetCtlsBackGroundClear();   // 라벨, 체크박스 콘트롤 배경 투명하게

            lbl_Title.Text = Application.ProductName;
            lbl_Version.Text = "Ver " + Application.ProductVersion;

            pBar_Loading.Style = ProgressBarStyle.Continuous;
            pBar_Loading.Minimum = 0;
            pBar_Loading.Maximum = 100;
            pBar_Loading.Step = 1;
            pBar_Loading.Value = 0;

            //tmr_Start.Start();
        }

        private void tmr_Start_Tick(object sender, EventArgs e)
        {
            // 한 스텝 이동
            pBar_Loading.PerformStep();

            lbl_Percent.Text = pBar_Loading.Value + " % Complete";
            // 타이머 중지 조건
            if (pBar_Loading.Value == pBar_Loading.Maximum)
            {
                tmr_Start.Stop();

                System.Threading.Thread.Sleep(1000);        // 지정된 ms 시간 딜레이

                this.Visible = false;

                lblPosition_2 frmMain = new lblPosition_2();
                frmMain.StartPosition = FormStartPosition.CenterScreen;
                frmMain.Show();

                
            }            
        }

        public void UpdateProgressBar(int value)
        {
            pBar_Loading.Value = value;
        }

        /// <summary>
        /// 배경이 있는 컨트롤 투명처리
        /// </summary>
        private void SetCtlsBackGroundClear()
        {
            Control.ControlCollection coll = this.Controls;
            foreach (Control c in coll)
            {
                if (c != null)
                {
                    // CheckBox , Lable인 컨트롤의 경우 투명하게 처리합니다.
                    if (c.GetType() == typeof(CheckBox) || c.GetType() == typeof(Label))
                    {
                        c.BackColor = Color.FromArgb(0, 0, 0, 0);
                    }

                }

            }
        }
    }
}
