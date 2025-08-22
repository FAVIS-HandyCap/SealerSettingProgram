using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using System.IO;

namespace FAVIS
{
    public partial class FormToolPattern : Form
    {

        private CogDisplay m_CogDisplaySetup = new CogDisplay();
        private CogDisplay[] m_CogDisplayTrain = new CogDisplay[CONSTANT.SUB_PATTERN];
        private int m_Selected_SubIndex;


        public FormToolPattern()
        {
            InitializeComponent();

            m_Selected_SubIndex = 0;

            m_CogDisplayTrain[0] = cogDisplay_Pattern1;
            m_CogDisplayTrain[1] = cogDisplay_Pattern2;
            m_CogDisplayTrain[2] = cogDisplay_Pattern3;
            m_CogDisplayTrain[3] = cogDisplay_Pattern4;

            // Cogdisplay 컨트롤 배열의 이벤트 추가
            for (int i = 0; i < CONSTANT.SUB_PATTERN; i++)
            {
                this.m_CogDisplayTrain[i].Click += new EventHandler(this.EventcogDisplayTrain_Click);
            }
        }


        private void FormToolPattern_Load(object sender, EventArgs e)
        {
            m_CogDisplaySetup = Program.MainForm.m_frmSetup.cogDisplay_Setup;


    
        }


        private void EventcogDisplayTrain_Click(object sender, EventArgs e)
        {
            //FormSetup frmSetup = new FormSetup();
            
            CogDisplay cogD = (CogDisplay)sender;

            //cogDisplay_Pattern1 문자열 중 번호가 있는 위치 인덱스가 18 이고 1부터 시작이라 0으로 만들라고 -1 한다
            int index = Convert.ToInt32(cogD.Name.Substring(18)) - 1;  

            //선택된 서브패턴 표시
            HighlightSubPattern(index);

            m_Selected_SubIndex = index;

            m_CogDisplaySetup.StaticGraphics.Clear();
            m_CogDisplaySetup.InteractiveGraphics.Clear();

        }

        private void HighlightSubPattern(int index)
        {
            label_SubPattern_Selected.Visible = true;
            label_SubPattern_Selected.Top = m_CogDisplayTrain[index].Top - 3; ;
            label_SubPattern_Selected.Left = m_CogDisplayTrain[index].Left- 3;

            //m_Selected_SubIndex = index;
        }

        private void button_Pattern_Delete_Click(object sender, EventArgs e)
        {
            string message = "Do you want to delete this pattern ?";
            string caption = "Question";

            // set messagebox type and return variable define
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.
            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                // delete selected pattern.

                if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
                {
                    return;
                }

                if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.PATTERN)
                {
                    MessageBox.Show("Not Pattern tool!");
                    return;
                }

                CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

                string strPath = tool.m_strConfigPath + "\\" + "Train_" + m_Selected_SubIndex + ".bmp";

                File.Delete(strPath);

