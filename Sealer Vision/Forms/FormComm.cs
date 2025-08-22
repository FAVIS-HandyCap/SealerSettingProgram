using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MVSol;

namespace FAVIS
{
    public partial class FormComm : Form
    {
        //private FormMain m_Parent;

        private CheckBox[] checkBoxInputState;
        private CheckBox[] checkBoxOutputState;

        public FormComm()
        {            
            InitializeComponent();

            checkBoxInputState = new CheckBox[16];

            for (int i = 0; i < 16; i++)
            {
                String temp = "chkInputState_" + i.ToString();
                checkBoxInputState[i] = this.Controls.Find(temp, true).FirstOrDefault() as CheckBox;
                checkBoxInputState[i] = new CheckBox();
            }

            this.checkBoxOutputState = new System.Windows.Forms.CheckBox[16];
            for (int i = 0; i < 16; i++)
            {
                this.checkBoxOutputState[i] = new System.Windows.Forms.CheckBox();
            }

            for (int i = 0; i < 16; i++)
            {
                String temp = "checkBoxOutputState_" + i.ToString();
                checkBoxOutputState[i] = this.Controls.Find(temp, true).FirstOrDefault() as CheckBox;
                checkBoxOutputState[i].Tag = i;
                checkBoxOutputState[i].Click += new System.EventHandler(checkBoxOutputState_Click);
            }
        }

        private void FormComm_Load(object sender, EventArgs e)
        {
            Timer_DI.Start();

            DisplaySystemInfo();



            //m_Parent = (FormMain)this.MdiParent;
        }

        private void checkBoxOutputState_Click(object sender, EventArgs e)
        {
            int index = (int)((CheckBox)sender).Tag;
            bool value = CMVSol_DIO.pci.MvsGetDOValueCh(0, index);
            CMVSol_DIO.pci.MvsSetDOValueCh(0, index, !value);
        }

        private void FormComm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Timer_DI.Stop();
            Dispose();
        }

        private void BtnSiemensConnect_Click(object sender, EventArgs e)
        {

        }

        private void Timer_DI_Tick(object sender, EventArgs e)
        {
            /*
            for (int i = 0; i < 16; i++)
            {
                checkBoxInputState[i].Checked = CMVSol_DIO.pci.MvsGetDIValueCh(0, i);
            }
            */
            Program.MainForm.ReadCommData();

            txtReadData_Reset.Text = CGlobal.m_stReadDataAdd.nReset.ToString();
            txtReadData_Move.Text = CGlobal.m_stReadDataAdd.nMove.ToString();
            txtReadData_SystemInit.Text = CGlobal.m_stReadDataAdd.nTrigger.ToString();
            txtReadData_Start.Text = CGlobal.m_stReadDataAdd.nComplete.ToString();
            txtReadData_NofSection.Text = CGlobal.m_stReadDataAdd.nNumOfSection.ToString();
            txtReadData_Model.Text = CGlobal.m_stReadDataAdd.nModelNum.ToString();
            txtReadData_SeqNum.Text = CGlobal.m_stReadDataAdd.strSeqNumber;
            txtReadData_BodyNum.Text = CGlobal.m_stReadDataAdd.strBodyNumber;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnOptionSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Save Option Parameters ?", "VISION INSPECTION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            CGlobal.m_stOption.strRead_IP = TxtRead_IP.Text;
            CGlobal.m_stOption.nRead_Port = Convert.ToInt32(TxtRead_Port.Text);
            CGlobal.m_stOption.nRead_DBNum = Convert.ToInt32(TxtRead_DBNum.Text);

            CGlobal.m_stOption.strWrite_IP = TxtWrite_IP.Text;
            CGlobal.m_stOption.nWrite_Port = Convert.ToInt32(TxtWrite_Port.Text);
            CGlobal.m_stOption.nWrite_DBNum = Convert.ToInt32(TxtWrite_DBNum.Text);

            SaveSystemInfo();
        }

        public void DisplaySystemInfo()
        {
            TxtRead_IP.Text = CGlobal.m_stOption.strRead_IP;
            TxtRead_Port.Text = CGlobal.m_stOption.nRead_Port.ToString();
            TxtRead_DBNum.Text = CGlobal.m_stOption.nRead_DBNum.ToString();

            TxtWrite_IP.Text = CGlobal.m_stOption.strWrite_IP;
            TxtWrite_Port.Text = CGlobal.m_stOption.nWrite_Port.ToString();
            TxtWrite_DBNum.Text = CGlobal.m_stOption.nWrite_DBNum.ToString();
        }

        public void SaveSystemInfo()
        {
            string strIniFile = Application.StartupPath + "\\CONFIG\\System.ini";

            string strSection;
            string strKey;
            string strValue;

            strSection = "SYSTEM";

            CINIFile CxIni = new CINIFile();

            CxIni.set_INI_Path(strIniFile);

            strKey = "READ_IP";
            strValue = CGlobal.m_stOption.strRead_IP;
            CxIni.WriteValue(strSection, strKey, strValue);

            strKey = "READ_PORT";
            strValue = CGlobal.m_stOption.nRead_Port.ToString();
            CxIni.WriteValue(strSection, strKey, strValue);

            strKey = "READ_DBNUM";
            strValue = CGlobal.m_stOption.nRead_DBNum.ToString();
            CxIni.WriteValue(strSection, strKey, strValue);

            strKey = "WRITE_IP";
            strValue = CGlobal.m_stOption.strWrite_IP;
            CxIni.WriteValue(strSection, strKey, strValue);

            strKey = "WRITE_PORT";
            strValue = CGlobal.m_stOption.nWrite_Port.ToString();
            CxIni.WriteValue(strSection, strKey, strValue);

            strKey = "WRITE_DBNUM";
            strValue = CGlobal.m_stOption.nWrite_DBNum.ToString();
            CxIni.WriteValue(strSection, strKey, strValue);
        }

        private void btnWriteData_Result_Click(object sender, EventArgs e)
        {
            Program.MainForm.WriteCommDataAdd(2, Convert.ToInt16(txtWriteData_Result.Text));
        }

        private void btnWriteData_Ready_Click(object sender, EventArgs e)
        {
            Program.MainForm.WriteCommDataAdd(1, Convert.ToInt16(txtWriteData_Ready.Text));
        }

        private void btnWriteData_Auto_Click(object sender, EventArgs e)
        {
            //Program.MainForm.WriteCommDataAdd(3, Convert.ToInt16(txtWriteData_Auto.Text));
        }

        //private void btnWriteData_SysInitACK_Click(object sender, EventArgs e)
        //{
        //    Program.MainForm.WriteCommDataAdd(3, Convert.ToInt16(txtWriteData_SysInitACK.Text));
        //}
    }
}
