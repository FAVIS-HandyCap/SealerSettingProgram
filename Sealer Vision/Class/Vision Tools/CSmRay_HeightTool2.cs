using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using System.Runtime.InteropServices;
using Cognex.VisionPro.ImageProcessing;
using System.Drawing;
using System.Collections;
using Cognex.VisionPro.Caliper;
using System.Windows.Media;
using Cognex.VisionPro3D;
using uEye;
using QWhale.Syntax;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using System.Reflection.Emit;
using System.Threading;
using System.Windows.Media.Media3D;
using System.IO;
using System.Security.Cryptography;
using uEye.Defines;
using System.Windows.Media.Animation;

namespace FAVIS
{
    class CSmRay_HeightTool2 : CTool
    {
        ArrayList m_LineList = new ArrayList();
        public CBlobTool m_BlobTool = new CBlobTool();
        public int m_nTotalLine;

        //20240118 JSK
        public ArrayList m_WidhtStartPosX = new ArrayList();
        public ArrayList m_median = new ArrayList();
        public ArrayList m_WidthEndPosX = new ArrayList();
        public ArrayList m_WidthStartPosY = new ArrayList();
        public ArrayList m_WidthEndPosY = new ArrayList();

        public struct dateResult
        {
            public int nLine;
            public int nRegionNum;
        }
        public List<dateResult> m_OriginData = new List<dateResult>(); //KCG

        public CCaliperTool[] m_CaliperTool = new CCaliperTool[2];
        public CogCaliperPolarityConstants m_nCaliper_Polarity;
        public int m_nCaliper_Threshold;
        public int m_nCaliper_FilterSize;
        public int m_nCaliper_Mode;

        private CogGraphicLabel ResultLabel = new CogGraphicLabel();
        public CogLineSegment Cal_line = new CogLineSegment();

        // 높이 검사
      

        public int m_nMaxPointCount; //최대 값 추출 개수
        public int m_nMinPointCount; //최소 값 추출 개수
        public double m_nActualSize; // 켈리브레이션 제품 실제 높이
        public double m_nWidthActualSize; // 켈리브레이션 제품 실제 폭
        public List<double> m_nWidthPixelSize = new List<double>();
        public List<PeakSize> m_nPeakRegion = new List<PeakSize>();
        public List<PixeData> m_nSinglePixelResolution = new List<PixeData>(); // 켈리브레이션 1필셀당 높이값
        public List<double> m_nAvgPixelResolution = new List<double>(); // 켈리브레이션 1필셀당 높이값
        public int[] m_nSinglePixelResolutionCount;
        public double m_nMinPeak;
        public double m_nMaxPeak;
        public int m_nNgCount_Peak;
        public double m_nMinWidthPeak;   //Min Width
        public double m_nMaxWidthPeak;   //Max Width
        public int m_nWidthNGCount_Peak;  //NGCount Width

        //높이 블럽 검사
        public double m_nBasePiont;
        public int m_nMorphologyCount;
        public int m_nConnectivityMin;
        public double m_nBaseMinData;
        public List<double> m_nBaseMinDataAvg = new List<double>();
        public List<Area> m_nMinMaxArea = new List<Area>(); // 블럽 개별스팩
        public int m_nSelectPixelResolution;

        // 폭 검사
        public bool m_bUseThickness;
        public double m_nCaliperRegionWidth; //폭 검사 가로폭 (캘리퍼툴)
        public double m_nCaliperRegionHeight; //폭 검사 세로폭 (캘리퍼툴)
        public double m_nMinThick;
        public double m_nMaxThick;
        public int m_nNgCount_Thick;

        public double m_IncreasePoint;
        public double m_DecreasePoint;
        public double m_IncreasePointX;
        public double m_DecreasePointX;

        public double m_IncreasePoint_1st;
        public double m_DecreasePoint_1st;
        public double m_IncreasePointX_1st;
        public double m_DecreasePointX_1st;

        public double m_IncreasePoint_2st;
        public double m_DecreasePoint_2st;
        public double m_IncreasePointX_2st;
        public double m_DecreasePointX_2st;


        public double m_StartSearchRegionX;
        public double m_StartSearchRegionY;
        //

        public double m_dLeftPoint;
        public double m_dLeftPointX;
        public double m_dRightPoint;
        public double m_dRightPointX;

        public double m_dLeft_1st;
        public double m_dRight_1st;
        public int m_nLeftX_1st;
        public int m_nRightX_1st;

        public double m_dLeft_2st;
        public double m_dRight_2st;
        public int m_nLeftX_2st;
        public int m_nRightX_2st;

        public double m_DisPlayLable_X_Left;
        public double m_DisPlayLable_Y_Left;

        public double m_DisPlayLable_X_Right;
        public double m_DisPlayLable_Y_Right;
        private bool CalibrationCheck = false;
        public double m_fCalibration;

        public CogRectangleAffine m_SearchRegion_Peak = new CogRectangleAffine();
        public CogRectangleAffine m_SearchRegion_Base = new CogRectangleAffine();
    

        public bool m_bFixedBase;
        public double m_fLimitHigh;
        public double m_fLimitLow;

        // 2022.04.18
        // kgd modify
        public double[] m_fBase = new double[30];

        public int toolIndex;
        private ushort[] m_wImage;
        public CogImage16Grey m_FilterdImage = new CogImage16Grey();
        //public double m_fBase;

        public class Area
        {
            public int m_nMinArea { get; set; }
            public int m_nMaxArea { get; set; }
            public int m_nblobCount { get; set; }
        }

        public class PixeData
        {
            public double[] m_nSingleData { get; set; }
        }

        public class PeakSize
        {




            public bool m_bHeightUse { get; set; } //높이 검사 Use
            public double m_nPeakRegionWidth { get; set; } //높이 검사 가로폭
            public double m_nPeakRegionHeight { get; set; } //높이 검사 세로폭

            public int m_nMaxPeakLimit { get; set; } //높이 검사 가로폭
            public int m_nMinPeakLimit { get; set; } //높이 검사 세로폭


            public int m_nWidth_PixelFilter { get; set; } //높이 검사 가로폭
            public int m_nWidth_Threshold_L { get; set; } //높이 검사 세로폭
            public int m_nWidth_Threshold_R { get; set; } //높이 검사 세로폭

            public bool m_bWidthtUse { get; set; } // 폭검사 Use
            public double m_nWidth_Min { get; set; } // 폭검사 Min //2024.01.21  long ========================================
            public double m_nWidth_Max { get; set; } //폭검사 Max //2024.01.21  long ========================================
            public double m_nWidth_NgCount { get; set; } //폭검사 ng 갯수 //2024.01.21  long ========================================
        }



        public CSmRay_HeightTool2(string strName)
        {
            m_nToolType = TOOL_TYPE.SMRAY_HEIGHT2;
            m_strName = strName;

            m_nCaliperRegionWidth = 20; //캘리퍼툴의 검사 가로폭
            m_nCaliperRegionHeight = 100; //캘리퍼툴의 검사 높이

            m_nMinThick = 1.5;
            m_nMaxThick = 3;

            m_nNgCount_Thick = 5;

            m_nCaliper_Threshold = 10;
            m_nCaliper_Polarity = CogCaliperPolarityConstants.DontCare;
            m_nCaliper_FilterSize = 2;

            for (int i = 0; i < 2; i++)
            {
                m_CaliperTool[i] = new CCaliperTool();
            }

            m_SearchRegion_Base.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
            m_SearchRegion_Base.Interactive = true;
        }

        // 2022.04.18
        // kgd add
        public void setIndex(int index)
        {
            toolIndex = index;
        }