                tool.Untrain(m_Selected_SubIndex);
                m_CogDisplayTrain[m_Selected_SubIndex].Image = null;
                UpdateDisplay();

                
            }
        }

        private void button_Pattern_TrainRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.PATTERN)
            {
                MessageBox.Show("Not Pattern tool!");
                return;
            }

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            tool.TrainRegion[m_Selected_SubIndex].SelectedSpaceName = "#";
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add(tool.TrainRegion[m_Selected_SubIndex], null, false);

        }

        private void button_Pattern_Train_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.PATTERN)
            {
                MessageBox.Show("Not Pattern tool!");
                return;
            }

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            if (tool.Train_Pattern(m_Selected_SubIndex, false, Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, m_CogDisplayTrain[m_Selected_SubIndex]) == true)
            {
                if (m_Selected_SubIndex == 0)
                {
                    tool.SetOrigin(tool.TrainRegion[0].CenterX, tool.TrainRegion[0].CenterY);
                    tool.SaveParam();
                }

                // 저장
                //MessageBox.Show("Save trained image file!");

            }
            else
            {
                MessageBox.Show("Failed to train!");
            }

        }

        private void button_Pattern_MaskEdit_Click(object sender, EventArgs e)
        {
            // 폼 중복 실행 방지를 위해 열린 폼 이름으로 비교
            foreach (Form frm in Application.OpenForms)
            {
                if (frm.Name == "FormImageMask")
                {
                    frm.Activate();
                    return;
                }
            }

            FormImageMask frmImageMask = new FormImageMask();
            frmImageMask.StartPosition = FormStartPosition.CenterScreen;

            frmImageMask.cogImageMaskEditV2.Image = Program.MainForm.m_frmSetup.cogDisplay_Setup.Image;
            frmImageMask.ShowDialog();


            if (Program.MainForm.m_frmSetup.m_bApplyMask == true)
            {
                CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

                tool.SetMaskImage(m_Selected_SubIndex, frmImageMask.cogImageMaskEditV2.MaskImage);
                tool.Save_MaskImage(m_Selected_SubIndex, frmImageMask.cogImageMaskEditV2.MaskImage);

                tool.Untrain(m_Selected_SubIndex);
                m_CogDisplayTrain[m_Selected_SubIndex].Image = null;
            }
            
        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.PATTERN)
            {
                MessageBox.Show("Not Pattern tool!");
                return;
            }

            // 해당 Pattern툴의 모든 서브패턴들을 트레인 & 화면표시.

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            CImageFile ImageFile = new CImageFile();



            for (int i = 0; i < CONSTANT.SUB_PATTERN; i++)
            {
                m_CogDisplayTrain[i].StaticGraphics.Clear();
                m_CogDisplayTrain[i].InteractiveGraphics.Clear();

                m_CogDisplayTrain[i].Image = null;

                string strPath = tool.m_strConfigPath + "\\Train_" + i + ".bmp";

                if (File.Exists(strPath) == true)
                {
                    tool.Train_Pattern(i, true, (CogImage8Grey)ImageFile.Load_ImageFile(strPath), m_CogDisplayTrain[i]);
                }
            }


            this.textBox_Pattern_Threshold.Text = tool.m_fAccptThreshold.ToString();
            this.textBox_Pattern_ScaleHigh.Text = tool.m_fScaleHigh.ToString();
            this.textBox_Pattern_ScaleLow.Text = tool.m_fScaleLow.ToString();
            this.textBox_Pattern_AngleHigh.Text = tool.m_fAngHigh.ToString();
            this.textBox_Pattern_AngleLow.Text = tool.m_fAngLow.ToString();

            if (tool.m_bOKCondition == true)
            {
                radioButton_FoundOK.Checked = true;
                radioButton_FoundNG.Checked = false;
            }
            else
            {
                radioButton_FoundOK.Checked = false;
                radioButton_FoundNG.Checked = true;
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

            
        }

        private void button_Pattern_SearchRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            tool.m_SearchRegion.SelectedSpaceName = "#";
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((ICogGraphicInteractive)tool.m_SearchRegion, null, false);
        }

        private void button_Pattern_Find_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            //Fixture는 적용안함!
            tool.m_fFixtDistX = 0;
            tool.m_fFixtDistY = 0;

            tool.Run(Program.MainForm.m_frmSetup.cogDisplay_Setup.Image, Program.MainForm.m_frmSetup.cogDisplay_Setup);
        }

        private void button_Pattern_Apply_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to apply?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.PATTERN)
            {
                MessageBox.Show("Not Pattern tool!");
                return;
            }

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.m_fAccptThreshold = Convert.ToDouble(textBox_Pattern_Threshold.Text);
            tool.m_fAngHigh = Convert.ToDouble(textBox_Pattern_AngleHigh.Text);
            tool.m_fAngLow = Convert.ToDouble(textBox_Pattern_AngleLow.Text);
            tool.m_fScaleHigh = Convert.ToDouble(textBox_Pattern_ScaleHigh.Text);
            tool.m_fScaleLow = Convert.ToDouble(textBox_Pattern_ScaleLow.Text);

            tool.m_bOKCondition = radioButton_FoundOK.Checked;

            tool.m_strFixture_X = comboBox_FixtureX.SelectedItem.ToString();
            tool.m_strFixture_Y = comboBox_FixtureY.SelectedItem.ToString();

            tool.SaveParam();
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

            CPatternTool tool = (CPatternTool)Program.MainForm.m_frmSetup.m_SelectedTool;

            tool.SetOrigin();
            tool.SaveParam();
        }
    }
}
