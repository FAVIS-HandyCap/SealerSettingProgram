using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Drawing;

using Cognex.VisionPro;
using Cognex.VisionPro.Caliper;
using Cognex.VisionPro.Display;

namespace FAVIS
{
    class CCaliperTool : CTool
    {
        ////////// Define Cog Tool ////////////////////
        private CogCaliperTool Tool = new CogCaliperTool();
        //private CogGraphicLabel ResultLabel = new CogGraphicLabel();


        public CogCaliperPolarityConstants m_nPolarity;
        public int m_nThreshold;
        public int m_nFilterSize;

        //public PointF m_ResultPos = new PointF();

        private CogCompositeShape m_ResultGraphics;

        public int m_nMode;   // 0:Contrast, 1:First
        private CogCaliperScorerPositionNeg PositionNeg = new CogCaliperScorerPositionNeg();
        private CogCaliperScorerContrast ScorerConstrast = new CogCaliperScorerContrast();

        public CCaliperTool()
        {
            m_nToolType = TOOL_TYPE.CALIPER;


            m_nPolarity = CogCaliperPolarityConstants.DontCare;
            m_nThreshold = 5;
            m_nFilterSize = 2;

            m_bOKCondition = true;


        }

        public CCaliperTool(string strName)
        {
            m_nToolType = TOOL_TYPE.CALIPER;

            m_strName = strName;

            m_nPolarity = CogCaliperPolarityConstants.DontCare;
            m_nThreshold = 5;
            m_nFilterSize = 2;

            m_bOKCondition = true;

            m_nMode = 1;  // contast

        }

        public override bool LoadParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.LoadParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////


            string szResult;

            // CALIPER Mode ( 0:contrast, 1:First)
            szResult = m_INIfile.ReadValue("CALIPER", "Mode");

            if (szResult != "")
            {
                m_nMode = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nMode = 0;
            }

            // CALIPER Threshold
            szResult = m_INIfile.ReadValue("CALIPER", "Threshold");

            if (szResult != "")
            {
                m_nThreshold = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nThreshold = 5;
            }

            // CALIPER Threshold
            szResult = m_INIfile.ReadValue("CALIPER", "Polarity");

            try
            {
                if (szResult != "")
                {
                    m_nPolarity = (CogCaliperPolarityConstants)(Convert.ToInt32(szResult));
                }
                else
                {
                    m_nPolarity = CogCaliperPolarityConstants.DontCare;
                }
            }
            catch
            {
                m_nPolarity = CogCaliperPolarityConstants.DontCare;
            }

            // CALIPER Filter Half size
            szResult = m_INIfile.ReadValue("CALIPER", "FilterSize");

            if (szResult != "")
            {
                m_nFilterSize = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nFilterSize = 2;
            }


            return true;

        }



        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Save Blob Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        //public void Save_Param(string strPath)
        public override bool SaveParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.SaveParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////

            m_INIfile.WriteValue("CALIPER", "Mode", m_nMode.ToString());
            m_INIfile.WriteValue("CALIPER", "Threshold", Convert.ToString(m_nThreshold));
            m_INIfile.WriteValue("CALIPER", "Polarity", Convert.ToString((int)m_nPolarity));
            m_INIfile.WriteValue("CALIPER", "FilterSize", Convert.ToString(m_nFilterSize));

            return true;
        }

        public override bool Run(ICogImage cogImage, CogDisplay display = null)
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
                return false;

            }
            else if (cogImage.ToString() == "Cognex.VisionPro.CogImage24PlanarColor")
            {
                //컬러 -> 모노
                cogImage = CogImageConvert.GetIntensityImage(cogImage, 0, 0, cogImage.Width, cogImage.Height);
            }

            //m_ResultPos.X = -1;
            //m_ResultPos.Y = -1;

            m_fDistFromOriginX = 0;
            m_fDistFromOriginY = 0;


            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Fixture값 적용
            ApplyFixture();
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


            Tool.RunParams.SingleEdgeScorers.Clear();
            if (m_nMode == 0)
            {
                Tool.RunParams.SingleEdgeScorers.Add(ScorerConstrast);
            }
            else
            {
                Tool.RunParams.SingleEdgeScorers.Add(PositionNeg);
            }

            Tool.InputImage = (CogImage8Grey)cogImage;
            Tool.Region = (CogRectangleAffine)m_NewFixtureRegion;

            Tool.RunParams.ContrastThreshold = m_nThreshold;
            Tool.RunParams.Edge0Polarity = m_nPolarity;
            Tool.RunParams.FilterHalfSizeInPixels = m_nFilterSize;


            Tool.Run();

            if (Tool.Results == null)
            {
                // 툴 에러!
                return false;
            }

            if (Tool.Results.Count <= 0)
            {
                // 찾은 결과가 없음

                if (display != null && m_bDisplay == true)
                {
                    CogRectangleAffine rect = new CogRectangleAffine((CogRectangleAffine)m_NewFixtureRegion);

                    rect.Color = CogColorConstants.Red;

                    display.StaticGraphics.Add((ICogGraphic)rect, "");
                }

                return false;
            }

            if (display != null && m_bDisplay == true)
            {
                m_ResultGraphics = Tool.Results[0].CreateResultGraphics(CogCaliperResultGraphicConstants.All);
                display.StaticGraphics.Add(m_ResultGraphics, "");
            }

            //m_ResultPos.X = (float)Tool.Results[0].PositionX;
            //m_ResultPos.Y = (float)Tool.Results[0].PositionY;

            // 결과 
            m_ptResult.X = (float)Tool.Results[0].PositionX;
            m_ptResult.Y = (float)Tool.Results[0].PositionY;

            // 픽스쳐를 위해 
            m_fDistFromOriginX = m_ptResult.X - m_fOriginX;
            m_fDistFromOriginY = m_ptResult.Y - m_fOriginY;



            return true;
        }

        public override void SetOrigin()
        {
            if (m_ptResult == null)
            {
                return;
            }

            m_fOriginX = m_ptResult.X;
            m_fOriginY = m_ptResult.Y;
        }
    }
}
