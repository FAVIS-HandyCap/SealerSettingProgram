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
    public partial class FormToolID : Form
    {
        public FormToolID()
        {
            InitializeComponent();
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.ID)
            {
                MessageBox.Show("Not ID tool!");
                return;
            }

            CIDTool tool = (CIDTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            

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


            // ID Tool
            comboDecodeString.SelectedIndex = tool.m_nDecodedStringCodePage;
            combo_IDTool_NumToFind.SelectedIndex = tool.m_nNumberToFind - 1;

            comboCodeType.SelectedIndex = Convert.ToInt16( tool.m_TypeOfID);

        }

        private void button_ID_Apply_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to apply?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.ID)
            {
                MessageBox.Show("Not ID tool!");
                return;
            }

            CIDTool tool = (CIDTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            

            tool.m_bOKCondition = radioButton_InRangeOK.Checked;

            tool.m_strFixture_X = comboBox_FixtureX.SelectedItem.ToString();
            tool.m_strFixture_Y = comboBox_FixtureY.SelectedItem.ToString();

            // ID Tool
            tool.m_nDecodedStringCodePage = comboDecodeString.SelectedIndex;
            tool.m_nNumberToFind = combo_IDTool_NumToFind.SelectedIndex + 1;
            tool.m_TypeOfID = (CIDTool.ID_TYPE)comboCodeType.SelectedIndex;
            tool.Set_TypeOfID(tool.m_TypeOfID);
               
            tool.SaveParam();
        }

        private void button_Blob_Region_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CIDTool tool = (CIDTool)Program.MainForm.m_frmSetup.m_SelectedTool;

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

            CIDTool tool = (CIDTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            tool.Run(Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, Program.MainForm.m_frmSetup.cogDisplay_Setup);
        }

        private void buttonSearchRegion_ID_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CIDTool tool = (CIDTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((ICogGraphicInteractive)tool.m_SearchRegion, null, false);
        }

        private void buttonFind_IDTool_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CIDTool tool = (CIDTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            tool.Run(Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, Program.MainForm.m_frmSetup.cogDisplay_Setup);
        }

    
    }
}
