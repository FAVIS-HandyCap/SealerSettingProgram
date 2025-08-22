using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using Cognex.VisionPro.Display;
using Cognex.VisionPro;
using Cognex.VisionPro.ImageProcessing;

namespace FAVIS
{
    public partial class FormColorConvert : Form
    {
        private CogDisplay m_CogDisplaySetup = new CogDisplay();
        private const int MAX_SUB_COLOR = 8;

        public FormColorConvert()
        {
            InitializeComponent();

     
        }

        private void FormColorConvert_Load(object sender, EventArgs e)
        {
            comboSubColor.Items.Clear();

            for (int i = 0; i < MAX_SUB_COLOR; i++)
            {
                comboSubColor.Items.Add("Color[" + (i + 1).ToString() + "]");
            }

            comboSubColor.SelectedIndex = 0;
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.COLOR_CONVERT)
            {
                MessageBox.Show("Not COLOR_CONVERT tool!");
                return;
            }

            CColorConvertTool tool = (CColorConvertTool)Program.MainForm.m_frmSetup.m_SelectedTool;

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

        private void buttonColorRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.COLOR_CONVERT)
            {
                MessageBox.Show("Not COLOR_CONVERT tool!");
                return;
            }

            CColorConvertTool tool = (CColorConvertTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();

            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((CogRectangleAffine)tool.m_SearchRegion, null, false);
        }

        private void buttonColorHistogram_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.COLOR_CONVERT)
            {
                MessageBox.Show("Not COLOR_CONVERT tool!");
                return;
            }

            if (Program.MainForm.m_frmSetup.cogDisplay_Setup.Image.ToString() != "Cognex.VisionPro.CogImage24PlanarColor")
            {
                MessageBox.Show("Image is not Color!!");
                return;
            }

            CColorConvertTool tool = (CColorConvertTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            CogHistogramTool hist_tool = new CogHistogramTool();
            hist_tool.Region = (CogRectangleAffine)tool.m_SearchRegion;

            CogImage8Grey r = new CogImage8Grey();
            CogImage8Grey g = new CogImage8Grey();
            CogImage8Grey b = new CogImage8Grey();

            CogImage24PlanarColor color_image = new CogImage24PlanarColor();

            color_image = (CogImage24PlanarColor)Program.MainForm.m_frmSetup.cogDisplay_Setup.Image;
            r = color_image.GetPlane(CogImagePlaneConstants.Red);
            g = color_image.GetPlane(CogImagePlaneConstants.Green);
            b = color_image.GetPlane(CogImagePlaneConstants.Blue);

            //'red
            hist_tool.InputImage = r;
            hist_tool.Run();
            textRedMin.Text = hist_tool.Result.Minimum.ToString();
            textRedMax.Text = hist_tool.Result.Maximum.ToString();

            //'green
            hist_tool.InputImage = g;
            hist_tool.Run();
            textGreenMin.Text = hist_tool.Result.Minimum.ToString();
            textGreenMax.Text = hist_tool.Result.Maximum.ToString();

            //'blue
            hist_tool.InputImage = b;
            hist_tool.Run();
            textBlueMin.Text = hist_tool.Result.Minimum.ToString();
            textBlueMax.Text = hist_tool.Result.Maximum.ToString();
        }

        private void buttonApplyColor_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to apply?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (comboSubColor.SelectedIndex < 0)
            {
                return;
            }


            CColorConvertTool tool = (CColorConvertTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            int nSubIndex = comboSubColor.SelectedIndex;

            tool.RedMin[nSubIndex] = Convert.ToByte(textRedMin.Text);
            tool.RedMax[nSubIndex] = Convert.ToByte(textRedMax.Text);
            tool.GreenMin[nSubIndex] = Convert.ToByte(textGreenMin.Text);
            tool.GreenMax[nSubIndex] = Convert.ToByte(textGreenMax.Text);
            tool.BlueMin[nSubIndex] = Convert.ToByte(textBlueMin.Text);
            tool.BlueMax[nSubIndex] = Convert.ToByte(textBlueMax.Text);

            tool.SaveParam();
        }

        private void checkUseSubColor_CheckedChanged(object sender, EventArgs e)
        {
            if (comboSubColor.SelectedIndex < 0)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CColorConvertTool tool = (CColorConvertTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            if (checkUseSubColor.Checked == true)
            {

                tool.m_bUseSubColor[comboSubColor.SelectedIndex] = true;
                groupSubColor.Visible = true;
            }
            else
            {
                tool.m_bUseSubColor[comboSubColor.SelectedIndex] = false;
                groupSubColor.Visible = false;
            }
        }

        private void comboSubColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboSubColor.SelectedIndex < 0)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CColorConvertTool tool = (CColorConvertTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            if (tool.m_bUseSubColor[comboSubColor.SelectedIndex] == true)
            {
                checkUseSubColor.Checked = true;
                groupSubColor.Visible = true;


                textRedMin.Text = tool.RedMin[comboSubColor.SelectedIndex].ToString();
                textRedMax.Text = tool.RedMax[comboSubColor.SelectedIndex].ToString();
                textGreenMin.Text = tool.GreenMin[comboSubColor.SelectedIndex].ToString();
                textGreenMax.Text = tool.GreenMax[comboSubColor.SelectedIndex].ToString();
                textBlueMin.Text = tool.BlueMin[comboSubColor.SelectedIndex].ToString();
                textBlueMax.Text = tool.BlueMax[comboSubColor.SelectedIndex].ToString();

            }
            else
            {
                checkUseSubColor.Checked = false;
                groupSubColor.Visible = false;
            }
        }
    }
}
