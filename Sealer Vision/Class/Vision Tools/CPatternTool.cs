using System;
using System.Collections.Generic;
using System.Text;
using Cognex.VisionPro.PMAlign;
using Cognex.VisionPro;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Cognex.VisionPro.ImageProcessing;
using Cognex.VisionPro.Display;

using Cognex.VisionPro.PixelMap;

namespace FAVIS
{
    public class CPatternTool : CTool
    {
     
        ////////// Define Cog Tool related on Pattern ////////////////////
        public CogPMAlignTool[] Tool = new CogPMAlignTool[CONSTANT.SUB_PATTERN];
        public CogRectangleAffine[] TrainRegion = new CogRectangleAffine[CONSTANT.SUB_PATTERN];
        //----------------------------------------------------------------------------------------------


        public double m_fAccptThreshold;
        public double m_fAngLow;
        public double m_fAngHigh;
        public double m_fScaleLow;
        public double m_fScaleHigh;


        public string[] m_strTrainImagePath = new string[CONSTANT.SUB_PATTERN];

        public double m_fResultScore;   // 결과 스코어 값(max)
        public CogCompositeShape m_ResultGraphic; // = new CogCompositeShape();
        public CogTransform2DLinear m_ResultPos = new CogTransform2DLinear();

        private CogImage8Grey[] m_MaskImaage = new CogImage8Grey[CONSTANT.SUB_PATTERN];

        private CogPixelMapTool m_pixelMapTool = new CogPixelMapTool();

        /// <summary>
        /// 멤버 함수 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// </summary>
        /// 




        public CPatternTool(string strName )
        {
            m_nToolType = TOOL_TYPE.PATTERN;
            m_strName = strName;

            Init();
        }

 
        #region public void Init()
        public new void Init()
        {
            base.Init();


            m_nToolType = TOOL_TYPE.PATTERN;

            m_fAccptThreshold = 0.5;
            m_fAngHigh = 0;
            m_fAngLow = 0;
            m_fScaleHigh = 1;
            m_fScaleLow = 1;

            for (int i = 0; i < CONSTANT.SUB_PATTERN; i++)
            {
                Tool[i] = new CogPMAlignTool();

                TrainRegion[i] = new CogRectangleAffine();

                Tool[i].Pattern.TrainAlgorithm = CogPMAlignTrainAlgorithmConstants.PatQuick;
                Tool[i].RunParams.RunAlgorithm = CogPMAlignRunAlgorithmConstants.BestTrained;
                Tool[i].RunParams.ZoneAngle.Configuration = CogPMAlignZoneConstants.LowHigh;
                Tool[i].RunParams.ZoneAngle.Low = CogMisc.DegToRad(0); //-10 * (Pi / 180)
                Tool[i].RunParams.ZoneAngle.High = CogMisc.DegToRad(0); //10 * (Pi / 180)
                Tool[i].RunParams.ZoneScale.Low = 1;
                Tool[i].RunParams.ZoneScale.High = 1;

                Tool[i].SearchRegion = m_SearchRegion;
                Tool[i].Pattern.TrainRegion = TrainRegion[i];

  
                TrainRegion[i].CenterX = 0;
                TrainRegion[i].CenterY = 0;
                TrainRegion[i].SideXLength = 100;
                TrainRegion[i].SideYLength = 100;
                TrainRegion[i].GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
                TrainRegion[i].Interactive = true;

                TrainRegion[i].SelectedSpaceName = "#";

                m_MaskImaage[i] = new CogImage8Grey();
            }

            m_fResultScore = 0;
            m_bUse = true;
        }
        #endregion



        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Load Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        #region Load_Param
        public override bool LoadParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Load_Param 먼저 실행 ( 공통 사항 Load )
            if (base.LoadParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////

            string szResult;
            string szSection = "PATTERN"; 
  
   
            // Pattern Accept Threshold
            szResult = m_INIfile.ReadValue(szSection, "Accept_Threshold");

            if (szResult != "")
            {
                m_fAccptThreshold = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fAccptThreshold = 0.5;
            }

            // Pattern Angle Low 
            szResult = m_INIfile.ReadValue(szSection, "AngleLow");

            if (szResult != "")
            {
                m_fAngLow = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fAngLow = 0;
            }

            // Pattern Angle High 
            szResult = m_INIfile.ReadValue(szSection, "AngleHigh");

            if (szResult != "")
            {
                m_fAngHigh = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fAngHigh = 0;
            }

            // Pattern Scale Low 
            szResult = m_INIfile.ReadValue(szSection, "ScaleLow");

            if (szResult != "")
            {
                m_fScaleLow = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fScaleLow = 1;
            }

            // Pattern Scale High
            szResult = m_INIfile.ReadValue(szSection, "ScaleHigh");

            if (szResult != "")
            {
                m_fScaleHigh = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fScaleHigh = 1;
            }

     


            // TRAIN Region
            for (int i = 0; i < CONSTANT.SUB_PATTERN; i++)
            {
                szSection = "TRAIN_REGION_" + i.ToString();

   
                szResult = m_INIfile.ReadValue(szSection, "CenterX");
                if (szResult != "")
                {
                    TrainRegion[i].CenterX = (Convert.ToDouble(szResult));
                }
                else
                {
                    TrainRegion[i].CenterX = 500;
                }

                szResult = m_INIfile.ReadValue(szSection, "CenterY");
                if (szResult != "")
                {
                    TrainRegion[i].CenterY = (Convert.ToDouble(szResult));
                }
                else
                {
                    TrainRegion[i].CenterY = 500;
                }

                szResult = m_INIfile.ReadValue(szSection, "Width");
                if (szResult != "")
                {
                    TrainRegion[i].SideXLength = (Convert.ToDouble(szResult));
                }
                else
                {
                    TrainRegion[i].SideXLength = 200;
                }

                szResult = m_INIfile.ReadValue(szSection, "Height");
                if (szResult != "")
                {
                    TrainRegion[i].SideYLength = (Convert.ToDouble(szResult));
                }
                else
                {
                    TrainRegion[i].SideYLength = 200;
                }

                szResult = m_INIfile.ReadValue(szSection, "Rotation");
                if (szResult != "")
                {
                    TrainRegion[i].Rotation = (Convert.ToDouble(szResult));
                }
                else
                {
                    TrainRegion[i].Rotation = 0;
                }
            }
              
            return true;
        }
        #endregion

        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Save Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        #region Save_Param
        public override bool SaveParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.SaveParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////