        public override bool LoadParam()
        {
            // 베이스 클래스 먼저 실행
            base.LoadParam();

            // 필요한 부분 추가 로딩
            string szResult = "";
            double sx, sy, ex, ey;

            szResult = m_INIfile.ReadValue("PEAK", "MinWidthPeak");

            if (szResult != "")
            {
                m_nMinWidthPeak = Convert.ToDouble(szResult);
            }
            else
            {
                m_nMinWidthPeak = 10;
            }

            // 높이 검사 Max 
            szResult = m_INIfile.ReadValue("PEAK", "MaxWidthPeak");

            if (szResult != "")
            {
                m_nMaxWidthPeak = Convert.ToDouble(szResult);
            }
            else
            {
                m_nMaxWidthPeak = 20;
            }

            // 높이 검사 Ng Count
            szResult = m_INIfile.ReadValue("PEAK", "WidthNgCount");

            if (szResult != "")
            {
                m_nWidthNGCount_Peak = Convert.ToInt32(szResult);
            }
            else
            {
                m_nWidthNGCount_Peak = 1;
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            #region /// 높이 검사

            // 높이 검사 Region Width

            // 높이 검사 Min 
            szResult = m_INIfile.ReadValue("PEAK", "MinPeak");

            if (szResult != "")
            {
                m_nMinPeak = Convert.ToDouble(szResult);
            }
            else
            {
                m_nMinPeak = 10;
            }

            // 높이 검사 Max 
            szResult = m_INIfile.ReadValue("PEAK", "MaxPeak");

            if (szResult != "")
            {
                m_nMaxPeak = Convert.ToDouble(szResult);
            }
            else
            {
                m_nMaxPeak = 20;
            }

            // 높이 검사 Ng Count
            szResult = m_INIfile.ReadValue("PEAK", "NgCount");

            if (szResult != "")
            {
                m_nNgCount_Peak = Convert.ToInt32(szResult);
            }
            else
            {
                m_nNgCount_Peak = 1;
            }

            szResult = m_INIfile.ReadValue("PEAK", "BasePiont");

            if (szResult != "")
            {
                m_nBasePiont = Convert.ToDouble(szResult);
            }
            else
            {
                m_nBasePiont = 10;
            }

            szResult = m_INIfile.ReadValue("PEAK", "MorphologyCount");

            if (szResult != "")
            {
                m_nMorphologyCount = Convert.ToInt32(szResult);
            }
            else
            {
                m_nMorphologyCount = 0;
            }

            szResult = m_INIfile.ReadValue("PEAK", "ConnectivityMin");

            if (szResult != "")
            {
                m_nConnectivityMin = Convert.ToInt32(szResult);
            }
            else
            {
                m_nConnectivityMin = 0;
            }

            szResult = m_INIfile.ReadValue("PEAK", "SelectPixelResolution");

            if (szResult != "")
            {
                m_nSelectPixelResolution = Convert.ToInt32(szResult);
            }
            else
            {
                m_nSelectPixelResolution = 0;
            }


            // Total Line number
            szResult = m_INIfile.ReadValue("COMMON", "TotalLine");

            if (szResult != "")
            {
                m_nTotalLine = Convert.ToInt32(szResult);
            }
            else
            {
                m_nTotalLine = 0;
            }
            m_nMinMaxArea.Clear();
            m_nPeakRegion.Clear();
            for (int i = 0; i < m_nTotalLine; i++)
            {

                int min, max, minLimit, maxLimit, Count, WidthPixelFilter, WidthThresHoldL, WidthThresHoldR;
                //double Width, Height;
                double Width, Height, WidthMin, WidthMax, WidthNgCount;

                bool HeightUse , WidthtUse;

                szResult = m_INIfile.ReadValue("PEAK", "RegionWidth" + i);

                if (szResult != "")
                {
                    Width = Convert.ToDouble(szResult);
                }
                else
                {
                    Width = 30;
                }

                // 높이 검사 Region Width
                szResult = m_INIfile.ReadValue("PEAK", "RegionHeight" + i);

                if (szResult != "")
                {
                    Height = Convert.ToDouble(szResult);
                }
                else
                {
                    Height = 30;
                }

                szResult = m_INIfile.ReadValue("PEAK", "WidthFilter" + i);

                if (szResult != "")
                {
                    WidthPixelFilter = Convert.ToInt32(szResult);
                }
                else
                {
                    WidthPixelFilter = 2;
                }


                // 높이 검사 Region Width
                szResult = m_INIfile.ReadValue("PEAK", "WidthThresHold_L" + i);

                if (szResult != "")
                {
                    WidthThresHoldL = Convert.ToInt32(szResult);
                }
                else
                {
                    WidthThresHoldL = 600;
                }
                szResult = m_INIfile.ReadValue("PEAK", "WidthThresHold_R" + i);

                if (szResult != "")
                {
                    WidthThresHoldR = Convert.ToInt32(szResult);
                }
                else
                {
                    WidthThresHoldR = 600;
                }




                szResult = m_INIfile.ReadValue("PEAK", "MaxPeakLimit" + i);

                if (szResult != "")
                {
                    maxLimit = Convert.ToInt32(szResult);
                }
                else
                {
                    maxLimit = 3000;
                }

                // 높이 검사 Region Width
                szResult = m_INIfile.ReadValue("PEAK", "MinPeakLimit" + i);

                if (szResult != "")
                {
                    minLimit = Convert.ToInt32(szResult);
                }
                else
                {
                    minLimit = 3000;
                }

                szResult = m_INIfile.ReadValue("PEAK", "MinArea" + i);

                if (szResult != "")
                {
                    min = Convert.ToInt32(szResult);
                }
                else
                {
                    min = 1000;
                }

                szResult = m_INIfile.ReadValue("PEAK", "MaxArea" + i);

                if (szResult != "")
                {
                    max = Convert.ToInt32(szResult);
                }
                else
                {
                    max = 3000;
                }

                szResult = m_INIfile.ReadValue("PEAK", "blobCount" + i);

                if (szResult != "")
                {
                    Count = Convert.ToInt32(szResult);
                }
                else
                {
                    Count = 2;
                }

                szResult = m_INIfile.ReadValue("PEAK", "HeightUse" + i);
                if (szResult != "")
                {
                    HeightUse = Convert.ToBoolean(szResult);
                }
                else
                {
                    HeightUse = true;
                }

                //2024.01.21  long ========================================
                // Width Min
                szResult = m_INIfile.ReadValue("BaseWidth", "WidthMin" + i);
                if (szResult != "")
                {
                    WidthMin = Convert.ToDouble(szResult);
                }
                else
                {
                    WidthMin = 6.5;
                }
                // Width Max
                szResult = m_INIfile.ReadValue("BaseWidth", "WidthMax" + i);
                if (szResult != "")
                {
                    WidthMax = Convert.ToDouble(szResult);
                }
                else
                {
                    WidthMax = 20;
                }
                // Width NgCount
                szResult = m_INIfile.ReadValue("BaseWidth", "WidthNgCount" + i);
                if (szResult != "")
                {
                    WidthNgCount = Convert.ToDouble(szResult);
                }
                else
                {
                    WidthNgCount = 2;
                }

                szResult = m_INIfile.ReadValue("BaseWidth", "WidthtUse" + i);
                if (szResult != "")
                {
                    WidthtUse = Convert.ToBoolean(szResult);
                }
                else
                {
                    WidthtUse = true;
                }


                m_nMinMaxArea.Add(new Area() { m_nMinArea = min, m_nMaxArea = max, m_nblobCount = Count });
                //2024.01.21  long ========================================
                //m_nPeakRegion.Add(new PeakSize() { m_nPeakRegionWidth = Width, m_nPeakRegionHeight = Height, m_nMaxPeakLimit = maxLimit, m_nMinPeakLimit = minLimit , m_nWidth_PixelFilter = WidthPixelFilter, m_nWidth_Threshold = WidthThresHold});
                m_nPeakRegion.Add(new PeakSize() { m_bHeightUse = HeightUse, m_nPeakRegionWidth = Width, m_nPeakRegionHeight = Height, m_nMaxPeakLimit = maxLimit, m_nMinPeakLimit = minLimit, m_nWidth_PixelFilter = WidthPixelFilter, m_nWidth_Threshold_L = WidthThresHoldL, m_nWidth_Threshold_R = WidthThresHoldR, m_bWidthtUse = WidthtUse, m_nWidth_Min = WidthMin, m_nWidth_Max = WidthMax, m_nWidth_NgCount = WidthNgCount});
                //2024.01.21  long ========================================


            }
            // Base 영역 CenterX
            szResult = m_INIfile.ReadValue("BASE", "CenterX");

            if (szResult != "")
            {
                m_SearchRegion_Base.CenterX = Convert.ToDouble(szResult);
            }
            else
            {
                m_SearchRegion_Base.CenterX = 200;
            }

            // Base 영역 CenterY
            szResult = m_INIfile.ReadValue("BASE", "CenterY");

            if (szResult != "")
            {
                m_SearchRegion_Base.CenterY = Convert.ToDouble(szResult);
            }
            else
            {
                m_SearchRegion_Base.CenterY = 200;
            }

            // Base 영역 width
            szResult = m_INIfile.ReadValue("BASE", "Width");

            if (szResult != "")
            {
                m_SearchRegion_Base.SideXLength = Convert.ToDouble(szResult);
            }
            else
            {
                m_SearchRegion_Base.SideXLength = 30;
            }

            // Base 영역 width
            szResult = m_INIfile.ReadValue("BASE", "Height");

            if (szResult != "")
            {
                m_SearchRegion_Base.SideYLength = Convert.ToDouble(szResult);
            }
            else
            {
                m_SearchRegion_Base.SideYLength = 50;
            }

            // Base Limit High
            szResult = m_INIfile.ReadValue("BASE", "LimitHigh");

            if (szResult != "")
            {
                m_fLimitHigh = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fLimitHigh = 50000;
            }

            // Base Limit Low
            szResult = m_INIfile.ReadValue("BASE", "LimitLow");

            if (szResult != "")
            {
                m_fLimitLow = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fLimitLow = 10000;
            }

            // Use Fixed base
            szResult = m_INIfile.ReadValue("BASE", "Fixed");

            if (szResult != "")
            {
                m_bFixedBase = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bFixedBase = true;
            }

            // 2022.04.18
            // kgd modify
            //===========================================================================
            // Base Value

            for (int n = 0; n < 20; n++)
            {
                szResult = m_INIfile.ReadValue("BASE", "Value_" + n);

                if (szResult != "")
                {
                    m_fBase[n] = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_fBase[n] = 28000;
                }
            }

            //if (szResult != "")
            //{
            //    m_fBase = (Convert.ToDouble(szResult));
            //}
            //else
            //{
            //    m_fBase = 28000;
            //}

            //szResult = m_INIfile.ReadValue("BASE", "Value");
            //===========================================================================

            #endregion // 높이검사 끝



            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            #region /// 폭 검사
            // Use THICKNESS 
            szResult = m_INIfile.ReadValue("THICKNESS", "UseThickness");

            if (szResult != "")
            {
                m_bUseThickness = Convert.ToBoolean(szResult);
            }
            else
            {
                m_bUseThickness = false;
            }

            // THICKNESS Region Width
            szResult = m_INIfile.ReadValue("THICKNESS", "RegionWidth");

            if (szResult != "")
            {
                m_nCaliperRegionWidth = Convert.ToDouble(szResult);
            }
            else
            {
                m_nCaliperRegionWidth = 20;
            }

            // THICKNESS Region Width
            szResult = m_INIfile.ReadValue("THICKNESS", "RegionHeight");

            if (szResult != "")
            {
                m_nCaliperRegionHeight = Convert.ToDouble(szResult);
            }
            else
            {
                m_nCaliperRegionHeight = 30;
            }

            // Min Thick
            szResult = m_INIfile.ReadValue("THICKNESS", "MinThick");

            if (szResult != "")
            {
                m_nMinThick = Convert.ToDouble(szResult);
            }
            else
            {
                m_nMinThick = 10;
            }

            // Max Thick
            szResult = m_INIfile.ReadValue("THICKNESS", "MaxThick");

            if (szResult != "")
            {
                m_nMaxThick = Convert.ToDouble(szResult);
            }
            else
            {
                m_nMaxThick = 20;
            }

            // Ng Count
            szResult = m_INIfile.ReadValue("THICKNESS", "NgCount");

            if (szResult != "")
            {
                m_nNgCount_Thick = Convert.ToInt32(szResult);
            }
            else
            {
                m_nNgCount_Thick = 1;
            }
            #endregion // 폭 검사 끝






            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // CALIPER Threshold
            szResult = m_INIfile.ReadValue("CALIPER", "Threshold");

            if (szResult != "")
            {
                m_nCaliper_Threshold = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nCaliper_Threshold = 10;
            }

            // CALIPER Threshold
            szResult = m_INIfile.ReadValue("CALIPER", "Polarity");

            try
            {
                if (szResult != "")
                {
                    m_nCaliper_Polarity = (CogCaliperPolarityConstants)(Convert.ToInt32(szResult));
                }
                else
                {
                    m_nCaliper_Polarity = CogCaliperPolarityConstants.DontCare;
                }
            }
            catch
            {
                m_nCaliper_Polarity = CogCaliperPolarityConstants.DontCare;
            }

            // CALIPER Filter Half size
            szResult = m_INIfile.ReadValue("CALIPER", "FilterSize");

            if (szResult != "")
            {
                m_nCaliper_FilterSize = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nCaliper_FilterSize = 2;
            }

            // CALIPER Mode
            szResult = m_INIfile.ReadValue("CALIPER", "Mode");

            if (szResult != "")
            {
                m_nCaliper_Mode = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nCaliper_Mode = 0;
            }


            szResult = m_INIfile.ReadValue("COMMON", "Calibration");
            if (szResult == "")
            {
                m_fCalibration = 0.015;
            }
            else if (szResult != "0") // 2022.04.18 kgd modify, origin is szResult !=""
            {
                m_fCalibration = Convert.ToDouble(szResult);
            }





            // Line(s)
            for (int i = 0; i < m_nTotalLine; i++)
            {
                m_nSinglePixelResolutionCount = new int[m_nTotalLine];
   
                szResult = m_INIfile.ReadValue("LINE" + i, "sx");
                if (szResult != "")
                {
                    sx = Convert.ToDouble(szResult);
                }
                else
                {
                    sx = 0;
                }

                szResult = m_INIfile.ReadValue("LINE" + i, "sy");
                if (szResult != "")
                {
                    sy = Convert.ToDouble(szResult);
                }
                else
                {
                    sy = 0;
                }

                szResult = m_INIfile.ReadValue("LINE" + i, "ex");
                if (szResult != "")
                {
                    ex = Convert.ToDouble(szResult);
                }
                else
                {
                    ex = 0;
                }

                szResult = m_INIfile.ReadValue("LINE" + i, "ey");
                if (szResult != "")
                {
                    ey = Convert.ToDouble(szResult);
                }
                else
                {
                    ey = 0;
                }

                CogLineSegment line = new CogLineSegment();

                line.StartX = sx;
                line.StartY = sy;
                line.EndX = ex;
                line.EndY = ey;

                AddLine(line);

                szResult = m_INIfile.ReadValue("CAL_PEAK" + i, "PixelResolution");

                if (szResult != "")
                {
                    m_nAvgPixelResolution.Add(Convert.ToDouble(szResult));
                }
                else
                {
                    m_nAvgPixelResolution.Add(0);
                }

                szResult = m_INIfile.ReadValue("SINGLECAL_PEAK" + i, "SinglePixelResolutionCount");

                if (szResult != "")
                {
                    m_nSinglePixelResolutionCount[i] = Convert.ToInt32(szResult);
                }
                else
                {
                    m_nSinglePixelResolutionCount[i] = 0;
                }
                double[] SingPixelData = new double[m_nSinglePixelResolutionCount[i]];

                szResult = m_INIfile.ReadValue("WIDTH_PIXELSIZE" + i, "m_nWidthPixelSize");

                if (szResult != "")
                {
                    m_nWidthPixelSize.Add(Convert.ToDouble(szResult));
                }
                else
                {
                    m_nWidthPixelSize.Add(0);
                }
               


                for (int j = 0; j < m_nSinglePixelResolutionCount[i]; j++)
                {
                    szResult = m_INIfile.ReadValue("SINGLECAL_PEAK" + i + "," + j, "SingPixelData");

                    if (szResult != "")
                    {
                        SingPixelData[j] = Convert.ToDouble(szResult);
                    }
                    else
                    {
                        SingPixelData[j] = 0;
                    }
                }
                m_nSinglePixelResolution.Add(new PixeData() { m_nSingleData = SingPixelData });
            }


            szResult = m_INIfile.ReadValue("CAL_LINE", "sx");
            if (szResult != "")
            {
                sx = Convert.ToDouble(szResult);
            }
            else
            {
                sx = 0;
            }

            szResult = m_INIfile.ReadValue("CAL_LINE", "sy");
            if (szResult != "")
            {
                sy = Convert.ToDouble(szResult);
            }
            else
            {
                sy = 0;
            }

            szResult = m_INIfile.ReadValue("CAL_LINE", "ex");
            if (szResult != "")
            {
                ex = Convert.ToDouble(szResult);
            }
            else
            {
                ex = 0;
            }

            szResult = m_INIfile.ReadValue("CAL_LINE", "ey");
            if (szResult != "")
            {
                ey = Convert.ToDouble(szResult);
            }
            else
            {
                ey = 0;
            }

            Cal_line.StartX = sx;
            Cal_line.StartY = sy;
            Cal_line.EndX = ex;
            Cal_line.EndY = ey;

            szResult = m_INIfile.ReadValue("CAL_PEAK", "MAxPointCount");

            if (szResult != "")
            {
                m_nMaxPointCount = Convert.ToInt32(szResult);
            }
            else
            {
                m_nMaxPointCount = 30;
            }

            // 높이 검사 Region Width
            szResult = m_INIfile.ReadValue("CAL_PEAK", "MinPointCount");

            if (szResult != "")
            {
                m_nMinPointCount = Convert.ToInt32(szResult);
            }
            else
            {
                m_nMinPointCount = 30;
            }

            szResult = m_INIfile.ReadValue("CAL_PEAK", "ActualSize");

            if (szResult != "")
            {
                m_nActualSize = Convert.ToDouble(szResult);
            }
            else
            {
                m_nActualSize = 0;
            }


            szResult = m_INIfile.ReadValue("CAL_PEAK", "WidthActualSize");

            if (szResult != "")
            {
                m_nWidthActualSize = Convert.ToDouble(szResult);
            }
            else
            {
                m_nWidthActualSize = 11;
            }
            // 높이 검사 Region Width




            return true;
        }

        public override bool SaveParam()
        {
            // 베이스 클래스 먼저 실행
            base.SaveParam();

            m_INIfile.WriteValue("COMMON", "TotalLine", m_nTotalLine.ToString());

            m_INIfile.WriteValue("COMMON", "Calibration", Convert.ToString(m_fCalibration));

            for (int i = 0; i < m_nTotalLine; i++)
            {
                CogLineSegment line = Get_Line(i);

                m_INIfile.WriteValue("LINE" + i, "sx", line.StartX.ToString());
                m_INIfile.WriteValue("LINE" + i, "sy", line.StartY.ToString());
                m_INIfile.WriteValue("LINE" + i, "ex", line.EndX.ToString());
                m_INIfile.WriteValue("LINE" + i, "ey", line.EndY.ToString());
                m_INIfile.WriteValue("CAL_PEAK" + i, "PixelResolution", m_nAvgPixelResolution[i].ToString());

                if (CalibrationCheck == true)
                {
                    m_INIfile.WriteValue("SINGLECAL_PEAK" + i, "SinglePixelResolutionCount", m_nSinglePixelResolutionCount[i].ToString());

                    for (int j = 0; j < m_nSinglePixelResolutionCount[i]; j++)
                    {
                        m_INIfile.WriteValue("SINGLECAL_PEAK" + i + "," + j, "SingPixelData", m_nSinglePixelResolution[i].m_nSingleData[j].ToString());
                    }

                }

                m_INIfile.WriteValue("WIDTH_PIXELSIZE" + i, "m_nWidthPixelSize", m_nWidthPixelSize[i].ToString());

   
                // 높이 검사 Region Width
                m_INIfile.WriteValue("PEAK", "RegionWidth" + i, m_nPeakRegion[i].m_nPeakRegionWidth.ToString());

                // 높이 검사 Region Height
                m_INIfile.WriteValue("PEAK", "RegionHeight" + i, m_nPeakRegion[i].m_nPeakRegionHeight.ToString());

                m_INIfile.WriteValue("PEAK", "WidthFilter" + i, m_nPeakRegion[i].m_nWidth_PixelFilter.ToString());

                m_INIfile.WriteValue("PEAK", "WidthThresHold_L" + i, m_nPeakRegion[i].m_nWidth_Threshold_L.ToString());

                m_INIfile.WriteValue("PEAK", "WidthThresHold_R" + i, m_nPeakRegion[i].m_nWidth_Threshold_R.ToString());

                // 높이 Max 검사 Limit 값
                m_INIfile.WriteValue("PEAK", "MaxPeakLimit" + i, m_nPeakRegion[i].m_nMaxPeakLimit.ToString());

                // 높이 Min 검사 Limit 값
                m_INIfile.WriteValue("PEAK", "MinPeakLimit" + i, m_nPeakRegion[i].m_nMinPeakLimit.ToString());

                m_INIfile.WriteValue("PEAK", "HeightUse" + i, m_nPeakRegion[i].m_bHeightUse.ToString());


                // Width Min
                m_INIfile.WriteValue("BaseWidth", "WidthMin" + i, m_nPeakRegion[i].m_nWidth_Min.ToString());
                // Width Max
                m_INIfile.WriteValue("BaseWidth", "WidthMax" + i, m_nPeakRegion[i].m_nWidth_Max.ToString());
                // Width NgCount
                m_INIfile.WriteValue("BaseWidth", "WidthNgCount" + i, m_nPeakRegion[i].m_nWidth_NgCount.ToString());

                
                // Width NgCount
                m_INIfile.WriteValue("BaseWidth", "WidthtUse" + i, m_nPeakRegion[i].m_bWidthtUse.ToString());
            }


            CalibrationCheck = false;
            // 높이 검사 Min Thick
            m_INIfile.WriteValue("PEAK", "MinPeak", m_nMinPeak.ToString());

            // 높이 검사 Max Thick
            m_INIfile.WriteValue("PEAK", "MaxPeak", m_nMaxPeak.ToString());

            // 높이 검사 Ng Count
            m_INIfile.WriteValue("PEAK", "NgCount", m_nNgCount_Peak.ToString());

            //20240119 JSK
            m_INIfile.WriteValue("PEAK", "MinWidthPeak", m_nMinWidthPeak.ToString());
            m_INIfile.WriteValue("PEAK", "MaxWidthPeak", m_nMaxWidthPeak.ToString());
            m_INIfile.WriteValue("PEAK", "WidthNgCount", m_nWidthNGCount_Peak.ToString());

            // 높이 블럽 검사 기준 값
            m_INIfile.WriteValue("PEAK", "BasePiont", m_nBasePiont.ToString());

            // 높이 블럽 검사 
            m_INIfile.WriteValue("PEAK", "MorphologyCount", m_nMorphologyCount.ToString());

            m_INIfile.WriteValue("PEAK", "SelectPixelResolution", m_nSelectPixelResolution.ToString());



            // 높이 블럽 검사 블럽 촤소량
            m_INIfile.WriteValue("PEAK", "ConnectivityMin", m_nConnectivityMin.ToString());
            for (int i = 0; i < m_nTotalLine; i++)
            {
                // 높이 블럽 검사 Min
                m_INIfile.WriteValue("PEAK", "MinArea" + i, m_nMinMaxArea[i].m_nMinArea.ToString());

                // 높이 블럽 검사 Max
                m_INIfile.WriteValue("PEAK", "MaxArea" + i, m_nMinMaxArea[i].m_nMaxArea.ToString());

                m_INIfile.WriteValue("PEAK", "blobCount" + i, m_nMinMaxArea[i].m_nblobCount.ToString());
            }



            // Base 
            m_INIfile.WriteValue("BASE", "CenterX", m_SearchRegion_Base.CenterX.ToString());
            m_INIfile.WriteValue("BASE", "CenterY", m_SearchRegion_Base.CenterY.ToString());
            m_INIfile.WriteValue("BASE", "Width", m_SearchRegion_Base.SideXLength.ToString());
            m_INIfile.WriteValue("BASE", "Height", m_SearchRegion_Base.SideYLength.ToString());
            m_INIfile.WriteValue("BASE", "LimitHigh", m_fLimitHigh.ToString());
            m_INIfile.WriteValue("BASE", "LimitLow", m_fLimitLow.ToString());
            m_INIfile.WriteValue("BASE", "Fixed", m_bFixedBase.ToString());

            // 2022.04.18
            // kgd add
            // base value를 배열로 만들어 개별 관리
            // ==============================================================================
            for (int n = 0; n < 20; n++)
            {
                m_INIfile.WriteValue("BASE", "Value_" + n, m_fBase[n].ToString());
            }

            //m_INIfile.WriteValue("BASE", "Value", m_fBase.ToString());
            // ==============================================================================

            // 폭 검사 사용
            m_INIfile.WriteValue("THICKNESS", "UseThickness", m_bUseThickness.ToString());

            // 폭 검사 Region Width
            m_INIfile.WriteValue("THICKNESS", "RegionWidth", m_nCaliperRegionWidth.ToString());

            // 폭 검사 Region Height
            m_INIfile.WriteValue("THICKNESS", "RegionHeight", m_nCaliperRegionHeight.ToString());

            // 폭 검사 Min Thick
            m_INIfile.WriteValue("THICKNESS", "MinThick", m_nMinThick.ToString());

            // 폭 검사 Max Thick
            m_INIfile.WriteValue("THICKNESS", "MaxThick", m_nMaxThick.ToString());

            // 폭 검사 Ng Count
            m_INIfile.WriteValue("THICKNESS", "NgCount", m_nNgCount_Thick.ToString());

            //Caliper
            m_INIfile.WriteValue("CALIPER", "Threshold", m_nCaliper_Threshold.ToString());
            m_INIfile.WriteValue("CALIPER", "Polarity", Convert.ToString((int)m_nCaliper_Polarity));
            m_INIfile.WriteValue("CALIPER", "FilterSize", m_nCaliper_FilterSize.ToString());
            m_INIfile.WriteValue("CALIPER", "Mode", m_nCaliper_Mode.ToString());


            m_INIfile.WriteValue("CAL_LINE", "sx", Cal_line.StartX.ToString());
            m_INIfile.WriteValue("CAL_LINE", "sy", Cal_line.StartY.ToString());
            m_INIfile.WriteValue("CAL_LINE", "ex", Cal_line.EndX.ToString());
            m_INIfile.WriteValue("CAL_LINE", "ey", Cal_line.EndY.ToString());

            m_INIfile.WriteValue("CAL_PEAK", "MaxPointCount", m_nMaxPointCount.ToString());
            m_INIfile.WriteValue("CAL_PEAK", "MinPointCount", m_nMinPointCount.ToString());
            m_INIfile.WriteValue("CAL_PEAK", "ActualSize", m_nActualSize.ToString());
            m_INIfile.WriteValue("CAL_PEAK", "WidthActualSize", m_nWidthActualSize.ToString());
    

            return true;

        }






        public void AddLine(CogLineSegment line)
        {
            if (line == null)
            {
                return;
            }

            line.GraphicDOFEnable = CogLineSegmentDOFConstants.All;
            line.Interactive = true;
            line.Selected = true;

            m_LineList.Add(line);
        }

        public void AddLine(double sx, double sy, double ex, double ey)
        {
            if (sx == 0 && sy == 0 && ex == 0 && ey == 0)
            {
                return;
            }

            CogLineSegment new_line = new CogLineSegment();

            new_line.StartX = sx;
            new_line.StartY = sy;
            new_line.EndX = ex;
            new_line.EndY = ey;

            new_line.GraphicDOFEnable = CogLineSegmentDOFConstants.All;
            new_line.Interactive = true;
            new_line.Selected = true;

            m_LineList.Add(new_line);
        }

        public CogLineSegment Get_Line(int index)
        {
            IEnumerator ieum = m_LineList.GetEnumerator();

            for (int i = 0; i < m_LineList.Count; i++)
            {
                ieum.MoveNext();

                if (i == index)
                {
                    CogLineSegment obj = (CogLineSegment)ieum.Current;
                    return obj;
                }
            }

            return null;
        }


        public void InsertLine(int index, CogLineSegment line)
        {
            if (index < 0 || index >= m_LineList.Count)
            {
                return;
            }

            if (line == null)
            {
                return;
            }

            m_LineList.Insert(index, line);
        }

        public void Remove_Line(int index)
        {
            m_LineList.RemoveAt(index);
        }

        public int Get_LineCount()
        {
            return m_LineList.Count;
        }

        public void AddAreaDataList()
        {
            m_nMinMaxArea.Add(new Area() { m_nMinArea = 1000, m_nMaxArea = 3000, m_nblobCount = 2 });
            m_nPeakRegion.Add(new PeakSize() { m_bHeightUse = true, m_nPeakRegionWidth = 5, m_nPeakRegionHeight = 50, m_nMaxPeakLimit = 3000, m_nMinPeakLimit = 3000 , m_nWidth_PixelFilter = 2, m_nWidth_Threshold_L = 600, m_nWidth_Threshold_R = 600, m_bWidthtUse = true , m_nWidth_Min = 6.5, m_nWidth_Max = 20, m_nWidth_NgCount = 2 });
        
        }




        // =============================한점을 회전이동 시키는 함수===============================
        private PointF Rotate_Point(PointF orgin, PointF pos, double angle)
        {
            PointF move_point = new PointF();
            double dx, dy;

            dx = orgin.X - pos.X;
            dy = orgin.Y - pos.Y;

            move_point.X = (float)((dx * Math.Cos(angle)) - ((dy) * Math.Sin(angle)));
            move_point.Y = (float)((dx * Math.Sin(angle)) + ((dy) * Math.Cos(angle)));

            move_point.X = orgin.X - move_point.X;
            move_point.Y = orgin.Y - move_point.Y;

            return move_point;
        }

        public bool Get_Thickness(ICogImage cogImage, CogDisplay display = null)
        {
            if (m_bUseThickness == false)
            {
                return true;
            }

            string strData = "";
            bool bResult = true;

            CogGraphicLabel label = new CogGraphicLabel();
            label.Font = new Font("Arial", 9, FontStyle.Bold);
            label.BackgroundColor = CogColorConstants.Black;
            label.Alignment = CogGraphicLabelAlignmentConstants.TopLeft;
            label.BackgroundColor = CogColorConstants.Black;

            ResultLabel.Color = CogColorConstants.Green;

            m_strOutputString_Result = "";

            // setup창에서 Run 할때만 동작 시키려고
            int nTag = 0;

            if (display != null)
            {
                nTag = Convert.ToInt32(display.Tag);
            }

            int nRegionCount = 0;
            double fWidth = 0;

            for (int nLine = 0; nLine < m_nTotalLine; nLine++)
            {
                CogLineSegment line = Get_Line(nLine);

                if (line.Length < m_nCaliperRegionWidth)
                {
                    // 라인의 길이가 검사폭보다 작으면 -> 라인 길이만큼만 검사.
                    fWidth = line.Length;

                    nRegionCount = 1;
                }
                else
                {
                    nRegionCount = (int)Math.Truncate(line.Length / m_nCaliperRegionWidth);
                    double fRest = line.Length % m_nCaliperRegionWidth;

                    if (fRest == 0)
                    {
                        fWidth = m_nCaliperRegionWidth;
                    }
                    else
                    {
                        fWidth = m_nCaliperRegionWidth + (fRest / nRegionCount);
                    }
                }


                PointF[] ResultPos = new PointF[2];

                for (int i = 0; i < nRegionCount; i++)
                {
                    PointF pos = new PointF();
                    pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                    pos.Y = (float)(line.StartY - (m_nCaliperRegionHeight / 4)) + 0;
                    //pos.Y = (float)(line.StartY);

                    PointF origin = new PointF();
                    origin.X = (float)(line.StartX);
                    origin.Y = (float)(line.StartY);

                    PointF rotated_pos = new PointF();
                    rotated_pos = Rotate_Point(origin, pos, line.Rotation);

                    m_CaliperTool[0].m_nMode = m_nCaliper_Mode;
                    m_CaliperTool[0].m_RegionRect.CenterX = rotated_pos.X;
                    m_CaliperTool[0].m_RegionRect.CenterY = rotated_pos.Y;
                    m_CaliperTool[0].m_RegionRect.SideXLength = m_nCaliperRegionHeight / 2;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_CaliperTool[0].m_RegionRect.SideYLength = fWidth;            // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_CaliperTool[0].m_RegionRect.Rotation = line.Rotation + (Math.PI / 2); // + Math.PI;   
                    m_CaliperTool[0].m_RegionRect.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
                    m_CaliperTool[0].m_RegionRect.XDirectionAdornment = CogRectangleAffineDirectionAdornmentConstants.Arrow;

                    //m_CaliperTool.m_RegionRect.Color = CogColorConstants.Yellow;
                    //display.StaticGraphics.Add(m_CaliperTool.m_RegionRect, "");

                    m_CaliperTool[0].m_nThreshold = m_nCaliper_Threshold;
                    m_CaliperTool[0].m_nPolarity = m_nCaliper_Polarity;
                    m_CaliperTool[0].m_nFilterSize = m_nCaliper_FilterSize;

                    if (m_bDisplay == true)
                    {
                        m_CaliperTool[0].Run(cogImage, display);
                    }
                    else
                    {
                        m_CaliperTool[0].Run(cogImage, null);
                    }
                    ResultPos[0] = m_CaliperTool[0].m_ptResult;



                    // 180도 회전 (탐색방향 : 아래 -> 위 )
                    pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                    pos.Y = (float)(line.StartY + (m_nCaliperRegionHeight / 4)) - 0;
                    //pos.Y = (float)(line.StartY);

                    PointF rotated_pos1 = new PointF();

                    rotated_pos1 = Rotate_Point(origin, pos, line.Rotation);

                    m_CaliperTool[1].m_nMode = m_nCaliper_Mode;
                    m_CaliperTool[1].m_RegionRect.CenterX = rotated_pos1.X;
                    m_CaliperTool[1].m_RegionRect.CenterY = rotated_pos1.Y;
                    m_CaliperTool[1].m_RegionRect.SideXLength = m_nCaliperRegionHeight / 2;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_CaliperTool[1].m_RegionRect.SideYLength = fWidth;            // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_CaliperTool[1].m_RegionRect.Rotation = line.Rotation + (Math.PI / 2) + Math.PI;
                    m_CaliperTool[1].m_RegionRect.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
                    m_CaliperTool[1].m_RegionRect.XDirectionAdornment = CogRectangleAffineDirectionAdornmentConstants.Arrow;

                    m_CaliperTool[1].m_nThreshold = m_nCaliper_Threshold;
                    m_CaliperTool[1].m_nPolarity = m_nCaliper_Polarity;
                    m_CaliperTool[1].m_nFilterSize = m_nCaliper_FilterSize;

                    if (m_bDisplay == true)
                    {
                        m_CaliperTool[1].Run(cogImage, display);
                    }
                    else
                    {
                        m_CaliperTool[1].Run(cogImage, null);
                    }

                    ResultPos[1] = m_CaliperTool[1].m_ptResult;

                    double fThick = Math.Sqrt(Math.Pow(ResultPos[0].X - ResultPos[1].X, 2) + Math.Pow(ResultPos[0].Y - ResultPos[1].Y, 2));

                    fThick = fThick * m_fCalibration;

                    if (fThick < m_nMinThick || fThick > m_nMaxThick)
                    {
                        if (display != null)
                        {
                            m_CaliperTool[0].m_RegionRect.LineWidthInScreenPixels = 2;
                            m_CaliperTool[0].m_RegionRect.Color = CogColorConstants.Red;
                            display.StaticGraphics.Add(m_CaliperTool[0].m_RegionRect, "");

                            m_CaliperTool[1].m_RegionRect.LineWidthInScreenPixels = 2;
                            m_CaliperTool[1].m_RegionRect.Color = CogColorConstants.Red;
                            display.StaticGraphics.Add(m_CaliperTool[1].m_RegionRect, "");


                            //2024.01.22  long ========================================
                            //if (m_bDisplay == true)
                            //{
                            //    label.X = (m_CaliperTool[0].m_RegionRect.CenterX + m_CaliperTool[1].m_RegionRect.CenterX) / 2;
                            //    label.Y = (m_CaliperTool[0].m_RegionRect.CenterY + m_CaliperTool[1].m_RegionRect.CenterY) / 2;
                            //    label.Color = CogColorConstants.Red;
                            //    label.BackgroundColor = CogColorConstants.None;
                            //    label.Text = "W=" + string.Format("{0:0.0}", fThick); // + "(mm)";
                            //    label.Alignment = CogGraphicLabelAlignmentConstants.BaselineCenter;

                            //    display.StaticGraphics.Add(label, null);
                            //}
                            if (CGlobal.m_SettingFormRun == true || CGlobal.m_SettingFormWidthCalibration == true)
                            {
                                label.X = (m_CaliperTool[0].m_RegionRect.CenterX + m_CaliperTool[1].m_RegionRect.CenterX) / 2;
                                label.Y = (m_CaliperTool[0].m_RegionRect.CenterY + m_CaliperTool[1].m_RegionRect.CenterY) / 2;
                                label.Color = CogColorConstants.Red;
                                label.BackgroundColor = CogColorConstants.None;
                                label.Text = "W=" + string.Format("{0:0.0}", fThick); // + "(mm)";
                                label.Alignment = CogGraphicLabelAlignmentConstants.BaselineCenter;

                                display.StaticGraphics.Add(label, null);
                            }
                            //2024.01.22  long ========================================

                        }

                        bResult = false;
                    }
                    else
                    {
                        //2024.01.22  long ========================================
                        //if (display != null && m_bDisplay == true)
                        //{
                        //    label.X = (m_CaliperTool[0].m_RegionRect.CenterX + m_CaliperTool[1].m_RegionRect.CenterX) / 2;
                        //    label.Y = (m_CaliperTool[0].m_RegionRect.CenterY + m_CaliperTool[1].m_RegionRect.CenterY) / 2;
                        //    label.Color = CogColorConstants.Green;
                        //    label.BackgroundColor = CogColorConstants.None;
                        //    label.Text = "W=" + string.Format("{0:0.0}", fThick); // + "(mm)";
                        //    label.Alignment = CogGraphicLabelAlignmentConstants.BaselineCenter;

                        //    display.StaticGraphics.Add(label, null);
                        //}

                        if (CGlobal.m_SettingFormRun == true || CGlobal.m_SettingFormWidthCalibration == true)
                        {
                            label.X = (m_CaliperTool[0].m_RegionRect.CenterX + m_CaliperTool[1].m_RegionRect.CenterX) / 2;
                            label.Y = (m_CaliperTool[0].m_RegionRect.CenterY + m_CaliperTool[1].m_RegionRect.CenterY) / 2;
                            label.Color = CogColorConstants.Green;
                            label.BackgroundColor = CogColorConstants.None;
                            label.Text = "W=" + string.Format("{0:0.0}", fThick); // + "(mm)";
                            label.Alignment = CogGraphicLabelAlignmentConstants.BaselineCenter;

                            display.StaticGraphics.Add(label, null);
                        }
                        //2024.01.22  long ========================================


                    }


                }

            }

            return bResult;
        }


        public bool Find_CalPeak(ICogImage cogImage, CogDisplay display = null)
        {
            double PixelSize;
            double SumPixelResolution;
            double[] SingPixelData;
            CalibrationCheck = true;
            CogGraphicLabel label = new CogGraphicLabel();
            label.Font = new Font("Arial", 9, FontStyle.Bold);
            label.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;
            m_nSinglePixelResolution.Clear();

            m_nSinglePixelResolutionCount = new int[m_nTotalLine];

            for (int nLine = 0; nLine < m_nTotalLine; nLine++)
            {
                CogLineSegment line = Get_Line(nLine);

                int nRegionCount = 0;
                double fWidth = 0;
                PixelSize = 0;
                SumPixelResolution = 0;
                if (line.Length < m_nPeakRegion[nLine].m_nPeakRegionWidth)
                {
                    // 라인의 길이가 검사폭보다 작으면 -> 라인 길이만큼만 검사.
                    fWidth = line.Length;

                    nRegionCount = 1;
                }
                else
                {
                    nRegionCount = (int)Math.Truncate(line.Length / m_nPeakRegion[nLine].m_nPeakRegionWidth);
                    double fRest = line.Length % m_nPeakRegion[nLine].m_nPeakRegionWidth;

                    if (fRest == 0)
                    {
                        fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth;
                    }
                    else
                    {
                        fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth + (fRest / nRegionCount);
                    }
                }

                SingPixelData = new double[nRegionCount];
                for (int i = 0; i < nRegionCount; i++)
                {
                    //m_SearchRegion_Peak.CenterX = (line.StartX + (fWidth * i) + (fWidth / 2));
                    //m_SearchRegion_Peak.CenterY = (line.StartY - (m_nPeakRegionHeight / 2)) + 0;
                    //m_SearchRegion_Peak.SideXLength = fWidth;
                    //m_SearchRegion_Peak.SideYLength = m_nPeakRegionHeight;

                    PointF pos = new PointF();
                    pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                    pos.Y = (float)(line.StartY);  // - (m_nPeakRegionHeight / 2)) + 0;
                                                   //pos.Y = (float)(line.StartY);

                    PointF origin = new PointF();
                    origin.X = (float)(line.StartX);
                    origin.Y = (float)(line.StartY);

                    PointF rotated_pos = new PointF();
                    rotated_pos = Rotate_Point(origin, pos, line.Rotation);

                    m_SearchRegion_Peak.CenterX = rotated_pos.X;
                    m_SearchRegion_Peak.CenterY = rotated_pos.Y;
                    m_SearchRegion_Peak.SideXLength = m_nPeakRegion[nLine].m_nPeakRegionHeight;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_SearchRegion_Peak.SideYLength = fWidth;                   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_SearchRegion_Peak.Rotation = line.Rotation + (Math.PI / 2) + Math.PI;   // (Math.PI/2);
                    m_SearchRegion_Peak.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;

                    PixelSize = m_nActualSize / Get_CalPeakValue(cogImage, m_SearchRegion_Peak, nLine);
                    SingPixelData[i] = PixelSize;
                    SumPixelResolution = SumPixelResolution + PixelSize;

                }
                m_nSinglePixelResolution.Add(new PixeData() { m_nSingleData = SingPixelData });
                m_nSinglePixelResolutionCount[nLine] = nRegionCount;
                m_nAvgPixelResolution[nLine] = SumPixelResolution / nRegionCount;
            }

            return true;
        }

        public bool Find_Peak_Display(ICogImage cogImage, int iLine, int index,  CogDisplay display = null)
        {
            int nNgCount = 0;
            int nWidthNgCount = 0;
            double SavePixelData = 0;
            //double fBase = Get_BaseValue(cogImage);
            double fPeak;
            double fPeakWidth;
            bool bHJudgment = true;
            bool bWJudgment = true;
            bool bHeight = true;
            CogGraphicLabel label = new CogGraphicLabel();
            CogGraphicLabel WidthLabel = new CogGraphicLabel();

            label.Font = new Font("Arial", 9, FontStyle.Bold);
            label.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;
            WidthLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            WidthLabel.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;


            m_WidhtStartPosX.Clear();
            m_WidthStartPosY.Clear();
            m_WidthEndPosX.Clear();
            m_WidthEndPosY.Clear();
            //label.BackgroundColor = CogColorConstants.Black;
            //label.BackgroundColor = CogColorConstants.Black;
            try
            {
                if (display != null)
                {
                    display.StaticGraphics.Clear();
                }

                for (int nLine = iLine; nLine < iLine + 1; nLine++)
                {
                    CogLineSegment line = Get_Line(nLine);

                    int nRegionCount = 0;
                    double fWidth = 0;

                    if (line.Length < m_nPeakRegion[nLine].m_nPeakRegionWidth)
                    {
                        // 라인의 길이가 검사폭보다 작으면 -> 라인 길이만큼만 검사.
                        fWidth = line.Length;

                        nRegionCount = 1;
                    }
                    else
                    {
                        nRegionCount = (int)Math.Truncate(line.Length / m_nPeakRegion[nLine].m_nPeakRegionWidth);
                        double fRest = line.Length % m_nPeakRegion[nLine].m_nPeakRegionWidth;

                        if (fRest == 0)
                        {
                            fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth;
                        }
                        else
                        {
                            fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth + (fRest / nRegionCount);
                        }
                    }
                    m_nBaseMinDataAvg.Add(0);


                    m_nBaseMinData = 0;


                    for (int i = index; i < index + 1; i++)
                    {
                        PointF pos = new PointF();
                        pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                        pos.Y = (float)(line.StartY);  // - (m_nPeakRegionHeight / 2)) + 0;
                                                       //pos.Y = (float)(line.StartY);

                        PointF origin = new PointF();
                        origin.X = (float)(line.StartX);
                        origin.Y = (float)(line.StartY);

                        PointF rotated_pos = new PointF();
                        rotated_pos = Rotate_Point(origin, pos, line.Rotation);

                        m_SearchRegion_Peak.CenterX = rotated_pos.X;
                        m_SearchRegion_Peak.CenterY = rotated_pos.Y;
                        m_SearchRegion_Peak.SideXLength = m_nPeakRegion[nLine].m_nPeakRegionHeight;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                        m_SearchRegion_Peak.SideYLength = fWidth;                   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                        m_SearchRegion_Peak.Rotation = line.Rotation + (Math.PI / 2) + Math.PI;   // (Math.PI/2);
                        m_SearchRegion_Peak.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;

                        result resultData = new result();
                        resultData = Get_PeakWidthValue(cogImage, m_SearchRegion_Peak, nLine, display, bHeight);

                        //fPeakWidth = Get_PeakWidthValue(cogImage, m_SearchRegion_Peak, nLine, display);

                        OriginalDateDisplay(cogImage, m_SearchRegion_Peak, nLine, display);
                        double fDist = 0;
                        double fWidthDist = 0;

                        fDist = resultData.height * 0.0008;
                        fWidthDist = resultData.width * 0.05; //20240120 0.1은 RawImage X축 분해능...
                        fWidthDist = Math.Round(fWidthDist, 2);
                        if ((fDist > m_nMinPeak) && (fDist < m_nMaxPeak))
                        {
                            bHJudgment = true;
                            label.Color = CogColorConstants.Green;
                            label.X = 100;
                            label.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        }
                        else
                        {
                            bHJudgment = false;
                            label.Color = CogColorConstants.Red;

                            nNgCount++;
                            if (nNgCount > m_nNgCount_Peak)
                            {
                                label.X = 100;
                                label.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            }
                            else
                            {
                                label.Color = CogColorConstants.Green;
                                label.X = 50;
                                label.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            }
                        }
                        //if ((fWidthDist > m_nMinWidthPeak) && (fWidthDist < m_nMaxWidthPeak)) //주석 //2024.01.21  long ========================================
                        if ((fWidthDist >= m_nPeakRegion[nLine].m_nWidth_Min) && (fWidthDist < m_nPeakRegion[nLine].m_nWidth_Max)) //2024.01.21  long ========================================
                        {
                            bWJudgment = true;
                            WidthLabel.Color = CogColorConstants.Green;
                            WidthLabel.X = 270;
                            WidthLabel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        }
                        else
                        {
                            bWJudgment = false;
                            WidthLabel.Color = CogColorConstants.Red;
                            nWidthNgCount++;

                            //if (nWidthNgCount > m_nWidthNGCount_Peak) //주석 //2024.01.21  long ========================================
                            if (nWidthNgCount > m_nPeakRegion[nLine].m_nWidth_NgCount)  //2024.01.21  long ========================================
                            {
                                WidthLabel.X = 270;
                                WidthLabel.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            }
                            else
                            {
                                WidthLabel.Color = CogColorConstants.Green;
                                WidthLabel.X = 270;
                                WidthLabel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            }
                        }

                        if (CGlobal.m_SettingFormRun == true || CGlobal.m_SettingFormWidthCalibration == true)
                        {
                            label.Y = 100;
                            label.Text = "H=" + fDist.ToString("0.00"); // + "(mm)";

                            WidthLabel.Y = 100;
                            WidthLabel.Text = "W=" + fWidthDist.ToString("0.00");

                            display.StaticGraphics.Add(label, null);
                            display.StaticGraphics.Add(WidthLabel, null); // 폭 추가 
                            //display.StaticGraphics.Add(m_SearchRegion_Peak, null);
                        }

                        if (!bWJudgment)
                        {
                            WidthLabel.Color = CogColorConstants.Red;
                            WidthLabel.Y = m_SearchRegion_Peak.CornerOriginY;
                            WidthLabel.Text = "W=" + fWidthDist.ToString("0.00");

                            display.StaticGraphics.Add(WidthLabel, null);
                        }
                        if (!bHJudgment)
                        {
                            label.Color = CogColorConstants.Red;
                            label.Y = m_SearchRegion_Peak.CenterY;
                            label.Text = "H=" + fDist.ToString("0.00");

                            display.StaticGraphics.Add(label, null);
                        }

                    }
                    m_nBaseMinDataAvg[nLine] = m_nBaseMinData / nRegionCount;
                }



                if (nWidthNgCount > m_nNgCount_Peak) //m_nWidthNGCount_Peak
                    return false;

                if (nNgCount > m_nNgCount_Peak)
                    return false;

                //if (nNgCount > m_nNgCount_Peak)
                //{
                //    if (nWidthNgCount > m_nWidthNGCount_Peak)
                //        return false;
                //}

                return true;
            }
            catch
            {
                return false;
            }
        }

        


        public bool Find_Peak(ICogImage cogImage, CogDisplay display = null)
        {
            int nNgCount = 0;
            int nWidthNgCount = 0;

            bool nNgTotalCheck = true ;
            bool nWidthTotalNgCheck = true;
            double SavePixelData = 0;
            //double fBase = Get_BaseValue(cogImage);
            double fPeak;
            double fPeakWidth;
            bool bHJudgment = true;
            bool bWJudgment = true;
            bool bHeight = true;

            string DataLog = "";

            CogGraphicLabel label = new CogGraphicLabel();
            CogGraphicLabel WidthLabel = new CogGraphicLabel();

            label.Font = new Font("Arial", 9, FontStyle.Bold);
            label.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;
            WidthLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            WidthLabel.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;

            List<double> ResultHeightDataValue = new List<double>();
            List<double> ResultWidthDataValue = new List<double>();


            CogGraphicLabel WidthDataLabel = new CogGraphicLabel();


            CogGraphicLabel HeightDataLabel = new CogGraphicLabel();


            int MaxWidthValueIndex;
            int MinWidthValueIndex;

            int MaxHeightValueIndex;
            int MinHeightValueIndex;



            m_WidhtStartPosX.Clear();
            m_WidthStartPosY.Clear();
            m_WidthEndPosX.Clear();
            m_WidthEndPosY.Clear();
            //label.BackgroundColor = CogColorConstants.Black;
            //label.BackgroundColor = CogColorConstants.Black;
            try
            {
                if (display != null)
                {
                    display.StaticGraphics.Clear();
                }

                m_OriginData.Clear();
                for (int nLine = 0; nLine < m_nTotalLine; nLine++)
                {
                    CogLineSegment line = Get_Line(nLine);

                    int nRegionCount = 0;
                    double fWidth = 0;

                    if (line.Length < m_nPeakRegion[nLine].m_nPeakRegionWidth)
                    {
                        // 라인의 길이가 검사폭보다 작으면 -> 라인 길이만큼만 검사.
                        fWidth = line.Length;

                        nRegionCount = 1;
                    }
                    else
                    {
                        nRegionCount = (int)Math.Truncate(line.Length / m_nPeakRegion[nLine].m_nPeakRegionWidth);
                        double fRest = line.Length % m_nPeakRegion[nLine].m_nPeakRegionWidth;

                        if (fRest == 0)
                        {
                            fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth;
                        }
                        else
                        {
                            fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth + (fRest / nRegionCount);
                        }
                    }
                    m_nBaseMinDataAvg.Add(0);


                    m_nBaseMinData = 0;
                    ResultHeightDataValue.Clear();

                    ResultWidthDataValue.Clear();
                    for (int i = 0; i < nRegionCount; i++)
                    {
                        m_OriginData.Add(new dateResult { nLine = nLine, nRegionNum = i });


                        PointF pos = new PointF();
                        pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                        pos.Y = (float)(line.StartY);  // - (m_nPeakRegionHeight / 2)) + 0;
                                                       //pos.Y = (float)(line.StartY);

                        PointF origin = new PointF();
                        origin.X = (float)(line.StartX);
                        origin.Y = (float)(line.StartY);

                        PointF rotated_pos = new PointF();
                        rotated_pos = Rotate_Point(origin, pos, line.Rotation);

                        m_SearchRegion_Peak.CenterX = rotated_pos.X;
                        m_SearchRegion_Peak.CenterY = rotated_pos.Y;
                        m_SearchRegion_Peak.SideXLength = m_nPeakRegion[nLine].m_nPeakRegionHeight;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                        m_SearchRegion_Peak.SideYLength = fWidth;                   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                        m_SearchRegion_Peak.Rotation = line.Rotation + (Math.PI / 2) + Math.PI;   // (Math.PI/2);
                        m_SearchRegion_Peak.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;

                        result resultData = new result();
                        resultData = Get_PeakWidthValue(cogImage, m_SearchRegion_Peak, nLine, display, bHeight);

                        //fPeakWidth = Get_PeakWidthValue(cogImage, m_SearchRegion_Peak, nLine, display);

                        //OriginalDateDisplay(cogImage, m_SearchRegion_Peak, nLine, display);
                        double fDist = 0;
                        double fWidthDist = 0;

                        fDist = resultData.height * 0.0008;
                        fDist = Math.Round(fDist, 2);
                        ResultHeightDataValue.Add(fDist);
                        fWidthDist = resultData.width * 0.05; //20240120 0.1은 RawImage X축 분해능...
                        fWidthDist = Math.Round(fWidthDist, 2);
                        ResultWidthDataValue.Add(fWidthDist);

                        if ((fDist > m_nMinPeak) && (fDist < m_nMaxPeak))
                        {
                            bHJudgment = true;
                            label.Color = CogColorConstants.Green;
                            label.X = 50;
                            label.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            nNgCount = 0;
                        }
                        else
                        {
                            bHJudgment = false;
                            label.Color = CogColorConstants.Red;
                            
                            nNgCount++;

                            if (nNgCount > m_nNgCount_Peak)
                            {
                                nNgTotalCheck = false;
                                label.X = 100;
                                label.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                                label.Color = CogColorConstants.Red;
                                label.Y = m_SearchRegion_Peak.CenterY;
                                label.Text = "H=" + fDist.ToString("0.00");
                                if (m_nPeakRegion[nLine].m_bHeightUse)
                                {
                                    display.StaticGraphics.Add(label, null);
                                }
                                
                            }
                            else
                            {
  
                                //label.Color = CogColorConstants.Green;
                                //label.X = 50;
                                //label.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            }
                        }

                        if ((fWidthDist >= m_nPeakRegion[nLine].m_nWidth_Min) && (fWidthDist < m_nPeakRegion[nLine].m_nWidth_Max)) 
                        {
                            bWJudgment = true;
                            WidthLabel.Color = CogColorConstants.Green;
                            WidthLabel.X = 200;
                            WidthLabel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            nWidthNgCount = 0;
                        }
                        else
                        {
                            bWJudgment = false;
                            WidthLabel.Color = CogColorConstants.Red;
                            nWidthNgCount++;

                            //if (nNgCount > m_nNgCount_Peak)  
                            //{
                                nWidthTotalNgCheck = false;
                                WidthLabel.X = 250;
                                WidthLabel.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                                WidthLabel.Color = CogColorConstants.Red;
                                WidthLabel.Y = m_SearchRegion_Peak.CornerOriginY;
                                WidthLabel.Text = "W=" + fWidthDist.ToString("0.00");

                                if (m_nPeakRegion[nLine].m_bWidthtUse)
                                {
                                    display.StaticGraphics.Add(WidthLabel, null);
                                }
                                
                            //}
                            //else
                            //{
                            //    //WidthLabel.Color = CogColorConstants.Green;
                            //    //WidthLabel.X = 200;
                            //    //WidthLabel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            //}
                        }

             
      
                    }
                    m_nBaseMinDataAvg[nLine] = m_nBaseMinData / nRegionCount;

                    if (!m_nPeakRegion[nLine].m_bHeightUse)
                    {
                        nNgTotalCheck = true;
                    }

                    if(!m_nPeakRegion[nLine].m_bWidthtUse)
                    {
                        nWidthTotalNgCheck = true;
                    }

                    if(display.Name == "cogDisplay_Setup")
                    {

                        HeightDataLabel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                        HeightDataLabel.Color = CogColorConstants.Orange;
                        HeightDataLabel.X = line.MidpointX - 100;
                        HeightDataLabel.Y = line.MidpointY;
   
                        HeightDataLabel.Text = "Line Index = " + nLine + " H Max= " + ResultHeightDataValue.Max() + " H Min= " + ResultHeightDataValue.Min() + " H Avg= " + Math.Round(ResultHeightDataValue.Average(), 2);

                        display.StaticGraphics.Add(HeightDataLabel, null);

                        WidthDataLabel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                        WidthDataLabel.Color = CogColorConstants.Orange;
                        WidthDataLabel.X = line.MidpointX - 100;
                        WidthDataLabel.Y = line.MidpointY + 20;
                        WidthDataLabel.Text = "Line Index = " + nLine + " W Max= " + ResultWidthDataValue.Max() + " W Min= " + ResultWidthDataValue.Min() + " W Avg= " + Math.Round(ResultWidthDataValue.Average(),2);

                        display.StaticGraphics.Add(WidthDataLabel, null);

                        DataLog = DataLog + (nLine + 1) + "," + ResultHeightDataValue.Max() + "," + ResultHeightDataValue.Min() + "," + Math.Round(ResultHeightDataValue.Average(),2) + "," + ResultWidthDataValue.Max() + "," + ResultWidthDataValue.Min() + "," + Math.Round(ResultWidthDataValue.Average(),2) + ",";
                    }

                }
                DataCvsSave(DataLog);


                if (!nWidthTotalNgCheck) //m_nWidthNGCount_Peak
                    return false;

                if (!nNgTotalCheck)
                    return false;

                //if (nNgCount > m_nNgCount_Peak)
                //{
                //    if (nWidthNgCount > m_nWidthNGCount_Peak)
                //        return false;
                //}

                return true;
            }
            catch
            {
                return false;
            }

        }

        public void DataCvsSave(string pstr_LogString)
        {
            string lstr_tempLoggingTime = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");

            string lstr_LogDirPath = "D:\\" + "favis_Datalog";
            string lstr_LogDateDirPath = lstr_LogDirPath + "\\" + DateTime.Today.ToString("yyyy-MM-dd");

            string lstr_DataLogFilePath = lstr_LogDateDirPath + "\\Data_Log_" + Program.MainForm.m_frmSetup.m_SelectedModelName + "_Step" + (Program.MainForm.m_frmSetup.m_SelectedInspectindex) + "_" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";

            string SendLog = pstr_LogString;

            string temp;

            try
            {
                DirectoryInfo di = new DirectoryInfo(lstr_LogDirPath);
                if (di.Exists != true) Directory.CreateDirectory(lstr_LogDirPath);

                di = new DirectoryInfo(lstr_LogDateDirPath);
                if (di.Exists != true) Directory.CreateDirectory(lstr_LogDateDirPath);



                FileInfo lo_FileInfo = new FileInfo(lstr_DataLogFilePath);

                FileStream fs = new FileStream(lstr_DataLogFilePath, FileMode.Append, FileAccess.Write, FileShare.Write);

                if (lo_FileInfo.Exists != true)
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        temp = string.Format("[{0}] , {1}", lstr_tempLoggingTime, SendLog);
                        sw.WriteLine(temp);
                        sw.Flush();
                        sw.Close();
                    }
                }
                else
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        temp = string.Format("[{0}] , {1}", lstr_tempLoggingTime, SendLog);
                        sw.WriteLine(temp);
                        sw.Flush();
                        sw.Close();

                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }

        }


