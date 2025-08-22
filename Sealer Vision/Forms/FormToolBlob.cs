using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Cognex.VisionPro;

namespace FAVIS
{
    public partial class FormToolBlob : Form
    {


        public FormToolBlob()
        {
            InitializeComponent();
        }

        private void FormToolBlob_Load(object sender, EventArgs e)
        {
            
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.BLOB)
            {
                MessageBox.Show("Not Blob tool!");
                return;
            }

            CBlobTool tool = (CBlobTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            comboBox_Blob_RegionType.SelectedIndex = tool.m_nSearchRegionType;
            comboBox_Blob_Polarity.SelectedIndex = tool.m_nPolarity;

            textBox_Blob_Threshold.Text = tool.m_nThreshold.ToString();
            textBox_Blob_ConnectivityMin.Text = tool.m_nConnectivityMin.ToString();
            textBox_Blob_Min.Text = tool.m_nMinArea.ToString();
            textBox_Blob_Max.Text = tool.m_nMaxArea.ToString();

            if (tool.m_bOKCondition == true)
            {
                radioButton_InRangeOK.Checked = true;
                radioButton_InRangeNG.Checked = false;
            }
            else
            {
                radioButton_InRangeOK.Checked = false;
                radioButton_InRangeNG.Checked = true;
            }

            // Fixture
            comboBox_FixtureX.Items.Clear();
            comboBox_FixtureX.Items.Add("Not Use");
            comboBox_FixtureX.Text = "Not Use";

            comboBox_FixtureY.Items.Clear();
            comboBox_FixtureY.Items.Add("Not Use");
            comboBox_FixtureY.Text = "Not Use";

            // Color convert
            comboInputImage.Items.Clear();
            comboInputImage.Items.Add("Original");
            comboInputImage.Text = "Original";
            comboInputImage.SelectedIndex = 0;

            CInspect inspect = Program.MainForm.m_frmSetup.m_SelectedInspect;
            for (int i = 0; i < inspect.Get_ToolCount(); i++)
            {
                CTool tmp_tool = inspect.Get_Tool(i);

                // 자기 자신
                if (tool.GetName() == tmp_tool.GetName())
                {
                    continue;
                }

                if (tmp_tool.GetToolType() == TOOL_TYPE.PATTERN || tmp_tool.GetToolType() == TOOL_TYPE.BLOB || tmp_tool.GetToolType() == TOOL_TYPE.CALIPER)
                {
                    comboBox_FixtureX.Items.Add(tmp_tool.GetName());
                    comboBox_FixtureY.Items.Add(tmp_tool.GetName());
                }

                if (tmp_tool.GetToolType() == TOOL_TYPE.COLOR_CONVERT)
                {
                    comboInputImage.Items.Add(tmp_tool.GetName());
                }
            }


            for (int i = 0; i < comboBox_FixtureX.Items.Count; i++)
            {
                if (tool.m_strFixture_X == comboBox_FixtureX.Items[i].ToString())
                {
                    comboBox_FixtureX.SelectedIndex = i;
                }
            }

            for (int i = 0; i < comboBox_FixtureY.Items.Count; i++)
            {
                if (tool.m_strFixture_Y == comboBox_FixtureY.Items[i].ToString())
                {
                    comboBox_FixtureY.SelectedIndex = i;
                }
            }

            //for (int i = 0; i < comboInputImage.Items.Count; i++)
            //{
            //    if (tool.m_strColorConvertTool == comboInputImage.Items[i].ToString())
            //    {
            //        comboInputImage.SelectedIndex = i;
            //    }
            //}

        }

        private void button_Blob_Apply_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to apply?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.BLOB)
            {
                MessageBox.Show("Not Blob tool!");
                return;
            }

            CBlobTool tool = (CBlobTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.m_nSearchRegionType = comboBox_Blob_RegionType.SelectedIndex;
            tool.SetRegionType(tool.m_nSearchRegionType);

            tool.m_nPolarity = comboBox_Blob_Polarity.SelectedIndex;
            tool.m_nThreshold = Convert.ToInt32(textBox_Blob_Threshold.Text);
            tool.m_nConnectivityMin = Convert.ToInt32(textBox_Blob_ConnectivityMin.Text);
            tool.m_nMinArea = Convert.ToInt32(textBox_Blob_Min.Text);
            tool.m_nMaxArea = Convert.ToInt32(textBox_Blob_Max.Text);

            tool.m_bOKCondition = radioButton_InRangeOK.Checked;

            tool.m_strFixture_X = comboBox_FixtureX.SelectedItem.ToString();
            tool.m_strFixture_Y = comboBox_FixtureY.SelectedItem.ToString();

            //tool.m_strColorConvertTool = comboInputImage.SelectedItem.ToString();
               
            tool.SaveParam();
        }

        private void button_Blob_Region_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CBlobTool tool = (CBlobTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((ICogGraphicInteractive)tool.m_SearchRegion, null, false);
        }

        private void button_Blob_Find_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CBlobTool tool = (CBlobTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            tool.Run(Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, Program.MainForm.m_frmSetup.cogDisplay_Setup);
        }

       
        private void buttonSetOrigin_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to set origin?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }
   
            CBlobTool tool = (CBlobTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.SetOrigin();
            tool.SaveParam();
        }

        
    }
}
