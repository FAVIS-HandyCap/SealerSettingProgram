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

namespace FAVIS
{
    public partial class FormHoleDistance : Form
    {
        private CogDisplay m_CogDisplaySetup = new CogDisplay();
        public CogLine[] favCalibLine = new CogLine[2];

        public double m_fCalibrationValue;

        public FormHoleDistance()
        {
            InitializeComponent();

            for (int i = 0; i < 2; i++)
            {
                favCalibLine[i] = new CogLine();
                favCalibLine[i].Interactive = true;
                favCalibLine[i].GraphicDOFEnable = CogLineDOFConstants.Position;
                favCalibLine[i].SetFromStartXYEndXY((i * 2559), 0, (i * 2559), 1919);

            }
        }

        private void FormHoleDistance_Load(object sender, EventArgs e)
        {
            comboCamera.SelectedIndex = 0;

            m_CogDisplaySetup = Program.MainForm.m_frmSetup.cogDisplay_Setup;
        }

        private void button_ShowLine_Click(object sender, EventArgs e)
        {
            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();

            m_CogDisplaySetup.InteractiveGraphics.Add(favCalibLine[0], "PtoP CalibX_0", true);
            m_CogDisplaySetup.InteractiveGraphics.Add(favCalibLine[1], "PtoP CalibX_1", true);
        }

        private void button_CalculateResolution_Click(object sender, EventArgs e)
        {
            if (textActual.Text == "")
            {
                MessageBox.Show("Empty Actual size!");
                return;
            }

            double fDistLines = Math.Abs(favCalibLine[0].X - favCalibLine[1].X);
            double fActualDist = Convert.ToDouble(textActual.Text);

            CModel model = Program.MainForm.m_frmSetup.m_Model;

            if (fDistLines != 0)
            {
                m_fCalibrationValue = fActualDist / fDistLines;

                if (comboCamera.SelectedIndex == 0)
                {
                    label_Calibration_Data1.Text = "Cam1(mm/pixel) : " + m_fCalibrationValue.ToString("0.000");
                }
                else
                {
                    label_Calibration_Data2.Text = "Cam2(mm/pixel) : " + m_fCalibrationValue.ToString("0.000");
                }

                model.Get_Inspection(comboCamera.SelectedIndex).m_CamParam.CalibraionValue = m_fCalibrationValue;
                model.Get_Inspection(comboCamera.SelectedIndex).Save_Camera_Param();

            }
            else
            {
                MessageBox.Show("Distance of line should not be 0.");
            }

        }

        

        private void textActual_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 숫자와 Backspace만 눌려짐
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }                    
        }

        private void textHoleDistance_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 숫자와 Backspace만 눌려짐
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }                    
        }


        private void buttonSetZeroBody_Click(object sender, EventArgs e)
        {
            if (textHoleDistance.Text == "")
            {
                MessageBox.Show("Hole Distance is empty!");
                return;
            }

            CModel model = Program.MainForm.m_frmSetup.m_Model;

            if (model == null)
            {
                MessageBox.Show("No model loaded!");
                return;
            }

            CPatternTool tool_LH = (CPatternTool)model.Get_Inspection_ByName("LH Hole").Get_Tool(0);
            CPatternTool tool_RH = (CPatternTool)model.Get_Inspection_ByName("RH Hole").Get_Tool(0);

            if (tool_LH.m_ResultPos.TranslationX == 0 || tool_LH.m_ResultPos.TranslationY == 0)
            {
                MessageBox.Show("No result for LH Hole!  -> Run the pattern tool for LH hole.");
                return;
            }

            if (tool_RH.m_ResultPos.TranslationX == 0 || tool_RH.m_ResultPos.TranslationY == 0)
            {
                MessageBox.Show("No result for RH Hole!  -> Run the pattern tool for RH hole.");
                return;
            }

            CInspect inspect1 = model.Get_Inspection(0);
            CInspect inspect2 = model.Get_Inspection(1);

            CInspect_HoleDistance inspect3 = (CInspect_HoleDistance)model.Get_Inspection(2);
            PointF pos_LH = new PointF((float)tool_LH.m_ResultPos.TranslationX, (float)tool_LH.m_ResultPos.TranslationY);
            PointF pos_RH = new PointF((float)tool_RH.m_ResultPos.TranslationX, (float)tool_RH.m_ResultPos.TranslationY);

            inspect3.m_fMasterDistance = Convert.ToDouble(textHoleDistance.Text);
            inspect3.m_Calib_LH = inspect1.m_CamParam.CalibraionValue;  // 1번 Inspection(1번 카메라)의 캘리브레이션 값 이용
            inspect3.m_Calib_RH = inspect2.m_CamParam.CalibraionValue;  // 2번 Inspection(2번 카메라)의 캘리브레이션 값 이용

            inspect3.SetZeroBody(pos_LH, pos_RH);
            inspect3.SaveParam();

        }

        private void buttonManualRun_Click(object sender, EventArgs e)
        {
            CModel model = Program.MainForm.m_frmSetup.m_Model;
            CInspect_HoleDistance inspect = (CInspect_HoleDistance)model.Get_Inspection(2);

            CInspect inspect1 = model.Get_Inspection(0);
            if (inspect1 == null)
            {
                MessageBox.Show("LH Hole Inspection is null!");
                return;
            }
            CInspect inspect2 = model.Get_Inspection(1);
            if (inspect2 == null)
            {
                MessageBox.Show("RH Hole Inspection is null!");
                return;
            }

            inspect.m_Calib_LH = inspect1.m_CamParam.CalibraionValue;  // 1번 Inspection(1번 카메라)의 캘리브레이션 값 이용
            inspect.m_Calib_RH = inspect2.m_CamParam.CalibraionValue;  // 2번 Inspection(2번 카메라)의 캘리브레이션 값 이용

            // Cam1 패턴 찾은 결과값 넣어주기 
            CPatternTool tool = (CPatternTool)inspect1.Get_Tool(0);
            inspect.m_HoleResult_LH.X = (float)tool.m_ResultPos.TranslationX;
            inspect.m_HoleResult_LH.Y = (float)tool.m_ResultPos.TranslationY;

            // Cam2 패턴 찾은 결과값 넣어주기 
            tool = (CPatternTool)inspect2.Get_Tool(0);
            inspect.m_HoleResult_RH.X = (float)tool.m_ResultPos.TranslationX;
            inspect.m_HoleResult_RH.Y = (float)tool.m_ResultPos.TranslationY;


            if (inspect.Run() == true)
            {
                labelResultDistance.Text = "Hole Distance(mm) : " + inspect.m_fResult_HoleDistance.ToString("0.00");
            }
            else
            {
                labelResultDistance.Text = "Hole Distance(mm) : " + "---";
            }

        }


        private void FormHoleDistance_Shown(object sender, EventArgs e)
        {
            CModel model = Program.MainForm.m_frmSetup.m_Model;
            CInspect inspect = null;

            inspect = model.Get_Inspection(0);
            label_Calibration_Data1.Text = "Cam1(mm/pixel) : " + inspect.m_CamParam.CalibraionValue.ToString("0.000");

            inspect = model.Get_Inspection(1);
            label_Calibration_Data2.Text = "Cam2(mm/pixel) : " + inspect.m_CamParam.CalibraionValue.ToString("0.000");
        }



    }
}