        public double Get_PeakValue(ICogImage cogImage, ICogRegion region, int RegionCount)
        {
            try
            {
                CogCopyRegionTool CopyRegion = new CogCopyRegionTool();

                CopyRegion.InputImage = (CogImage16Grey)cogImage;
                CopyRegion.Region = region;
                CopyRegion.Run();
                ICogImage out_image = CopyRegion.OutputImage;

                if (out_image == null)
                {
                    return 0.0;
                }

                CogHistogramTool HistTool = new CogHistogramTool();
                HistTool.Region = region;
                HistTool.InputImage = out_image;
                HistTool.Run();

                //Get_PiexlModdataValue(out_image, region, HistTool.Result.Mode, HistTool.Result.Median, RegionCount);

                return Get_PiexldataValue(out_image, region, HistTool.Result.Maximum, HistTool.Result.Median, RegionCount);
            }
            catch
            {

            }

            return 0.0;
        }

        public void OriginalDateDisplay(ICogImage cogImage, CogRectangleAffine region, int RegionCount, CogDisplay display = null)
        {
            CogAffineTransformTool affineTransformTool = new CogAffineTransformTool();
            affineTransformTool.InputImage = (CogImage16Grey)cogImage;
            affineTransformTool.Region = new CogRectangleAffine();
            affineTransformTool.Region.SetOriginLengthsRotationSkew(region.CornerOriginX, region.CornerOriginY, region.SideXLength, region.SideYLength, region.Rotation, 0);
            affineTransformTool.RunParams.SamplingMode = CogAffineTransformSamplingModeConstants.BilinearInterpolation; //BilinearAccurate 속도 느릴수 있음, BilinearInterpolation 셋중 제일 빠름, HighPrecision 말 그래도 고퀄로 느릴수도 원본이랑 차이 큼
            affineTransformTool.Run();

            ICogImage ConvertImage = affineTransformTool.OutputImage;

            CogImage16Grey image = (CogImage16Grey)ConvertImage;
            CogPointMarker CogPoint = new CogPointMarker();

            List<double> MaxData = new List<double>();
            List<double> Reverse_MaxData = new List<double>();
            //display.StaticGraphics.Clear();
            for (int x = 0; x < image.Width; x++)
            {
                double pixel = image.GetPixel(x, 0);
                //if (pixel < 10000)
                //    pixel = 0;

                //CogPoint.X = x;
                //CogPoint.Y = pixel;
                //CogPoint.SizeInScreenPixels = 3;
                //CogPoint.Color = CogColorConstants.Red;

                //if (CGlobal.m_SettingFormRun || CGlobal.m_SettingFormWidthCalibration)
                //    display.StaticGraphics.Add(CogPoint, "Marker");

                MaxData.Add(pixel);
            }
            var maxVal = MaxData.Max();
            var minVal = MaxData.Min();
            var gap = maxVal - minVal;
            var cal = 255 / (gap);

            for (int x = 0; x < image.Width; x++)
            {
                double pixel = image.GetPixel(x, 0);
                if (pixel < 10000) pixel = 0;
                var value = (pixel - minVal) * cal;


                CogPoint.X = x * 1;
                CogPoint.Y = 255 - value;
                CogPoint.SizeInScreenPixels = 3;
                CogPoint.Color = CogColorConstants.Red;

                if (CGlobal.m_SettingFormRun || CGlobal.m_SettingFormWidthCalibration)
                    display.StaticGraphics.Add(CogPoint, "Marker");

                //MaxData.Add(pixel);
            }

        }
        public result Get_PeakWidthValue(ICogImage cogImage, CogRectangleAffine region, int RegionCount, CogDisplay display = null, bool bCalibration = false)
        {
            try
            {
                // AffineTransformTool 초기화
                CogAffineTransformTool affineTransformTool = new CogAffineTransformTool();
                affineTransformTool.InputImage = (CogImage16Grey)cogImage;
                affineTransformTool.Region = new CogRectangleAffine();
                affineTransformTool.Region.SetOriginLengthsRotationSkew(region.CornerOriginX, region.CornerOriginY, region.SideXLength, region.SideYLength, region.Rotation, 0);
                affineTransformTool.RunParams.SamplingMode = CogAffineTransformSamplingModeConstants.BilinearInterpolation; //BilinearAccurate 속도 느릴수 있음, BilinearInterpolation 셋중 제일 빠름, HighPrecision 말 그래도 고퀄로 느릴수도 원본이랑 차이 큼
                affineTransformTool.Run();

                ICogImage ConvertImage = affineTransformTool.OutputImage;
                //display.Image = ConvertImage; //주석 필요
                CogHistogramTool HistTool = new CogHistogramTool();
                HistTool.Region = region;
                HistTool.InputImage = ConvertImage;
                HistTool.Run();


                return Get_PiexlModdataValue(ConvertImage, affineTransformTool.Region, HistTool.Result.Mode, HistTool.Result.Median, RegionCount, display, bCalibration);


            }
            catch
            {
                result resultData = new result();
                resultData.width = 0;
                resultData.height = 0;
                return resultData;
            }

            //return 0.0;
        }


