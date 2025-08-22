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
    public partial class FormToolColorHistogram : Form
    {
        private CogDisplay m_CogDisplaySetup = new CogDisplay();
        private const int MAX_SUB_COLOR = 8;

        public FormToolColorHistogram()
        {
            InitializeComponent();

     
        }

        private void FormColorConvert_Load(object sender, EventArgs e)
        {
  
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.COLOR_HISTOGRAM)
            {
                MessageBox.Show("Not COLOR_HISTOGRAM tool!");
                return;
            }

            CColorHistogramTool tool = (CColorHistogramTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            textRed.Text = tool.m_ColorReference.nRed.ToString("00.00");
            textGreen.Text = tool.m_ColorReference.nGreen.ToString("00.00");
            textBlue.Text = tool.m_ColorReference.nBlue.ToString("00.00");

            textTolerance.Text = tool.m_fTolerance.ToString();

            cogDisplay1.Image = tool.Load_TrainImage();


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

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.COLOR_HISTOGRAM)
            {
                MessageBox.Show("Not COLOR_CONVERT tool!");
                return;
            }

            CColorHistogramTool tool = (CColorHistogramTool)Program.MainForm.m_frmSetup.m_SelectedTool;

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

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.COLOR_HISTOGRAM)
            {
                MessageBox.Show("Not COLOR_CONVERT tool!");
                return;
            }

            if (Program.MainForm.m_frmSetup.cogDisplay_Setup.Image.ToString() != "Cognex.VisionPro.CogImage24PlanarColor")
            {
                MessageBox.Show("Image is not Color!!");
                return;
            }

            CColorHistogramTool tool = (CColorHistogramTool)Program.MainForm.m_frmSetup.m_SelectedTool;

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
            textRed.Text = hist_tool.Result.Mean.ToString("00.00");


            //'green
            hist_tool.InputImage = g;
            hist_tool.Run();
            textGreen.Text = hist_tool.Result.Mean.ToString("00.00");

            //'blue
            hist_tool.InputImage = b;
            hist_tool.Run();
            textBlue.Text = hist_tool.Result.Mean.ToString("00.00");



            //save image

            CogCopyRegionTool CopyRegion = new CogCopyRegionTool();

            CopyRegion.InputImage = Program.MainForm.m_frmSetup.cogDisplay_Setup.Image;
            CopyRegion.Region = tool.m_SearchRegion;
            CopyRegion.Run();
            this.cogDisplay1.Image = CopyRegion.OutputImage;

            tool.Save_TrainImage(CopyRegion.OutputImage);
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




            CColorHistogramTool tool = (CColorHistogramTool)Program.MainForm.m_frmSetup.m_SelectedTool;


            tool.m_ColorReference.nRed = Convert.ToDouble(textRed.Text);
            tool.m_ColorReference.nGreen = Convert.ToDouble(textGreen.Text);
            tool.m_ColorReference.nBlue = Convert.ToDouble(textBlue.Text);

            tool.m_fTolerance = Convert.ToDouble(textTolerance.Text);

            tool.SaveParam();
        }

     

        
    }
}
