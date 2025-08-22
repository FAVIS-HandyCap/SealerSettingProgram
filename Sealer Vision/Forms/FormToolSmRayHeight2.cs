using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FAVIS
{
    public partial class FormToolSmRayHeight2 : Form
    { 
        private CogDisplay m_CogDisplaySetup = new CogDisplay();



        public FormToolSmRayHeight2()
        {
            InitializeComponent();
        }

        private void FormTool_Load(object sender, EventArgs e)
        {
            m_CogDisplaySetup = Program.MainForm.m_frmSetup.cogDisplay_Setup;



        }

        public void UpdateDisplay()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;


            
            check_Display.Checked = tool.m_bDisplay;




            CInspect inspect = Program.MainForm.m_frmSetup.m_SelectedInspect;

            ShowLineList();
            if(listViewLine.SelectedItems.Count > 0)
            {
                if (tool.m_nPeakRegion.Count == 0)
                {
                    MessageBox.Show("Error : Tool-m_nPeakRegion Count = 0");
                }
                return;
                textBox_PeakRegionWidth.Text = tool.m_nPeakRegion[0].m_nPeakRegionWidth.ToString();
                textBox_PeakRegionHeight.Text = tool.m_nPeakRegion[0].m_nPeakRegionHeight.ToString();
                textBox_WidthFilter.Text = tool.m_nPeakRegion[0].m_nWidth_PixelFilter.ToString();
                textBox_WidthThresholdL.Text = tool.m_nPeakRegion[0].m_nWidth_Threshold_L.ToString();  // width threshold // 2024.01.21  long ======================================== 
                textBox_WidthThresholdR.Text = tool.m_nPeakRegion[0].m_nWidth_Threshold_R.ToString();  // width threshold // 2024.01.21  long ======================================== 



                textBox_MinPeak.Text = tool.m_nMinPeak.ToString();
                textBox_MaxPeak.Text = tool.m_nMaxPeak.ToString();
                textBox_NgCount_Peak.Text = tool.m_nNgCount_Peak.ToString();


                // width threshold //2024.01.21  long ======================================== 
                //textBox_MinWidthPeak.Text = tool.m_nMinWidthPeak.ToString();            // width threshold // 2024.01.21  long ======================================== 
                //textBox_MaxWidthPeak.Text = tool.m_nMaxWidthPeak.ToString();            // width threshold // 2024.01.21  long ======================================== 
                //textBox_WidthNgCount_Peak.Text = tool.m_nWidthNGCount_Peak.ToString();  // width threshold // 2024.01.21  long ======================================== 

                textBox_MinWidthPeak.Text = tool.m_nPeakRegion[0].m_nWidth_Min.ToString();            // width threshold // 2024.01.21  long ======================================== 
                textBox_MaxWidthPeak.Text = tool.m_nPeakRegion[0].m_nWidth_Max.ToString();            // width threshold // 2024.01.21  long ======================================== 
                textBox_WidthNgCount_Peak.Text = tool.m_nPeakRegion[0].m_nWidth_NgCount.ToString();  // width threshold // 2024.01.21  long ======================================== 
                // width threshold //2024.01.21  long ======================================== 



                textBox_WidthActualSize.Text = tool.m_nWidthActualSize.ToString();


                // 2022.04.18
                // kgd modify
                //============================================================================
                //textBox_BaseHeight.Text = tool.m_fBase.ToString();
                //============================================================================

                textBox_CaliperRegionWidth.Text = tool.m_nCaliperRegionWidth.ToString();
                textBox_CaliperRegionHeight.Text = tool.m_nCaliperRegionHeight.ToString();
                textBox_MinThick.Text = tool.m_nMinThick.ToString();
                textBox_MaxThick.Text = tool.m_nMaxThick.ToString();
                textBox_NgCount_Thick.Text = tool.m_nNgCount_Thick.ToString();


                checkBoxFixedBase.Checked = tool.m_bFixedBase;
                textBoxBaseLimitHigh.Text = tool.m_fLimitHigh.ToString();
                textBoxBaseLimitLow.Text = tool.m_fLimitLow.ToString();

                textBox_BasePiont.Text = tool.m_nBasePiont.ToString();
                textBox_MorphologyCount.Text = tool.m_nMorphologyCount.ToString();
                textBox_ConnectivityMin.Text = tool.m_nConnectivityMin.ToString();
                textBox_MinArea.Text = tool.m_nMinMaxArea[0].m_nMinArea.ToString();
                textBox_MaxArea.Text = tool.m_nMinMaxArea[0].m_nMaxArea.ToString();
                textBox_BlobMinCount.Text = tool.m_nMinMaxArea[0].m_nblobCount.ToString();

            }
           



            // Input Image
            comboInputImage.Items.Clear();
            comboInputImage.Items.Add("Original");
            comboInputImage.Text = "Original";
            comboInputImage.SelectedIndex = 0;

            for (int i = 0; i < inspect.Get_ToolCount(); i++)
            {
                CTool tmp_tool = inspect.Get_Tool(i);

                // 자기 자신
                if (tool.GetName() == tmp_tool.GetName())
                {
                    continue;
                }

                if (tmp_tool.GetToolType() == TOOL_TYPE.COLOR_CONVERT)
                {
                    comboInputImage.Items.Add(tmp_tool.GetName());
                }
            }

            for (int i = 0; i < comboInputImage.Items.Count; i++)
            {
                if (tool.m_strInputImageTool == comboInputImage.Items[i].ToString())
                {
                    comboInputImage.SelectedIndex = i;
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

          

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;
            CLog log = new CLog();

            try
            {
                tool.m_bDisplay = check_Display.Checked;
               


                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionWidth != Convert.ToDouble(textBox_PeakRegionWidth.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Peak RegionWidth : " + tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionWidth + " -> " + textBox_PeakRegionWidth.Text.ToString(), 3);

                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionWidth = Convert.ToDouble(textBox_PeakRegionWidth.Text);
                }

                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionHeight != Convert.ToDouble(textBox_PeakRegionHeight.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Peak RegionHeight : " + tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionHeight + " -> " + textBox_PeakRegionHeight.Text.ToString(), 3);

                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionHeight = Convert.ToDouble(textBox_PeakRegionHeight.Text);
                }


                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_PixelFilter != Convert.ToInt32(textBox_WidthFilter.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Peak RegionWidth : " + tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionWidth + " -> " + textBox_PeakRegionWidth.Text.ToString(), 3);

                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_PixelFilter = Convert.ToInt32(textBox_WidthFilter.Text);
                }

                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Threshold_L != Convert.ToInt32(textBox_WidthThresholdL.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Peak RegionHeight : " + tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionHeight + " -> " + textBox_PeakRegionHeight.Text.ToString(), 3);

                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Threshold_L = Convert.ToInt32(textBox_WidthThresholdL.Text);
                }
                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Threshold_R != Convert.ToInt32(textBox_WidthThresholdR.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Peak RegionHeight : " + tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionHeight + " -> " + textBox_PeakRegionHeight.Text.ToString(), 3);

                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Threshold_R = Convert.ToInt32(textBox_WidthThresholdR.Text);
                }


                if (tool.m_nMinPeak != Convert.ToDouble(textBox_MinPeak.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool MinPeak : " + tool.m_nMinPeak + " -> " + textBox_MinPeak.Text.ToString(), 3);

                    tool.m_nMinPeak = Convert.ToDouble(textBox_MinPeak.Text);
                }

                if (tool.m_nMaxPeak != Convert.ToDouble(textBox_MaxPeak.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool MaxPeak : " + tool.m_nMaxPeak + " -> " + textBox_MaxPeak.Text.ToString(), 3);

                    tool.m_nMaxPeak = Convert.ToDouble(textBox_MaxPeak.Text);
                }

                if (tool.m_nNgCount_Peak != Convert.ToInt32(textBox_NgCount_Peak.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Peak NgCount : " + tool.m_nNgCount_Peak + " -> " + textBox_NgCount_Peak.Text.ToString(), 3);

                    tool.m_nNgCount_Peak = Convert.ToInt32(textBox_NgCount_Peak.Text);
                }



                if (tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMinArea != Convert.ToInt32(textBox_MinArea.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Caliper-Threshold : " + tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMinArea + " -> " + textBox_MinArea.Text, 3);

                    tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMinArea = Convert.ToInt32(textBox_MinArea.Text);
                }

                if (tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMaxArea != Convert.ToInt32(textBox_MaxArea.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Caliper-FilterSize : " + tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMaxArea + " -> " + textBox_MaxArea.Text, 3);

                    tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMaxArea = Convert.ToInt32(textBox_MaxArea.Text);
                }

                if (tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nblobCount != Convert.ToInt32(textBox_BlobMinCount.Text))
                {
                    //log.Write("[" + Program.MainForm.m_frmSetup.m_strUser + "] Model(" + Program.MainForm.m_frmSetup.m_Model.m_strName + ") Inspection(" + Program.MainForm.m_frmSetup.m_SelectedInspect.m_strPartName + ") Tool(" + tool.m_strName + ")  SealerTool Caliper-FilterSize : " + tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMaxArea + " -> " + textBox_MaxArea.Text, 3);

                    tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nblobCount = Convert.ToInt32(textBox_BlobMinCount.Text);
                }

                tool.m_nWidthActualSize = Convert.ToDouble(textBox_WidthActualSize.Text) ;

                tool.m_fLimitHigh = Convert.ToDouble(textBoxBaseLimitHigh.Text);
                tool.m_fLimitLow = Convert.ToDouble(textBoxBaseLimitLow.Text);
                tool.m_bFixedBase = checkBoxFixedBase.Checked;


                tool.m_nTotalLine = tool.Get_LineCount();




                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Min != Convert.ToDouble(textBox_MinWidthPeak.Text))
                {
                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Min = Convert.ToDouble(textBox_MinWidthPeak.Text);
                }

                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Max != Convert.ToDouble(textBox_MaxWidthPeak.Text))
                {
                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Max = Convert.ToDouble(textBox_MaxWidthPeak.Text);
                }

                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_NgCount != Convert.ToInt32(textBox_WidthNgCount_Peak.Text))
                {
                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_NgCount = Convert.ToDouble(textBox_WidthNgCount_Peak.Text);

                }


                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_bHeightUse != checkBox_HeightUse.Checked)
                {
                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_bHeightUse = checkBox_HeightUse.Checked; // 2024.01.21  long ========================================
                }

                if (tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_bWidthtUse != checkBox_WidthUse.Checked)
                {
                    tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_bWidthtUse = checkBox_WidthUse.Checked; // 2024.01.21  long ========================================
                }


                tool.m_bApply = true;

                tool.SaveParam();
            }
            catch
            {
                MessageBox.Show("Invaild value!");
            }

            //Program.MainForm.m_bApply = true;

        }



        private void button_Run_Click(object sender, EventArgs e)
        {
            CGlobal.m_SettingFormRun = true; 

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
            {
                MessageBox.Show("Not SEALER tool!");
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();
  
            m_CogDisplaySetup.DrawingEnabled = false;
            tool.Run(m_CogDisplaySetup.Image, m_CogDisplaySetup);
            m_CogDisplaySetup.DrawingEnabled = true;
         
            CGlobal.m_SettingFormRun = false;
        }

        private void buttonAddLine_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
            {
                MessageBox.Show("Not SEALER tool!");
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();

            int nCount = tool.Get_LineCount();

            if (nCount == 0)
            {
                // first line
                tool.AddLine(100, 100, 300, 100);
            }
            else
            {
                CogLineSegment last_line = tool.Get_Line(nCount - 1);

                //next line
                tool.AddLine(last_line.EndX, last_line.EndY, last_line.EndX + 30, last_line.EndY);
            }
            tool.m_nAvgPixelResolution.Add(0);
            tool.m_nWidthPixelSize.Add(11);
            tool.AddAreaDataList();

            tool.m_nTotalLine = tool.Get_LineCount();

            string[] arrData = new string[5];
            ListViewItem itm;

            listViewLine.Items.Clear();

            m_CogDisplaySetup.InteractiveGraphics.Clear();
            for (int i = 0; i < tool.Get_LineCount(); i++)
            {
                CogLineSegment line = tool.Get_Line(i);

                line.Color = CogColorConstants.Orange;

                line.LineWidthInScreenPixels = 4;

                if (i == tool.Get_LineCount() - 1)
                {
                    line.Selected = true;
                }
                else
                {
                    line.Selected = false;
                }

                m_CogDisplaySetup.InteractiveGraphics.Add(line, null, false);

                //add items to ListView
                arrData[0] = (i + 1).ToString();             // index
                arrData[1] = "(" + string.Format("{0:0.0}, {1:0.0}", line.StartX, line.StartY) + ")";
                arrData[2] = "(" + string.Format("{0:0.0}, {1:0.0}", line.EndX, line.EndY) + ")";
                arrData[3] = "0";
                arrData[4] = "0";
                itm = new ListViewItem(arrData);
                listViewLine.Items.Add(itm);

            }

            // 2022.04.19
            // kgd add
            //===========================================================================
            listViewLine.Focus();
            int ncount = tool.Get_LineCount();
            listViewLine.Items[ncount - 1].Selected = true;
            //===========================================================================
        }

        private void ShowLineList()
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
            {
                MessageBox.Show("Not SEALER tool!");
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            string[] arrData = new string[5];
            ListViewItem itm;

            listViewLine.Items.Clear();
            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();

            for (int i = 0; i < tool.Get_LineCount(); i++)
            {
                CogLineSegment line = tool.Get_Line(i);

                line.Color = CogColorConstants.Orange;
                line.Selected = false;
                line.LineWidthInScreenPixels = 4;

                m_CogDisplaySetup.InteractiveGraphics.Add(line, null, false);

                //add items to ListView
                arrData[0] = (i + 1).ToString();             // index
                arrData[1] = "(" + string.Format("{0:0.0}, {1:0.0}", line.StartX, line.StartY) + ")";
                arrData[2] = "(" + string.Format("{0:0.0}, {1:0.0}", line.EndX, line.EndY) + ")";
                arrData[3] = tool.m_nAvgPixelResolution[i].ToString();
                arrData[4] = tool.m_nWidthPixelSize[i].ToString();
                itm = new ListViewItem(arrData);
                listViewLine.Items.Add(itm);
            }
        }

        private void buttonDeleteLine_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete?", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                return;
            }

            if (listViewLine.SelectedItems.Count <= 0)
            {
                MessageBox.Show("No item selected!");
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
            {
                MessageBox.Show("Not SEALER tool!");
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            List<double> baseHeight = new List<double>();

            for (int n = 0; n < tool.m_fBase.Count(); n++)
            {
                baseHeight.Add(tool.m_fBase[n]);
            }

            tool.Remove_Line(listViewLine.SelectedItems[0].Index);
            tool.m_nAvgPixelResolution.Remove(item: tool.m_nAvgPixelResolution[listViewLine.SelectedItems[0].Index]);
            tool.m_nWidthPixelSize.Remove(item: tool.m_nWidthPixelSize[listViewLine.SelectedItems[0].Index]);
            tool.m_nMinMaxArea.RemoveAt(index: listViewLine.SelectedItems[0].Index);
            tool.m_nPeakRegion.RemoveAt(index: listViewLine.SelectedItems[0].Index);
            baseHeight.RemoveAt(listViewLine.SelectedItems[0].Index);

            for (int n = 0; n < baseHeight.Count(); n++)
            {
                tool.m_fBase[n] = baseHeight.ElementAt(n);
            }

            tool.m_nTotalLine--;

            ShowLineList();
        }


        private void buttonShowPath_Click(object sender, EventArgs e)
        {
            ShowLineList();
        }

        private void listViewLine_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void listViewLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender != null)
            {


                foreach (ListViewItem item in listViewLine.Items)
                {

                    if (item.Selected == true)
                    {
                        item.BackColor = SystemColors.Highlight;

                        CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;


                        var index = item.Index;
                        tool.m_OriginData.Count();
                        listResult.Items.Clear();

                        foreach (var itemDate in tool.m_OriginData)
                        {
                            if (index == itemDate.nLine)
                                listResult.Items.Add(itemDate.nRegionNum.ToString());

                        }

                        m_CogDisplaySetup.InteractiveGraphics.Clear();
                        m_CogDisplaySetup.StaticGraphics.Clear();

                        for (int i = 0; i < tool.m_nTotalLine; i++)
                        {
                            CogLineSegment line = tool.Get_Line(i);

                            if (item.Index == i)
                            {
                                line.Interactive = true;
                                line.Selected = true;
                            }
                            else
                            {
                                line.Color = CogColorConstants.Cyan;
                                line.Selected = false;
                            }

                            m_CogDisplaySetup.InteractiveGraphics.Add(line, null, false);

                        }

                        // 2022.04.18
                        // kgd add
                        //====================================================================================
                        tool.setIndex(listViewLine.SelectedItems[0].Index);

                        textBox_BaseHeight.Text = tool.m_fBase[listViewLine.SelectedItems[0].Index].ToString();

                        textBox_MinArea.Text = tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMinArea.ToString();
                        textBox_MaxArea.Text = tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nMaxArea.ToString();
                        textBox_BlobMinCount.Text = tool.m_nMinMaxArea[listViewLine.SelectedItems[0].Index].m_nblobCount.ToString();


                        checkBox_HeightUse.Checked = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_bHeightUse;
                        checkBox_WidthUse.Checked = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_bWidthtUse;



                        textBox_PeakRegionHeight.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionHeight.ToString();
                        textBox_PeakRegionWidth.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nPeakRegionWidth.ToString();

                        textBox_WidthFilter.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_PixelFilter.ToString();
                        textBox_WidthThresholdL.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Threshold_L.ToString();
                        textBox_WidthThresholdR.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Threshold_R.ToString();



                        //2024.01.21  long ========================================
                        textBox_MinWidthPeak.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Min.ToString();
                        textBox_MaxWidthPeak.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_Max.ToString();
                        textBox_WidthNgCount_Peak.Text = tool.m_nPeakRegion[listViewLine.SelectedItems[0].Index].m_nWidth_NgCount.ToString();
                        //2024.01.21  long ========================================


                        textBox_MinPeak.Text = tool.m_nMinPeak.ToString();
                        textBox_MaxPeak.Text = tool.m_nMaxPeak.ToString();
                        textBox_NgCount_Peak.Text = tool.m_nNgCount_Peak.ToString();


                        //====================================================================================
                    }
                    else
                    {
                        item.BackColor = SystemColors.Window;
                    }
                }

                //listViewPartList.Refresh();

            }
        }

        private void buttonShowBaseRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            if (tool.m_bFixedBase == true)
            {
                tool.m_SearchRegion.SelectedSpaceName = "#";
                Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((ICogGraphicInteractive)tool.m_SearchRegion_Base, null, false);
            }
            else
            {
                tool.Show_BaseRegion(Program.MainForm.m_frmSetup.cogDisplay_Setup);
            }
        }

        private void check_Display_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Display.Checked == false)
            {
                Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            }
        }

        private void buttonShowPeakRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            Program.MainForm.m_frmSetup.cogDisplay_Setup.StaticGraphics.Clear();
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Clear();

            tool.Show_PeakRegion(Program.MainForm.m_frmSetup.cogDisplay_Setup);
        }

        private void button_ShowLine_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();
            tool.Cal_line.Interactive = true;
            tool.Cal_line.GraphicDOFEnable = CogLineSegmentDOFConstants.All;

            m_CogDisplaySetup.InteractiveGraphics.Add(tool.Cal_line, "Cal_Line", true);
        }



        private void btn_Calibration_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
            {
                MessageBox.Show("Not SEALER tool!");
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();

            tool.Cal_Run(m_CogDisplaySetup.Image, m_CogDisplaySetup);

            for (int i = 0; i < tool.m_nTotalLine; i++)
            {
                listViewLine.Items[i].SubItems[3].Text = tool.m_nAvgPixelResolution[i].ToString();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                CGlobal.m_SettingFormWidthCalibration = true; //2024.01.22  long ========================================

                if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
                {
                    return;
                }

                if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
                {
                    MessageBox.Show("Not SEALER tool!");
                    return;
                }

                CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;
                CTool Regiontool = (CTool)Program.MainForm.m_frmSetup.m_SelectedTool;

                if (listViewLine.SelectedItems[0].Index > -1)
                {
                    tool.Cal_WidthRun(m_CogDisplaySetup.Image, (CogRectangleAffine)Regiontool.m_SearchRegion, listViewLine.SelectedItems[0].Index, m_CogDisplaySetup);
                }
                else
                {
                    MessageBox.Show("Not SEALER tool!");
                }

                for (int i = 0; i < tool.m_nTotalLine; i++)
                {
                    listViewLine.Items[i].SubItems[4].Text = tool.m_nWidthPixelSize[i].ToString();
                }

                CGlobal.m_SettingFormWidthCalibration = false; //2024.01.22  long ========================================
            }
            catch
            {
                CGlobal.m_SettingFormWidthCalibration = false; //2024.01.22  long ========================================
                MessageBox.Show("Not SEALER tool!");
            }

               

            //listViewLine.SelectedItems[0].Index




        }

        private void button_WidthCalRegion_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }


            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();

            CTool tool = (CTool)Program.MainForm.m_frmSetup.m_SelectedTool;
            Program.MainForm.m_frmSetup.cogDisplay_Setup.InteractiveGraphics.Add((ICogGraphicInteractive)tool.m_SearchRegion, null, false);
        }


        public void ResultView()
        {
            CGlobal.m_SettingFormRun = true; 
            if (Program.MainForm.m_frmSetup.m_SelectedTool == null)
            {
                return;
            }

            if (Program.MainForm.m_frmSetup.m_SelectedTool.GetToolType() != TOOL_TYPE.SMRAY_HEIGHT2)
            {
                MessageBox.Show("Not SEALER tool!");
                return;
            }

            CSmRay_HeightTool2 tool = (CSmRay_HeightTool2)Program.MainForm.m_frmSetup.m_SelectedTool;

            m_CogDisplaySetup.InteractiveGraphics.Clear();
            m_CogDisplaySetup.StaticGraphics.Clear();

            foreach (ListViewItem item in listViewLine.Items)
            {

                if (item.Selected == true)
                {
                    var lineNum = listViewLine.SelectedItems[0].Index;
                    if (lineNum < 0) return;
                    foreach (ListViewItem item2 in listResult.Items)
                    {

                        if (item2.Selected == true)
                        {
                            tool.RunProfile(m_CogDisplaySetup.Image, lineNum, item2.Index, m_CogDisplaySetup);

                        }
                    }
                }
            }



            CGlobal.m_SettingFormRun = false; // 2023.10.09  long ========================================
        }
        private void listResult_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResultView();
        }


        private void listResult_Click(object sender, EventArgs e)
        {

            ResultView();
        }

        private void listResult_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