        public double Get_CalPeakValue(ICogImage cogImage, ICogRegion region, int RegionCount)
        {

            Object Test2;
            try
            {

                CogCopyRegionTool CopyRegion = new CogCopyRegionTool();

                CopyRegion.InputImage = (CogImage16Grey)cogImage;
                CopyRegion.Region = region;
                CopyRegion.Run();
                ICogImage out_image = CopyRegion.OutputImage;

                if (out_image == null)
                {
                    return 0.0;
                }

                CogHistogramTool HistTool = new CogHistogramTool();
                HistTool.Region = region;
                HistTool.InputImage = out_image;
                HistTool.Run();

                return Get_PiexldataValue(out_image, region, HistTool.Result.Maximum, HistTool.Result.Median, RegionCount);

            }
            catch (Exception ex)
            {

            }

            return 0.0;
        }

        public double Get_BaseValue(ICogImage cogImage)
        {
            try
            {
                CogHistogramTool HistTool = new CogHistogramTool();

                HistTool.Region = m_SearchRegion_Base;

                HistTool.InputImage = cogImage;

                HistTool.Run();

                if (HistTool.Result == null)
                {
                    return -1;
                }


                return HistTool.Result.Mean;
            }
            catch
            {

            }

            return -1;
        }

        public double Get_BaseValue(ICogImage cogImage, ICogRegion region)
        {


            double sum = 0;
            double Avg = 0;
            double nCount = 0;

            try
            {
                CogImage16Grey image = (CogImage16Grey)cogImage;

                CogRectangleAffine new_rect = new CogRectangleAffine(m_SearchRegion_Base);

                new_rect.CenterY = ((CogRectangleAffine)region).CenterY;
                new_rect.SideYLength = ((CogRectangleAffine)region).SideYLength;

                int sx = (int)new_rect.CenterX - (int)(new_rect.SideXLength / 2);
                int sy = (int)new_rect.CenterY - (int)(new_rect.SideYLength / 2);

                for (int x = sx; x < sx + new_rect.SideXLength - 1; x++)
                {
                    for (int y = sy; y < sy + new_rect.SideYLength - 1; y++)
                    {
                        double pixel = image.GetPixel(x, y);


                        if (pixel > m_fLimitLow && pixel < m_fLimitHigh)
                        {
                            sum = sum + pixel;
                            nCount++;
                        }
                    }
                }

                if (nCount == 0)
                {
                    return 0;
                }
                else
                {
                    Avg = sum / nCount;
                }

            }
            catch
            {

            }

            return Avg;
        }


