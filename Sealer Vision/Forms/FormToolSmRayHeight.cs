using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Cognex.VisionPro;

namespace FAVIS
{
    public partial class FormToolSmRayHeight : Form
    {
        public FormToolSmRayHeight()
        {
            InitializeComponent();
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT)
            {
                MessageBox.Show("Not SMRAY_HEIGHT tool!");
                return;
            }

            CSmRay_HeightTool tool = (CSmRay_HeightTool)Program.MainForm.m_frmSetup.m_SelectedTool;

 
            textBox_Blob_Threshold.Text = tool.m_nThBlob.ToString();
            textBlobMin.Text = tool.m_nBlobMin.ToString();
            textBlobMax.Text = tool.m_nBlobMax.ToString();
            textConnectivityMin.Text = tool.m_nBlobConnetivityMin.ToString();
            textMorphologyCount.Text = tool.m_nBlobMorpology.ToString();

            if (tool.m_nBlobMorpologyDilate == 1)
            {
                chkDilate.Checked = true;
            }
            else
            {
                chkDilate.Checked = false;
            }

            textHeightZero.Text = tool.m_nHeightZeroFixValue.ToString();
            textHeightMax.Text = tool.m_nHeightMaxValue.ToString();
        }

        private void button_Find_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CSmRay_HeightTool tool = (CSmRay_HeightTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            //Fixture는 적용안함!
            tool.m_fFixtDistX = 0;
            tool.m_fFixtDistY = 0;

            tool.Run(Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, Program.MainForm.m_frmSetup.cogDisplay_Setup);
        }

        private void button_Region_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CSmRay_HeightTool tool = (CSmRay_HeightTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((ICogGraphicInteractive)tool.m_SearchRegion, null, false);
        }

        private void button_Apply_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to apply?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            //test
            //Program.MainForm.m_frmSetup.m_SelectedTool.m_nSearchRegionType;

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT)
            {
                MessageBox.Show("Not SMRAY_HEIGHT tool!");
                return;
            }

            CSmRay_HeightTool tool = (CSmRay_HeightTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.m_nThBlob = Convert.ToInt32(textBox_Blob_Threshold.Text);
            tool.m_nBlobMin = Convert.ToInt32(textBlobMin.Text);
            tool.m_nBlobMax = Convert.ToInt32(textBlobMax.Text);
            tool.m_nBlobConnetivityMin = Convert.ToInt16(textConnectivityMin.Text);
            tool.m_nBlobMorpology = Convert.ToInt16(textMorphologyCount.Text);

            if (chkDilate.Checked == true)
            {
                tool.m_nBlobMorpologyDilate = 1;
            }
            else
            {
                tool.m_nBlobMorpologyDilate = 0;
            }

            tool.m_nHeightZeroFixValue = Convert.ToInt32(textHeightZero.Text);
            tool.m_nHeightMaxValue = Convert.ToInt32(textHeightMax.Text);
     

            tool.SaveParam();
        }

      
    }
}