            string szSection = "PATTERN";

            m_INIfile.WriteValue(szSection, "Accept_Threshold", Convert.ToString(m_fAccptThreshold));
            m_INIfile.WriteValue(szSection, "AngleLow", Convert.ToString(m_fAngLow));
            m_INIfile.WriteValue(szSection, "AngleHigh", Convert.ToString(m_fAngHigh));
            m_INIfile.WriteValue(szSection, "ScaleLow", Convert.ToString(m_fScaleLow));
            m_INIfile.WriteValue(szSection, "ScaleHigh", Convert.ToString(m_fScaleHigh));


            for (int i = 0; i < CONSTANT.SUB_PATTERN; i++)
            {
                if (TrainRegion[i] == null)
                {
                    continue;
                }

                szSection = "TRAIN_REGION_" + i.ToString();

                m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(TrainRegion[i].CenterX));
                m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(TrainRegion[i].CenterY));
                m_INIfile.WriteValue(szSection, "Width", Convert.ToString(TrainRegion[i].SideXLength));
                m_INIfile.WriteValue(szSection, "Height", Convert.ToString(TrainRegion[i].SideYLength));
                m_INIfile.WriteValue(szSection, "Rotation", Convert.ToString(TrainRegion[i].Rotation));
                
            }
      
            return true;
        }
        #endregion


        public bool Train_Pattern(int nSubNo, bool bWhole, ICogImage cogImage, CogDisplay display = null)
        {
            if (nSubNo < 0)
            {
                return false;
            }

            if (cogImage == null)
            {
                return false;
            }

            if (cogImage.ToString() == "Cognex.VisionPro.CogImage16Range")
            {

                // Run Pixel Map tool to convert the range image to CogImage8Grey
                m_pixelMapTool.InputImage = cogImage;
                m_pixelMapTool.Run();
            }
            else if (cogImage.ToString() == "Cognex.VisionPro.CogImage24PlanarColor")
            {
                //컬러 -> 모노
                cogImage = CogImageConvert.GetIntensityImage(cogImage, 0, 0, cogImage.Width, cogImage.Height);
            }

            //Tool[nSubNo].Pattern.GrainLimitAutoSelect = false;
            //Tool[nSubNo].Pattern.GrainLimitFine = 1;
            //Tool[nSubNo].Pattern.GrainLimitCoarse = 2;

            if (cogImage.ToString() == "Cognex.VisionPro.CogImage16Range")
            {
                Tool[nSubNo].Pattern.TrainImage = m_pixelMapTool.OutputImage as CogImage8Grey;
                Tool[nSubNo].Pattern.TrainImage.SelectedSpaceName = "#";
            }
            else
            { 
                Tool[nSubNo].Pattern.TrainImage = (CogImage8Grey)cogImage;
                Tool[nSubNo].Pattern.TrainImageMask = Load_MaskImage(nSubNo);
            }

            if (bWhole == true)
            {
                Tool[nSubNo].Pattern.TrainRegion = null;  //전체 이미지

                Tool[nSubNo].Pattern.Origin.TranslationX = Tool[nSubNo].Pattern.TrainImage.Width/2;
                Tool[nSubNo].Pattern.Origin.TranslationY = Tool[nSubNo].Pattern.TrainImage.Height / 2;
            }
            else
            {
                Tool[nSubNo].Pattern.TrainRegion = TrainRegion[nSubNo];

                Tool[nSubNo].Pattern.Origin.TranslationX = TrainRegion[nSubNo].CenterX;
                Tool[nSubNo].Pattern.Origin.TranslationY = TrainRegion[nSubNo].CenterY;

            }

            

            try
            {
                Tool[nSubNo].Pattern.Train();
            }
            catch
            {
                
            }


            if (Tool[nSubNo].Pattern.Trained == true)
            {
    
                // 트레인 이미지 저장
                Save_TrainedImage(nSubNo, (CogImage8Grey)Tool[nSubNo].Pattern.GetTrainedPatternImage());

                //마스크이미지 저장
                Save_MaskImage(nSubNo, Tool[nSubNo].Pattern.GetTrainedPatternImageMask());


                SaveParam();

                if (display != null)
                {
                    Display_TrainedInfo(nSubNo, display);
                }

            }

            return Tool[nSubNo].Pattern.Trained;
        }

        public void Untrain(int nSubNo)
        {
            Tool[nSubNo].Pattern.Untrain();
        }

        public bool Save_TrainedImage(int nSubNo, CogImage8Grey po_TrainImage)
        {
            //if (m_strParentModel == "" || m_strParentInspect == "" || m_strName == "")
            //{
            //    return false;
            //}

            //string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strParentModel + "\\" + m_strParentInspect + "\\" + m_strName + "\\" + "Train_" + nSubNo + ".bmp";
            string strPath = m_strConfigPath + "\\" + "Train_" + nSubNo + ".bmp";

            CImageFile mo_ImageFile = new CImageFile();

            if (mo_ImageFile.Save_ImageFile(strPath, po_TrainImage) == false)
            {
                //Call frmMessage.SetMsg("Error", "Failed to Save pattern Trained Image")
                //frmMessage.Show vbModal
                return false;
            }

            return true;
        }

        public bool Save_MaskImage(int nSubNo, CogImage8Grey po_MaskImage)
        {
            //if (m_strParentModel == "" || m_strParentInspect == "" || m_strName == "")
            //{
            //    return false;
            //}

            //string strPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strParentModel + "\\" + m_strParentInspect + "\\Tool" + m_nToolID + "_Trained" + nSubNo + ".bmp";
            string strPath = m_strConfigPath + "\\" + "Mask_" + nSubNo + ".bmp";

            CImageFile ImageFile = new CImageFile();

            if (ImageFile.Save_ImageFile(strPath, po_MaskImage) == false)
            {
                //Call frmMessage.SetMsg("Error", "Failed to Save pattern Trained Image")
                //frmMessage.Show vbModal
                return false;
            }

            return true;
        }

        public CogImage8Grey Load_MaskImage(int nSubNo)
        {
            //if (m_strParentModel == "" || m_strParentInspect == "" || m_strName == "")
            //{
            //    return null;
            //}

            string strPath = m_strConfigPath + "\\" + "Mask_" + nSubNo + ".bmp";

            if (File.Exists(strPath) == false)
            {
                return null;
            }

            CImageFile mo_ImageFile = new CImageFile();

            m_MaskImaage[nSubNo] = (CogImage8Grey)mo_ImageFile.Load_ImageFile(strPath);

            return m_MaskImaage[nSubNo];

        }

        #region // 패턴툴 실행
        public override bool Run(ICogImage cogImage, CogDisplay display)
        {
            if (m_bUse == false)
            {
                return true;
            }

            if (cogImage == null)
            {
                return false;
            }

            if (cogImage.ToString() == "Cognex.VisionPro.CogImage16Range")
            {
                // Run Pixel Map tool to convert the range image to CogImage8Grey
                m_pixelMapTool.InputImage = cogImage;
                m_pixelMapTool.Run();

            }
            else if (cogImage.ToString() == "Cognex.VisionPro.CogImage24PlanarColor")
            {
                //컬러 -> 모노
                cogImage = CogImageConvert.GetIntensityImage(cogImage, 0, 0, cogImage.Width, cogImage.Height);
            }

            m_fDistFromOriginX = 0;
            m_fDistFromOriginY = 0;


            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Fixture값 적용
            base.Run(cogImage, display);
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////



            CogGraphicLabel label = new CogGraphicLabel();

            double max_score = CONSTANT.NOT_DEFINE;
            int max_index = CONSTANT.NOT_DEFINE;


            for (int i = 0; i < CONSTANT.SUB_PATTERN; i++)
            {
                if (Tool[i].Pattern.Trained == false)
                {
                    continue;
                }

                if (cogImage.ToString() == "Cognex.VisionPro.CogImage16Range")
                {
                    
                    Tool[i].InputImage = m_pixelMapTool.OutputImage as CogImage8Grey;
                    Tool[i].InputImage.SelectedSpaceName = "#";

                    //m_NewFixtureRegion.SelectedSpaceName = "@";
                }
                else
                {
                    Tool[i].InputImage = (CogImage8Grey)cogImage;
                }

                Tool[i].RunParams.AcceptThreshold = m_fAccptThreshold;
                Tool[i].RunParams.ZoneAngle.Low = CogMisc.DegToRad(m_fAngLow);
                Tool[i].RunParams.ZoneAngle.High = CogMisc.DegToRad(m_fAngHigh);
                Tool[i].RunParams.ZoneScale.Low = m_fScaleLow;
                Tool[i].RunParams.ZoneScale.High = m_fScaleHigh;

                Tool[i].SearchRegion = m_NewFixtureRegion;                  // Fixture 적용한 영역

                Tool[i].Run();

                if (Tool[i].Results == null)
                {
                    continue;
                }

                if (Tool[i].Results.Count > 0)
                {
                    if (Tool[i].Results[0].Score > Tool[i].RunParams.AcceptThreshold)
                    {
                        if (Tool[i].Results[0].Score > max_score)
                        {
                            max_score = Tool[i].Results[0].Score;
                            max_index = i;
                        }
                    }
                }
            } //end of for



            CogRectangleAffine rect = null;
            CogCircularAnnulusSection circle = null;

            if (m_nSearchRegionType == 0)
            {
                rect = (CogRectangleAffine)m_NewFixtureRegion;
            }
            else
            {
                circle = (CogCircularAnnulusSection)m_NewFixtureRegion;
            }


            if (max_score == CONSTANT.NOT_DEFINE)
            {
                if (display != null)
                {
                    if (m_bOKCondition == true)
                    {
                        if (m_nSearchRegionType == 0)
                        {
                            rect.Color = CogColorConstants.Red;
                            display.StaticGraphics.Add(rect, null);
                        }
                        else if (m_nSearchRegionType == 1)
                        {
                            circle.Color = CogColorConstants.Red;
                            display.StaticGraphics.Add(circle, null);
                        }

                    }
                    else
                    {
                        if (m_nSearchRegionType == 0)
                        {
                            rect.Color = CogColorConstants.Green;
                            display.StaticGraphics.Add(rect, null);
                        }
                        else if (m_nSearchRegionType == 1)
                        {
                            circle.Color = CogColorConstants.Green;
                            display.StaticGraphics.Add(circle, null);
                        }
                    }

                    
                }

                if (m_bOKCondition == true)
                {
                    return false;
                }
                else
                {
                    return true; // 못찾으면 OK
                }

            }


            m_ResultGraphic = new CogCompositeShape();
            m_ResultGraphic = Tool[max_index].Results[0].CreateResultGraphics(CogPMAlignResultGraphicConstants.MatchRegion | CogPMAlignResultGraphicConstants.Origin);

            

            // 서브패턴중 가장 메칭률 높은것이 결과스코어
            m_fResultScore = max_score;
            m_ResultPos = Tool[max_index].Results[0].GetPose();

            // 픽스쳐를 위해 저장
            m_fDistFromOriginX = m_ResultPos.TranslationX - m_fOriginX;
            m_fDistFromOriginY = m_ResultPos.TranslationY - m_fOriginY;
            
            if (display != null)
            {
                display.StaticGraphics.Add(m_ResultGraphic, null);

                CogGraphicLabel labelScore = new CogGraphicLabel();
                labelScore.Text = string.Format("{0:0.00}", max_score);
                labelScore.X = m_ResultPos.TranslationX;
                labelScore.Y = m_ResultPos.TranslationY + 100; 
                labelScore.Color = CogColorConstants.Green;

                display.StaticGraphics.Add(labelScore, null);

                if (m_bOKCondition == true)
                {
                    if (m_nSearchRegionType == 0)
                    {
                        rect.Color = CogColorConstants.Green;
                        display.StaticGraphics.Add(rect, null);
                    }
                    else if (m_nSearchRegionType == 1)
                    {
                        circle.Color = CogColorConstants.Green;
                        display.StaticGraphics.Add(circle, null);
                    }
                }
                else
                {
                    if (m_nSearchRegionType == 0)
                    {
                        rect.Color = CogColorConstants.Red;
                        display.StaticGraphics.Add(rect, null);
                    }
                    else if (m_nSearchRegionType == 1)
                    {
                        circle.Color = CogColorConstants.Red;
                        display.StaticGraphics.Add(circle, null);
                    }
                }
            }

            if (m_bOKCondition == true)
            {
                return true; // 찾으면 OK
            }
            else
            {
                return false; 
            }
        }
        #endregion

        public void Display_TrainedInfo(int nSubIndex, CogDisplay display)
        {
            //CogCopyRegionTool CopyRegion = new CogCopyRegionTool();
  
            if (Tool[nSubIndex].Pattern.Trained == true)
            {
                //CopyRegion.InputImage = Tool[nSubIndex].Pattern.TrainImage;
                //CopyRegion.Region = TrainRegion[nSubIndex];
                //CopyRegion.Run();
                //display.Image = CopyRegion.OutputImage;

                if (display != null)
                {

                    display.Fit();

                    Tool[nSubIndex].Pattern.GetTrainedPatternImage().SelectedSpaceName = "#";

                    display.Image = Tool[nSubIndex].Pattern.GetTrainedPatternImage();
                    display.StaticGraphics.Clear();

                    
                    

                    CogGraphicCollection cg1 = new CogGraphicCollection();
                    CogGraphicCollection cg2 = new CogGraphicCollection();

                    cg1 = Tool[nSubIndex].Pattern.CreateGraphicsCoarse(CogColorConstants.Yellow);
                    display.StaticGraphics.AddList(cg1, Convert.ToString(nSubIndex));

                    cg2 = Tool[nSubIndex].Pattern.CreateGraphicsFine(CogColorConstants.Green);
                    display.StaticGraphics.AddList(cg2, Convert.ToString(nSubIndex));
                }
            }
            else
            {
                //Call frmMessage.SetMsg("Warnig", "This fixture is not trained")
                //frmMessage.Show vbModal

            }

        }


        public void SetMaskImage(int nSubNo, CogImage8Grey MaskImage)
        {
            Tool[nSubNo].Pattern.TrainImageMask = MaskImage;
        }

        public override void SetOrigin()
        {
            if (m_ResultPos == null)
            {
                return;
            }

            m_fOriginX = m_ResultPos.TranslationX;
            m_fOriginY = m_ResultPos.TranslationY;
        }             
    }
}