        public double Get_PiexldataValue(ICogImage cogImage, ICogRegion region, double MaxDataValue, double MidDataValue, int RegionCount)
        {

            List<double> MixData = new List<double>();

            List<double> MinData = new List<double>();
            double HightValue = 0;
            MixData.Clear();
            MinData.Clear();
            try
            {
                CogImage16Grey image = (CogImage16Grey)cogImage;


                for (int x = 0; x < image.Width; x++)
                {
                    for (int y = 0; y < image.Height; y++)
                    {
                        double pixel = image.GetPixel(x, y);

                        if (Convert.ToInt32(MaxDataValue) >= pixel && 0 != pixel)
                        {
                            if (m_nPeakRegion[RegionCount].m_nMaxPeakLimit == 0)
                            {
                                MixData.Add(pixel);

                                if (MixData.Count > m_nMaxPointCount)
                                {
                                    MixData.Remove(item: MixData.Min());
                                }
                            }
                            else
                            {
                                if (pixel < MidDataValue + m_nPeakRegion[RegionCount].m_nMaxPeakLimit)
                                {
                                    MixData.Add(pixel);

                                    if (MixData.Count > m_nMaxPointCount)
                                    {
                                        MixData.Remove(item: MixData.Min());
                                    }
                                }
                            }
                        }

                        if (0 < pixel)
                        {
                            if (m_nPeakRegion[RegionCount].m_nMinPeakLimit == 0)
                            {
                                MinData.Add(pixel);
                                if (MinData.Count > m_nMinPointCount)
                                {
                                    MinData.Remove(item: MinData.Max());

                                }
                            }
                            else
                            {
                                if (pixel > MidDataValue - m_nPeakRegion[RegionCount].m_nMinPeakLimit)
                                {
                                    MinData.Add(pixel);
                                    if (MinData.Count > m_nMinPointCount)
                                    {
                                        MinData.Remove(item: MinData.Max());

                                    }
                                }
                            }
                        }


                    }
                }
                m_nBaseMinData = m_nBaseMinData + MinData.Average();
                HightValue = MixData.Average() - MinData.Average();
                return HightValue;

            }
            catch (Exception ex)
            {
                return 0;
            }

            return HightValue;
        }
        public struct result
        {
            public double height;
            public double width;
        }
        public result Get_PiexlModdataValue(ICogImage cogImage, CogRectangleAffine region, double MaxDataValue, double MidDataValue, int RegionCount, CogDisplay display = null, bool bCalibration = false)
        {
            CGlobal.m_SettingFormRun = true;

            CogLineSegment WidthDistanceLine = new CogLineSegment();

            List<double> MaxData = new List<double>();
            List<double> Reverse_MaxData = new List<double>();
            List<double> lstRight = new List<double>();
            List<double> _lstRight = new List<double>();

            double WidthValue = 0;
            double HeightValue = 0;

            //Test 이미지 좌측 서치
            m_dLeftPoint = 0;
            m_dLeftPointX = 0;

            //Test 이미지 우측 서치
            m_dRightPoint = 0;
            m_dRightPointX = 0;

            m_DisPlayLable_X_Left = 0;
            m_DisPlayLable_Y_Left = 0;
            m_DisPlayLable_X_Right = 0;
            m_DisPlayLable_Y_Right = 0;

            try
            {
                CogImage16Grey image = (CogImage16Grey)cogImage;
                CogPointMarker CogPoint = new CogPointMarker();

                for (int x = 0; x < image.Width; x++)
                {
                    double pixel = image.GetPixel(x, image.Height / 2);
                    if (pixel < 5000) pixel = 0;
                    MaxData.Add(pixel);
                }
                Reverse_MaxData = Enumerable.Reverse(MaxData).ToList();


                //20240120 코너에서 좌측 데이터 유실로 "0"값 첫번째가 되는 list를 폭 좌측 데이터로 간주
                int iCornerindex = 0;
                int iSealerPeakIndex = 0;
                double dCorner_Avg = 0;
                double dSealerPeakValue = 0;
                double dSealerPeak_Average = 0;

                #region //Test 20240708 Sealer Peak점인지 확인 

                for (int i = 1; i < Reverse_MaxData.Count; i++)
                {
                    dSealerPeakValue = Reverse_MaxData.Max();
                    iSealerPeakIndex = Reverse_MaxData.IndexOf(dSealerPeakValue); //Test 최상단점 인덱스 X

                    double _dMaxValue = Reverse_MaxData[iSealerPeakIndex] - Reverse_MaxData[iSealerPeakIndex + 1];
                    double dMaxValue = Reverse_MaxData[iSealerPeakIndex] - Reverse_MaxData[iSealerPeakIndex + 5];
                    double dMaxValue_ = Reverse_MaxData[iSealerPeakIndex] - Reverse_MaxData[iSealerPeakIndex - 5];

                    if (dMaxValue_ < 1000) 
                    {
                        //iSealerPeakIndex = Reverse_MaxData.IndexOf(dSealerPeakValue);
                        dSealerPeak_Average = Reverse_MaxData[iSealerPeakIndex];
                        break;
                    }
                    else if (_dMaxValue > 5000 || _dMaxValue == 0 || dMaxValue > 5000 || dMaxValue == 0)
                    {
                        Reverse_MaxData[iSealerPeakIndex] = Reverse_MaxData[iSealerPeakIndex] - Reverse_MaxData[iSealerPeakIndex];
                        continue;
                    }
                    else
                    {
                        //iSealerPeakIndex = Reverse_MaxData.IndexOf(dSealerPeakValue);
                        dSealerPeak_Average = Reverse_MaxData[iSealerPeakIndex];
                        break;
                    }
                }
                #endregion //Test 20240708 Sealer Peak점인지 확인 

                iCornerindex = Reverse_MaxData.FindLastIndex(x => x == 0);

                int PIxelFilter = m_nPeakRegion[RegionCount].m_nWidth_PixelFilter;
                int ithresholdL = m_nPeakRegion[RegionCount].m_nWidth_Threshold_L; //급격한 변화를 판단할 임계값 설정

                for (int i = PIxelFilter; i < MaxData.Count - (PIxelFilter * 2); i++)
                {
                    m_dLeft_1st = 0;
                    m_nLeftX_1st = 0;

                    double diff1 = MaxData[i + PIxelFilter] - MaxData[i - PIxelFilter];

                    if (diff1 > 5000) diff1 = 0;

                    //Test 좌측만 서치(반쪼가리내에서 조건 만족일때...)
                    if (i < MaxData.Count / 1 && diff1 > ithresholdL)
                    {
                        m_dLeft_1st = MaxData[i + PIxelFilter];
                        m_nLeftX_1st = i + PIxelFilter;

                        double originalX = m_nLeftX_1st;
                        double originalY = image.Height / 2;

                        ICogTransform2D cogTransform = image.GetTransform(".", "#");

                        // 월드 좌표로 변환
                        double worldX = 0;
                        double worldY = 0;
                        cogTransform.MapPoint(originalX, originalY, out worldX, out worldY);

                        m_DisPlayLable_X_Left = worldX;
                        m_DisPlayLable_Y_Left = worldY;
                        break;
                    }
                }

                //Test 추가 보정 급상승/급하강이 없을 경우 0값으로 측정
                if (iCornerindex != -1 && iCornerindex > 0)
                {
                    m_dLeft_2st = 0;
                    m_nLeftX_2st = 0;

                    m_dLeft_2st = MaxData[MaxData.Count - iCornerindex]; //Test "0"
                    m_nLeftX_2st = MaxData.Count - iCornerindex;

                    if (m_nLeftX_1st > m_nLeftX_2st)
                    {
                        if (m_nLeftX_2st > 0)
                        {
                            m_dLeftPoint = m_dLeft_2st;
                            m_DisPlayLable_X_Left = m_nLeftX_2st;
                        }
                        else
                        {
                            m_dLeftPoint = m_dLeft_1st;
                            m_DisPlayLable_X_Left = m_nLeftX_1st;
                        }
                    }
                    else
                    {
                        if (m_nLeftX_1st > 0)
                        {
                            m_dLeftPoint = m_dLeft_1st;
                            m_DisPlayLable_X_Left = m_nLeftX_1st;
                        }
                        else
                        {
                            m_dLeftPoint = m_dLeft_2st;
                            m_DisPlayLable_X_Left = m_nLeftX_2st;
                        }
                    }
                    double originalX = m_DisPlayLable_X_Left;
                    double originalY = image.Height / 2;

                    ICogTransform2D cogTransform = image.GetTransform(".", "#");

                    // 월드 좌표로 변환
                    double worldX = 0;
                    double worldY = 0;
                    cogTransform.MapPoint(originalX, originalY, out worldX, out worldY);

                    m_DisPlayLable_X_Left = worldX;
                    m_DisPlayLable_Y_Left = worldY;

                    CogPoint.X = m_DisPlayLable_X_Left;
                    CogPoint.Y = m_DisPlayLable_Y_Left;
                    CogPoint.SizeInScreenPixels = 5;
                    CogPoint.Color = CogColorConstants.Magenta;

                    if (CGlobal.m_SettingFormRun || CGlobal.m_SettingFormWidthCalibration)
                        display.StaticGraphics.Add(CogPoint, "Marker");
                }
                else
                {
                    m_dLeftPoint = m_dLeft_1st;

                    CogPoint.X = m_DisPlayLable_X_Left;
                    CogPoint.Y = m_DisPlayLable_Y_Left;
                    CogPoint.SizeInScreenPixels = 5;
                    CogPoint.Color = CogColorConstants.Magenta;

                    if (CGlobal.m_SettingFormRun || CGlobal.m_SettingFormWidthCalibration)
                        display.StaticGraphics.Add(CogPoint, "Marker");
                }

                /*
                 *여기부터 이미지 우측 폭 포인트 서치 
                 *********************************************************************************************
                */

                //PIxelFilter = m_nPeakRegion[RegionCount].m_nWidth_PixelFilter;
                int ithresholdR = m_nPeakRegion[RegionCount].m_nWidth_Threshold_R;
                lstRight = MaxData.ToList();
                //Test 20240710 노이지 데이터 제거 10000보다작으면 0값으로 간주
                for (int i = 0; i < lstRight.Count; i++)
                {
                    if (lstRight[i] < 5000)
                        lstRight[i] = 0;
                }
                int iCornerRindex = 0;

                bool bExistTrash = false;
                double average = 0;
                _lstRight = Enumerable.Reverse(MaxData).ToList();
                if (_lstRight.Count > 2)
                {
                    int half = _lstRight.Count / 2;
                    var _halfRight = _lstRight.GetRange(0, half);
                    var zeroValues = _halfRight.Where(x => x == 0).ToList();
                    var nonZeroValues = _halfRight.Where(x => x != 0).ToList();

                    if (zeroValues.Any())
                    {
                        int countToTake = Math.Max(1, (int)(nonZeroValues.Count * 0.1));
                        var lower10Percent = nonZeroValues.OrderBy(x => x).Take(countToTake);
                        average = lower10Percent.Average();

                        double stdDev = Math.Sqrt(lower10Percent.Select(x => Math.Pow(x - average, 2)).Average());
                        double threshold = 1.0;
                        double lowerBound = average - threshold * stdDev;
                        double upperBound = average + threshold * stdDev;

                        var normalValues = lower10Percent.Where(x => x >= lowerBound && x <= upperBound).ToList();
                        double replacementValue = normalValues.Any() ? normalValues.Average() : average;

                        List<double> outliers = new List<double>();
                        
                        var result = lower10Percent.Select((x, index) =>
                        {
                            if (x < lowerBound || x > upperBound)
                            {
                                outliers.Add((x));
                                return replacementValue;
                            }
                            else
                            {
                                return x;
                            }
                        }).ToList();

                        List<double> tmplstRight = new List<double>();
                        
                        tmplstRight = _lstRight.Select(x => outliers.Contains(x) ? replacementValue : x).ToList();
                        _lstRight = tmplstRight;
                        var replaced = _lstRight.Select(x => x == 0 ? replacementValue : x).ToList();
                        _lstRight = replaced;
                        bExistTrash = true;
                    }

                }

                PIxelFilter = m_nPeakRegion[RegionCount].m_nWidth_PixelFilter;

                for (int i = PIxelFilter; i < MaxData.Count - (PIxelFilter *2); i++)
                {
                    m_dRight_1st = 0;
                    m_nRightX_1st = 0;

                    double diff1 = _lstRight[i + PIxelFilter] - _lstRight[i - PIxelFilter];

                    if (diff1 > 5000) diff1 = 0;

                    if ((i < _lstRight.Count / 1) && (diff1 > 0) && (diff1 > ithresholdR))
                    {
                        if (bExistTrash)
                        {
                            if ((_lstRight[i + PIxelFilter] < average) || (_lstRight[i - PIxelFilter] < average))
                            {
                                continue;
                            }
                        }

                        m_dRight_1st = MaxData[MaxData.Count - i - PIxelFilter ];
                        m_nRightX_1st = MaxData.Count - i - PIxelFilter; //Test 20240708 2200 수정 필요

                        //
                        double originalX = m_nRightX_1st;
                        double originalY = image.Height / 2;

                        ICogTransform2D cogTransform = image.GetTransform(".", "#");

                        // 월드 좌표로 변환
                        double worldX = 0;
                        double worldY = 0;
                        cogTransform.MapPoint(originalX, originalY, out worldX, out worldY);

                        m_DisPlayLable_X_Right = worldX;
                        m_DisPlayLable_Y_Right = worldY;
                        break;
                        //
                    }
                }

                //추가 보정 급상승/하강이 없을 경우 0값으로 측정
                if (iCornerRindex != -1)
                {
                    m_dRight_2st = 0;
                    m_nRightX_2st = 0;

                    m_dRight_2st = MaxData[iCornerRindex];
                    m_nRightX_2st = iCornerRindex;

                    if (m_nRightX_1st > m_nRightX_2st)
                    {
                        if (m_nRightX_1st > 0)
                        {
                            m_dRightPoint = m_dRight_1st;
                            m_DisPlayLable_X_Right = m_nRightX_1st;
                        }
                        else
                        {
                            m_dRightPoint = m_dRight_2st;
                            m_DisPlayLable_X_Right = m_nRightX_2st;
                        }
                    }
                    else
                    {
                        if (m_nRightX_2st > 0)
                        {
                            m_dRightPoint = m_dRight_2st;
                            m_DisPlayLable_X_Right = m_nRightX_2st;

                        }
                        else
                        {
                            m_dRightPoint = m_dRight_1st;
                            m_DisPlayLable_X_Right = m_nRightX_1st;
                        }
                    }

                    double originalX = m_DisPlayLable_X_Right;
                    double originalY = image.Height / 2;

                    ICogTransform2D cogTransform = image.GetTransform(".", "#");

                    // 월드 좌표로 변환
                    double worldX = 0;
                    double worldY = 0;
                    cogTransform.MapPoint(originalX, originalY, out worldX, out worldY);

                    m_DisPlayLable_X_Right = worldX;
                    m_DisPlayLable_Y_Right = worldY;

                    CogPoint.X = m_DisPlayLable_X_Right;
                    CogPoint.Y = m_DisPlayLable_Y_Right;
                    CogPoint.SizeInScreenPixels = 5;
                    CogPoint.Color = CogColorConstants.Magenta;

                    if (CGlobal.m_SettingFormRun || CGlobal.m_SettingFormWidthCalibration)
                        display.StaticGraphics.Add(CogPoint, "Marker");
                }
                else
                {
                    m_dRightPoint = m_dRight_1st;
                    m_dRightPointX = m_nRightX_1st;

                    CogPoint.X = m_DisPlayLable_X_Right;
                    CogPoint.Y = m_DisPlayLable_Y_Right;
                    CogPoint.SizeInScreenPixels = 5;
                    CogPoint.Color = CogColorConstants.Magenta;

                    if (CGlobal.m_SettingFormRun || CGlobal.m_SettingFormWidthCalibration)
                        display.StaticGraphics.Add(CogPoint, "Marker");
                }

                //20240120 실러로 추정되는 좌/우측 급격히 상승하는 구간 두점 연결하는 라인 출력
                //WidthValue = Math.Abs(m_DisPlayLable_X_Left - m_DisPlayLable_X_Right);
                WidthValue = Math.Abs(Math.Sqrt(Math.Pow((m_DisPlayLable_X_Left - m_DisPlayLable_X_Right), 2) + Math.Pow((m_DisPlayLable_Y_Left - m_DisPlayLable_Y_Right), 2)));

                double dSealerBaseMin = 0;
                double dJudgment = 2500;     //좌 / Peak /우 Z값 비교

                if (m_dLeftPoint - m_dRightPoint > 0)
                {
                    if (m_dRightPoint > 0)
                        dSealerBaseMin = m_dRightPoint;
                    else
                        dSealerBaseMin = m_dLeftPoint;
                }
                else
                {
                    if (m_dLeftPoint > 0)
                        dSealerBaseMin = m_dLeftPoint;
                    else
                        dSealerBaseMin = m_dRightPoint;
                }

                //일반적으로 약 15000 차이있음으로 차이 발생 없을시, NG (0) 판정 
                if (dSealerPeak_Average - dSealerBaseMin <= dJudgment)
                {
                    WidthValue = 0;
                    HeightValue = 0;
                    Console.WriteLine("Warning!!! Sealer Height Value Err" + dJudgment.ToString() + " / " + (dSealerPeak_Average - dSealerBaseMin));
                }
                else
                    HeightValue = dSealerPeak_Average - dSealerBaseMin;

                MaxData.Clear();
                Reverse_MaxData.Clear();
                lstRight.Clear();
                _lstRight.Clear();

                MaxData = null;
                Reverse_MaxData = null;
                lstRight = null;
                _lstRight = null;

                //dHeight = HeightValue;
                //dWidth = WidthValue;
                result resultData = new result();

                resultData.height = HeightValue;
                resultData.width = WidthValue;
                return resultData;
                //if (bCalibration)
                //    return HeightValue;
                //else
                //    return WidthValue;
            }

            catch (Exception ex)
            {
                result resultData = new result();
                HeightValue = 0; WidthValue = 0;
                Console.WriteLine(ex.Message);
                return resultData;
                //if (bCalibration)
                //    return HeightValue = 0;
                //else
                //    return WidthValue = 0;
            }
        }
        public bool RunProfile(ICogImage cogImage,int iLine, int iIndex, CogDisplay display = null)
        {
            bool bResult = true;

            CogGraphicLabel ResultDisPlay = new CogGraphicLabel();
            ResultDisPlay.Font = new Font("Arial", 9, FontStyle.Bold);
            ResultDisPlay.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;

            if (m_bUse == false)
            {
                return true;
            }

            m_nBaseMinData = 0;
            Find_Peak_Display(cogImage, iLine, iIndex, display);
            //Find_Peak_Profile(cogImage, iLine, iIndex, display);


            return bResult;
        }

