using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Cognex.VisionPro;
using Cognex.VisionPro.Implementation;
using Cognex.VisionPro3D;

namespace FAVIS
{
    public partial class FormToolCrossSection : Form
    {
        private ControlForm crossSectionEditForm = null;

        private Cog3DDisplayV2WF display3D = null;

        public FormToolCrossSection()
        {
            InitializeComponent();
        }

        private void FormToolCrossSection_Load(object sender, EventArgs e)
        {
            // 생성자에서 미리 호출하면 덩글이 없어서 멈추어 버림
            display3D = new Cog3DDisplayV2WF();
            this.panel1.Controls.Add(this.display3D);


            comboMethod.Items.Add("Line To Point");
            comboMethod.Items.Add("Point To Point");

            display3D.Top = 0;
            display3D.Left = 0;
            display3D.Width = 370;
            display3D.Height = 290;
            display3D.Visible = true;
            ResultDisplay.Visible = false;


            // Fixture 
            if (Program.MainForm.m_frmSetup.m_SelectedInspect != null)
            {
                comboBox_FixtureX.Items.Clear();
                comboBox_FixtureY.Items.Clear();
                comboBox_FixtureR.Items.Clear();

                comboBox_FixtureX.Items.Add("Don//t Use");
                comboBox_FixtureY.Items.Add("Don//t Use");
                comboBox_FixtureR.Items.Add("Don//t Use");

                CInspect inspect = Program.MainForm.m_frmSetup.m_SelectedInspect;
                CTool tool = null;

                for (int i = 0; i < inspect.m_ToolList.Count; i++)
                {
                    tool = inspect.Get_Tool(i);

                    if (tool.GetToolType() != (int)TOOL_TYPE.CROSSSECTION)
                    {
                        comboBox_FixtureX.Items.Add(tool.GetName());
                        comboBox_FixtureY.Items.Add(tool.GetName());
                    }
                }

            }
        }

        private void button_Run_CrossSection_Click(object sender, EventArgs e)
        {
           
            ResultDisplay.Top = 0;
            ResultDisplay.Left = 0;
            ResultDisplay.Width = 370;
            ResultDisplay.Height = 290;
            ResultDisplay.Visible = true;
            display3D.Visible = false;

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.CROSSSECTION)
            {
                MessageBox.Show("Not CrossSection tool!");
                return;
            }

            CCrossSectionTool tool = (CCrossSectionTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();


            tool.Run(Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, Program.MainForm.m_frmSetup.cogDisplay_Setup);

            tool.ShowResultGraph(ResultDisplay);
        }

        private void buttonConfig_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.CROSSSECTION)
            {
                MessageBox.Show("Not CrossSection tool!");
                return;
            }

            CCrossSectionTool tool = (CCrossSectionTool)Program.MainForm.m_frmSetup.m_SelectedTool;


            // Show the Cross Section Tool in the Edit
            crossSectionEditForm = new ControlForm(tool.m_csTool);
            crossSectionEditForm.Show();
        }

        private void comboBox_FixtureX_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedInspect != null)
            {

                CInspect inspect = Program.MainForm.m_frmSetup.m_SelectedInspect;
                CTool tool = inspect.Get_Tool(comboBox_FixtureX.SelectedIndex - 1);

                if (tool == null)
                {
                    return;
                }

                if (tool.GetToolType() == (int)TOOL_TYPE.CROSSSECTION)
                {
                    MessageBox.Show("Invalid type of tool for fixture!");
                    return;
                }

                if (tool.GetToolType() == (int)TOOL_TYPE.ID)
                {
                    MessageBox.Show("Invalid type of tool for fixture!");
                    return;
                }

                if (tool.GetToolType() == (int)TOOL_TYPE.MEASURE_ANGLE)
                {
                    MessageBox.Show("Invalid type of tool for fixture!");
                    return;
                }

                if (tool.GetToolType() == (int)TOOL_TYPE.MEASURE_DISTANCE)
                {
                    MessageBox.Show("Invalid type of tool for fixture!");
                    return;
                }

                if (tool.GetToolType() == (int)TOOL_TYPE.COLOR_CONVERT)
                {
                    MessageBox.Show("Invalid type of tool for fixture!");
                    return;
                }
            }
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

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.CROSSSECTION)
            {
                MessageBox.Show("Not CrossSection tool!");
                return;
            }

            CCrossSectionTool tool = (CCrossSectionTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.m_strFixture_X = comboBox_FixtureX.SelectedItem.ToString();
            tool.m_strFixture_Y = comboBox_FixtureY.SelectedItem.ToString();

            tool.m_nMethod = comboMethod.SelectedIndex;

            tool.SaveParam();

            tool.LoadParam();
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.CROSSSECTION)
            {
                MessageBox.Show("Not CrossSection tool!");
                return;
            }

            CCrossSectionTool tool = (CCrossSectionTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            comboMethod.SelectedIndex = tool.m_nMethod;

 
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

      

        }

        private void buttonProfileRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.CROSSSECTION)
            {
                MessageBox.Show("Not CrossSection tool!");
                return;
            }

            CCrossSectionTool tool = (CCrossSectionTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((CogRectangleAffine)tool.m_SearchRegion, null, false);

        }

        private void buttonDisplay3D_Click(object sender, EventArgs e)
        {
            display3D.Top = 0;
            display3D.Left = 0;
            display3D.Width = 370;
            display3D.Height = 290;
            display3D.Visible = true;
            ResultDisplay.Visible = false;

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.CROSSSECTION)
            {
                MessageBox.Show("Not CrossSection tool!");
                return;
            }

            if (Program.MainForm.m_frmSetup.cogDisplay_Setup.Image == null)
            {
                MessageBox.Show("Image is null!");
                return;
            }

            if (Program.MainForm.m_frmSetup.cogDisplay_Setup.Image.ToString() != "Cognex.VisionPro.CogImage16Range")
            {
                MessageBox.Show("Image is not CogImage16Range!!");
                return;
            }

            CCrossSectionTool tool = (CCrossSectionTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.View3D(display3D, (CogImage16Range)Program.MainForm.m_frmSetup.cogDisplay_Setup.Image);
 

        }
    }
}