        public override bool Run(ICogImage cogImage, CogDisplay display = null)
        {
            bool bResult = true;

            CogGraphicLabel ResultDisPlay = new CogGraphicLabel();
            ResultDisPlay.Font = new Font("Arial", 9, FontStyle.Bold);
            ResultDisPlay.Alignment = CogGraphicLabelAlignmentConstants.BaselineLeft;

            if (m_bUse == false)
            {
                return true;
            }
            
            m_nBaseMinData = 0;
            bResult = bResult & Find_Peak(cogImage, display);
            //2024 0131 OK/NG DisPlay Test

            if (bResult)
            {
                ResultDisPlay.Color = CogColorConstants.Blue;
                ResultDisPlay.X = 600;
                ResultDisPlay.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                ResultDisPlay.Y = 80;
                ResultDisPlay.Text = "OK";

                display.StaticGraphics.Add(ResultDisPlay, null);
            }
            else
            {
                ResultDisPlay.Color = CogColorConstants.Red;
                ResultDisPlay.X = 500;
                ResultDisPlay.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

                ResultDisPlay.Y = 80;
                ResultDisPlay.Text = "NG";

                display.StaticGraphics.Add(ResultDisPlay, null);
            } 
            
            //bResult = bResult & HeightFiltering(cogImage, display);
            //m_nBaseMinDataAvg.Clear();
                return bResult;
        }

        public bool HeightFiltering(ICogImage cogImage, CogDisplay display = null)
        {

            bool totalResult = true;
            //Filtering_MaxHeight((CogImage16Grey)cogImage);
            try
            {
                for (int nLine = 0; nLine < m_nTotalLine; nLine++)
                {
                    CogLineSegment line = Get_Line(nLine);
                    CogRectangleAffine SearchRegion = new CogRectangleAffine();

                    SearchRegion.CenterX = (line.StartX + line.EndX) / 2;
                    SearchRegion.CenterY = (line.StartY + line.EndY) / 2;
                    SearchRegion.SideXLength = m_nPeakRegion[nLine].m_nPeakRegionHeight;
                    SearchRegion.SideYLength = line.Length;
                    SearchRegion.Rotation = line.Rotation + (Math.PI / 2) + Math.PI;
                    SearchRegion.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
                    SearchRegion.Interactive = true;

                    m_BlobTool.m_RegionRect = SearchRegion;
                    m_BlobTool.m_nThreshold = Convert.ToInt32(m_nBasePiont / m_nAvgPixelResolution[nLine]) + Convert.ToInt32(m_nBaseMinDataAvg[nLine]);
                    m_BlobTool.m_nMinArea = m_nMinMaxArea[nLine].m_nMinArea;
                    m_BlobTool.m_nMaxArea = m_nMinMaxArea[nLine].m_nMaxArea;
                    m_BlobTool.m_nConnectivityMin = m_nConnectivityMin;
                    m_BlobTool.m_nMorphologyCount = m_nMorphologyCount;
                    m_BlobTool.m_nPolarity = 1;
                    m_BlobTool.m_nCuttingCount = m_nMinMaxArea[nLine].m_nblobCount;

                    //20240120 H/W 검사로 Blob 검사 불필요
                    /*
                    SearchRegion.Color = CogColorConstants.Green;
                    display.StaticGraphics.Add(SearchRegion, null);
                    totalResult = totalResult & (m_BlobTool.Run(cogImage, display) == true);
                    */
                }

                return totalResult;
            }
            catch (Exception EX)
            {

                return false;
            }
        }

        public void Filtering_MaxHeight(CogImage16Grey cogImage)
        {

            m_wImage = new ushort[cogImage.Width * cogImage.Height];
            GetRawImage_16Grey(cogImage, ref m_wImage);
            ////////////////////////////////////////////////////////
            int nIndex1, nIndex2;
            for (int y = 0; y < cogImage.Height; y++)
            {
                nIndex1 = y * cogImage.Width;

                for (int x = 0; x < cogImage.Width; x++)
                {
                    nIndex2 = nIndex1 + x;
                }
            }

            ICogImage16RootBuffer m_CogImageRoot;
            m_CogImageRoot = new CogImage16Root();

            m_CogImageRoot.Initialize(cogImage.Width, cogImage.Height, Marshal.UnsafeAddrOfPinnedArrayElement(m_wImage, 0), cogImage.Width, null);

            m_FilterdImage.SetRoot(m_CogImageRoot);

        }

        public bool GetRawImage_16Grey(CogImage16Grey cogImage, ref ushort[] wImage)
        {
            if (wImage.Length <= 0) return false;

            bool bResult = true;

            try
            {
                int nWidth = cogImage.Width;
                int nHeight = cogImage.Height;
                IntPtr ptImageBuffer = new IntPtr();
                short[] wTemp;
                int x, y;
                int nIndex1, nIndex2, nIndex3, nIndex4;

                int nStride = 0;
                IntPtr nScan0;
                ICogImage16PixelMemory CogImagePixelMem;

                CogImagePixelMem = cogImage.Get16GreyPixelMemory(CogImageDataModeConstants.ReadWrite, 0, 0, cogImage.Width, cogImage.Height);

                nStride = CogImagePixelMem.Stride;
                nScan0 = CogImagePixelMem.Scan0;

                ptImageBuffer = nScan0;

                wTemp = new short[nStride * nHeight];
                Marshal.Copy(ptImageBuffer, wTemp, 0, nStride * nHeight);

                for (y = 0; y < nHeight; y++)
                {
                    nIndex1 = y * nWidth;
                    nIndex3 = y * nStride;

                    for (x = 0; x < nWidth; x++)
                    {
                        nIndex2 = nIndex1 + x;
                        nIndex4 = nIndex3 + x;

                        wImage[nIndex2] = (ushort)wTemp[nIndex4];
                    }
                }

                CogImagePixelMem.Dispose();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
            }

            return bResult;
        }
        public bool Cal_Run(ICogImage cogImage, CogDisplay display = null)
        {
            bool bResult = true;

            if (m_bUse == false)
            {
                return true;
            }

            if (m_fCalibration == 0)
            {
                return false;
            }

            bResult = bResult & Find_CalPeak(cogImage, display);

            return bResult;
        }

        public double Cal_WidthRun(ICogImage cogImage, CogRectangleAffine region, int nLineindex, CogDisplay display = null)
        {

            double fPeakWidth = 0;
            CogRectangleAffine CalRegion_Base = new CogRectangleAffine();
            CogLineSegment line = Get_Line(nLineindex);
            CalRegion_Base.CenterX = region.CenterX;
            CalRegion_Base.CenterY = region.CenterY;
            CalRegion_Base.SideXLength = Convert.ToUInt32(region.SideXLength);
            CalRegion_Base.SideYLength = Convert.ToUInt32(region.SideYLength); 
            CalRegion_Base.Rotation = 0; 
            CalRegion_Base.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
            result resultData = new result();
            resultData = Get_PeakWidthValue(cogImage, CalRegion_Base, nLineindex,display);
            m_nWidthPixelSize[nLineindex] =  m_nWidthActualSize / resultData.width;
            return m_nWidthPixelSize[nLineindex];
        }
        public void Show_PeakRegion(CogDisplay display)
        {

            if (display != null)
            {
                display.StaticGraphics.Clear();
            }

            for (int nLine = 0; nLine < m_nTotalLine; nLine++)
            {
                CogLineSegment line = Get_Line(nLine);

                int nRegionCount = 0;
                double fWidth = 0;

                if (line.Length < m_nPeakRegion[nLine].m_nPeakRegionWidth)
                {
                    // 라인의 길이가 검사폭보다 작으면 -> 라인 길이만큼만 검사.
                    fWidth = line.Length;

                    nRegionCount = 1;
                }
                else
                {
                    nRegionCount = (int)Math.Truncate(line.Length / m_nPeakRegion[nLine].m_nPeakRegionWidth);
                    double fRest = line.Length % m_nPeakRegion[nLine].m_nPeakRegionWidth;

                    if (fRest == 0)
                    {
                        fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth;
                    }
                    else
                    {
                        fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth + (fRest / nRegionCount);
                    }
                }

                for (int i = 0; i < nRegionCount; i++)
                {
                    PointF pos = new PointF();
                    pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                    pos.Y = (float)(line.StartY);  // - (m_nPeakRegionHeight / 2)) + 0;
                                                   //pos.Y = (float)(line.StartY);

                    PointF origin = new PointF();
                    origin.X = (float)(line.StartX);
                    origin.Y = (float)(line.StartY);

                    PointF rotated_pos = new PointF();
                    rotated_pos = Rotate_Point(origin, pos, line.Rotation);

                    m_SearchRegion_Peak.CenterX = rotated_pos.X;
                    m_SearchRegion_Peak.CenterY = rotated_pos.Y;
                    m_SearchRegion_Peak.SideXLength = m_nPeakRegion[nLine].m_nPeakRegionHeight;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_SearchRegion_Peak.SideYLength = fWidth;                   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_SearchRegion_Peak.Rotation = line.Rotation + (Math.PI / 2) + Math.PI; ;//line.Rotation + (Math.PI / 2) + Math.PI;  
                    m_SearchRegion_Peak.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
                    //m_SearchRegion_Peak.XDirectionAdornment = CogRectangleAffineDirectionAdornmentConstants.Arrow;

                    if (display != null)
                    {
                        display.StaticGraphics.Add(m_SearchRegion_Peak, null);
                    }
                }

            }

        }



        public void Show_BaseRegion(CogDisplay display)
        {

            if (display != null)
            {
                display.StaticGraphics.Clear();
            }

            for (int nLine = 0; nLine < m_nTotalLine; nLine++)
            {
                CogLineSegment line = Get_Line(nLine);

                int nRegionCount = 0;
                double fWidth = 0;

                if (line.Length < m_nPeakRegion[nLine].m_nPeakRegionWidth)
                {
                    // 라인의 길이가 검사폭보다 작으면 -> 라인 길이만큼만 검사.
                    fWidth = line.Length;

                    nRegionCount = 1;
                }
                else
                {
                    nRegionCount = (int)Math.Truncate(line.Length / m_nPeakRegion[nLine].m_nPeakRegionWidth);
                    double fRest = line.Length % m_nPeakRegion[nLine].m_nPeakRegionWidth;

                    if (fRest == 0)
                    {
                        fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth;
                    }
                    else
                    {
                        fWidth = m_nPeakRegion[nLine].m_nPeakRegionWidth + (fRest / nRegionCount);
                    }
                }

                for (int i = 0; i < nRegionCount; i++)
                {
                    PointF pos = new PointF();
                    pos.X = (float)(line.StartX + (fWidth * i) + (fWidth / 2));
                    pos.Y = (float)(line.StartY);  // - (m_nPeakRegionHeight / 2)) + 0;
                                                   //pos.Y = (float)(line.StartY);

                    PointF origin = new PointF();
                    origin.X = (float)(line.StartX);
                    origin.Y = (float)(line.StartY);

                    PointF rotated_pos = new PointF();
                    rotated_pos = Rotate_Point(origin, pos, line.Rotation);

                    m_SearchRegion_Peak.CenterX = m_SearchRegion_Base.CenterX; //rotated_pos.X;
                    m_SearchRegion_Peak.CenterY = rotated_pos.Y;
                    m_SearchRegion_Peak.SideXLength = m_SearchRegion_Base.SideXLength;  // m_nPeakRegionHeight;   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_SearchRegion_Peak.SideYLength = fWidth;                   // width와 height 바꿈(캘리퍼툴 영역의 화살표가 가로방향에 있는데 실제로는 세로방향으로 검사하기 때문)
                    m_SearchRegion_Peak.Rotation = line.Rotation + (Math.PI / 2) + Math.PI;   // (Math.PI/2);
                    m_SearchRegion_Peak.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
                    //m_SearchRegion_Peak.XDirectionAdornment = CogRectangleAffineDirectionAdornmentConstants.Arrow;

                    if (display != null)
                    {
                        display.StaticGraphics.Add(m_SearchRegion_Peak, null);
                    }
                }

            }

        }
    }
}
