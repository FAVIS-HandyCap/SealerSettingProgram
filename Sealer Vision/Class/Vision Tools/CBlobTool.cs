using System;
using System.Collections.Generic;
using System.Text;
using Cognex.VisionPro;
using Cognex.VisionPro.Blob;
using Cognex.VisionPro.Display;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

using Cognex.VisionPro.PixelMap;

namespace FAVIS
{
    public class CBlobTool : CTool
    {

        ////////// Define Cog Tool related on Blob ////////////////////
        private CogBlobTool Tool = new CogBlobTool();

        private CogBlobResultCollection m_BlobResults = new CogBlobResultCollection();


        ///////// Blob Info Variable ////////////////////////////////////

        public int m_nPolarity;
        public int m_nThreshold;
        public int m_nConnectivityMin;
        public long m_nMinArea;
        public long m_nMaxArea;

        public int m_nMorphologyType;
        public int m_nMorphologyCount;

        // 2022.04.13
        // kgd add
        // Blob 끊김 카운트
        public int m_nCuttingCount;


        private CogCompositeShape mo_ResultGraphics;   // = new CogCompositeShape[20];

        public int m_nBlobCnt;
        public long m_nTotalArea;

        public CogImage8Grey m_ResultImage = new CogImage8Grey();

        private CogPixelMapTool m_pixelMapTool = new CogPixelMapTool();


        public int m_nMode;    // 0:Toatl sum, 1:Biggest

        private const int MAX_BLOB = 500;
        private long[] m_nEachArea = new long[MAX_BLOB];

        //--------------------------------------------------------------------
        public CBlobTool()
        {
            m_nToolType = TOOL_TYPE.BLOB;

            Init_Blob_Tool();

            m_nThreshold = 128;
            m_nConnectivityMin = 10;

            m_nMinArea = 0;
            m_nMaxArea = 100000;

            // 2022.04.13
            // kgd add
            // Blob 끊김 카운트
            m_nCuttingCount = 2;

            m_nMorphologyCount = 0;
            m_bOKCondition = true;
        }

        public CBlobTool(string strName)
        {
            m_nToolType = TOOL_TYPE.BLOB;

            m_strName = strName;

            Init_Blob_Tool();

            m_nThreshold = 128;
            m_nConnectivityMin = 10;

            m_nMinArea = 0;
            m_nMaxArea = 100000;

            // 2022.04.13
            // kgd add
            // Blob 끊김 카운트
            m_nCuttingCount = 2;

            m_nMorphologyCount = 0;
            m_bOKCondition = true;
        }


        public bool Init_Blob_Tool()
        {
            /////////////// Init Blob Tool ///////////////////////////////////////

            // must set 
            m_SearchRegion.SelectedSpaceName = "#";

            //Tool.RunParams.SortEnabled = true;
            //Tool.RunParams.SortMeasure = CogBlobMeasureConstants.Perimeter;
            //Tool.RunParams.SortAscending = true;

            Tool.RunParams.SegmentationParams.Mode = CogBlobSegmentationModeConstants.HardFixedThreshold;
            Tool.RunParams.SegmentationParams.Polarity = CogBlobSegmentationPolarityConstants.DarkBlobs;   //cogBlobSegmentationPolarityLightBlobs
            Tool.RunParams.SegmentationParams.HardFixedThreshold = 128;
            Tool.RunParams.ConnectivityMinPixels = 100;


            //CogBlobMeasure lo_BlobMeasureFilter = new CogBlobMeasure();
            //lo_BlobMeasureFilter.Mode = CogBlobMeasureModeConstants.Filter;
            //lo_BlobMeasureFilter.Measure  = CogBlobMeasureConstants.Label;
            //lo_BlobMeasureFilter.FilterRangeHigh = 0;
            //lo_BlobMeasureFilter.FilterRangeLow = 0;
            //lo_BlobMeasureFilter.FilterMode = CogBlobFilterModeConstants.ExcludeBlobsInRange;
            //Tool.RunParams.RunTimeMeasures.Add (lo_BlobMeasureFilter);

            return true;

            //Call Write_Log(mstr_ErrorLogPath, err.Description & ", Init_Blob_Module")
        }


        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Load Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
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

            // Blob Mode
            szResult = m_INIfile.ReadValue("BLOB", "Mode");

            if (szResult != "")
            {
                m_nMode = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nMode = 0;  //Total Area
            }



            // Blob Threshold
            szResult = m_INIfile.ReadValue("BLOB", "Threshold");

            if (szResult != "")
            {
                m_nThreshold = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nThreshold = 128;
            }


            // Blob Polarity
            szResult = m_INIfile.ReadValue("BLOB", "Polarity");

            if (szResult != "")
            {
                m_nPolarity = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nPolarity = 1;
            }

            // ConnectivityMinPixels
            szResult = m_INIfile.ReadValue("BLOB", "ConnectivityMin");

            if (szResult != "")
            {
                m_nConnectivityMin = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nConnectivityMin = 10;
            }

            // Blob MinArea
            szResult = m_INIfile.ReadValue("BLOB", "MinArea");

            if (szResult != "")
            {
                m_nMinArea = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nMinArea = 10;
            }

            // Blob MaxArea
            szResult = m_INIfile.ReadValue("BLOB", "MaxArea");

            if (szResult != "")
            {
                m_nMaxArea = (Convert.ToInt64(szResult));

                //if (m_nMaxArea > 1000000) m_nMaxArea = 100000;
            }
            else
            {
                m_nMaxArea = 100000;
            }

            // Morphology
            szResult = m_INIfile.ReadValue("Morphology", "Count");

            if (szResult != "")
            {
                m_nMorphologyCount = (Convert.ToInt32(szResult));

                //if (m_nMaxArea > 1000000) m_nMaxArea = 100000;
            }
            else
            {
                m_nMorphologyCount = 0;
                m_INIfile.WriteValue("Morphology", "Count", Convert.ToString(m_nMorphologyCount));
            }

            // 2022.04.13
            // kgd add
            // Blob 끊김 카운트
            //szResult = m_INIfile.ReadValue("Cutting", "Count");

            //if (szResult != "")
            //{
            //    m_nCuttingCount = (Convert.ToInt32(szResult));
            //}
            //else
            //{
            //    m_nCuttingCount = 2;
            //    m_INIfile.WriteValue("Cutting", "Count", Convert.ToString(m_nCuttingCount));
            //}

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

            m_INIfile.WriteValue("BLOB", "Mode", Convert.ToString(m_nMode));
            m_INIfile.WriteValue("BLOB", "Threshold", Convert.ToString(m_nThreshold));
            m_INIfile.WriteValue("BLOB", "Polarity", Convert.ToString(m_nPolarity));
            m_INIfile.WriteValue("BLOB", "ConnectivityMin", Convert.ToString(m_nConnectivityMin));
            m_INIfile.WriteValue("BLOB", "MinArea", Convert.ToString(m_nMinArea));
            m_INIfile.WriteValue("BLOB", "MaxArea", Convert.ToString(m_nMaxArea));
            m_INIfile.WriteValue("Morphology", "Count", Convert.ToString(m_nMorphologyCount));

            // 2022.04.13
            // kgd add
            // Blob 끊김 카운트
            m_INIfile.WriteValue("Cutting", "Count", Convert.ToString(m_nCuttingCount));

            return true;
        }

        public override void SetOrigin()
        {
            if (m_BlobResults == null)
            {
                return;
            }

            if (m_BlobResults.Count > 0)
            {
                m_fOriginX = m_BlobResults[0].CenterOfMassX;
                m_fOriginY = m_BlobResults[0].CenterOfMassY;
            }
        }

        public override bool Run(ICogImage cogImage, CogDisplay display = null)
        {

            double bHeight = 0;
            double m_BlobHeight = 0;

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

            //for(int i=0; i<MAX_BLOB; i++)
            //{
            //    m_nEachArea[i] = 0;
            //}


            m_fDistFromOriginX = 0;
            m_fDistFromOriginY = 0;
            base.Run(cogImage, display);



            //bool bResult = false;
            bool bResult = true;

            long ln_tempRsltBlobArea;


            m_nBlobCnt = 0;
            m_nTotalArea = 0;
            m_ResultImage = null;

            if (cogImage.ToString() == "Cognex.VisionPro.CogImage16Range")
            {

                Tool.InputImage = m_pixelMapTool.OutputImage as CogImage8Grey;
                Tool.InputImage.SelectedSpaceName = "#";
            }
            else
            {
                Tool.InputImage = cogImage;
            }

            m_NewFixtureRegion.SelectedSpaceName = "#";
            Tool.Region = m_NewFixtureRegion;

            Tool.RunParams.SegmentationParams.HardFixedThreshold = (m_nThreshold);
            Tool.RunParams.ConnectivityMinPixels = m_nConnectivityMin;

            switch (m_nPolarity)
            {
                case 0:
                    Tool.RunParams.SegmentationParams.Polarity = CogBlobSegmentationPolarityConstants.DarkBlobs;
                    break;
                case 1:
                    Tool.RunParams.SegmentationParams.Polarity = CogBlobSegmentationPolarityConstants.LightBlobs;
                    break;
            }

            CogBlobMorphologyCollection Morph = new CogBlobMorphologyCollection();

            Tool.RunParams.MorphologyOperations.Clear();
            for (int i = 0; i < m_nMorphologyCount; i++)
            {
                Tool.RunParams.MorphologyOperations.Add(CogBlobMorphologyConstants.CloseSquare);
            }

            Tool.Run();


            ln_tempRsltBlobArea = 0;

            double sum_x = 0, sum_y = 0;
            int nRealCount = 0;

            if (Tool.Results != null)
            {
                m_nBlobCnt = Tool.Results.GetBlobs().Count;

                if (m_nBlobCnt > 0)
                {
                    m_BlobResults = Tool.Results.GetBlobs(true);

                    for (int i = 0; i < m_nBlobCnt; i++)
                    {
                        if (display != null && m_bDisplay == true)
                        {
                            mo_ResultGraphics = new CogCompositeShape();
                            mo_ResultGraphics = m_BlobResults[i].CreateResultGraphics(CogBlobResultGraphicConstants.Boundary);

                            display.StaticGraphics.Add(mo_ResultGraphics, null);
                        }

                        m_BlobHeight = m_BlobHeight + m_BlobResults[i].GetBoundingBox(CogBlobAxisConstants.SelectedSpace).SideYLength;


                        sum_x += m_BlobResults[i].CenterOfMassX;
                        sum_y += m_BlobResults[i].CenterOfMassY;

                        if (m_BlobResults[i].Label == CogBlobLabelConstants.Hole)
                        {
                            continue;
                        }

                        ln_tempRsltBlobArea = ln_tempRsltBlobArea + Convert.ToInt64(m_BlobResults[i].Area);

                        if (i < MAX_BLOB)
                        {
                            m_nEachArea[nRealCount] = Convert.ToInt64(m_BlobResults[i].Area);
                            nRealCount++;
                        }

                        if (m_nMode == 1 && nRealCount > 0)
                        {
                            break;
                        }

                    }

                    m_nTotalArea = ln_tempRsltBlobArea;

                }

                bHeight = m_RegionRect.SideYLength;


                // 2023.10.07 long ========================================
                // 주석
                //if (m_BlobHeight < bHeight * 0.8)
                //{
                //    m_ResultLabel.X = 200;
                //    m_ResultLabel.Y = 100;
                //    m_ResultLabel.Text = "Not Find Blob!";
                //    m_ResultLabel.Color = CogColorConstants.Red;

                //    display.StaticGraphics.Add(m_ResultLabel, null);

                //    return true;
                //}
                // 2023.10.07 long ========================================


                // 판단 조건
                if (m_nMode == 0) //Total Area
                {
                    // 2022.04.13
                    // kgd add
                    // Blob 끊김 카운트 판단 조건에 추가
                    // ==========================================================================================
                    //if (m_nTotalArea > m_nMinArea && m_nTotalArea < m_nMaxArea)
                    //{
                    //    bResult = true;
                    //    m_strOutputString_Result = "1";
                    //}

                    if (m_nTotalArea > m_nMinArea && m_nTotalArea < m_nMaxArea && m_nBlobCnt < m_nCuttingCount)
                    {
                        bResult = true;
                        m_strOutputString_Result = "1";
                    }
                    else
                        bResult = false;
                    // ==========================================================================================

                    if (m_nBlobCnt > 0)
                    {
                        m_fDistFromOriginX = (sum_x / (double)m_nBlobCnt) - m_fOriginX;
                        m_fDistFromOriginY = (sum_y / (double)m_nBlobCnt) - m_fOriginY;

                        m_ptResult.X = (float)(sum_x / (double)m_nBlobCnt);
                        m_ptResult.Y = (float)(sum_y / (double)m_nBlobCnt);
                    }
                    else
                    {
                        m_fDistFromOriginX = CONSTANT.NOT_DEFINE;
                        m_fDistFromOriginY = CONSTANT.NOT_DEFINE;

                        m_ptResult.X = CONSTANT.NOT_DEFINE;
                        m_ptResult.Y = CONSTANT.NOT_DEFINE;
                    }
                }
                else if (m_nMode == 1) //Biggest
                {
                    // 2022.04.13
                    // kgd add
                    // Blob 끊김 카운트 판단 조건에 추가
                    // ==========================================================================================
                    //if (m_nEachArea[0] > m_nMinArea && m_nEachArea[0] < m_nMaxArea)
                    //{
                    //    bResult = true;
                    //    m_strOutputString_Result = "1";
                    //}

                    if (m_nEachArea[0] > m_nMinArea && m_nEachArea[0] < m_nMaxArea && m_nBlobCnt < m_nCuttingCount)
                    {
                        bResult = true;
                        m_strOutputString_Result = "1";
                    }
                    else
                        bResult = false;
                    // ==========================================================================================

                    if (m_nBlobCnt > 0)
                    {
                        m_fDistFromOriginX = m_BlobResults[0].CenterOfMassX - m_fOriginX;
                        m_fDistFromOriginY = m_BlobResults[0].CenterOfMassY - m_fOriginY;

                        m_ptResult.X = (float)m_BlobResults[0].CenterOfMassX;
                        m_ptResult.Y = (float)m_BlobResults[0].CenterOfMassY;
                    }
                    else
                    {
                        m_fDistFromOriginX = CONSTANT.NOT_DEFINE;
                        m_fDistFromOriginY = CONSTANT.NOT_DEFINE;

                        m_ptResult.X = CONSTANT.NOT_DEFINE;
                        m_ptResult.Y = CONSTANT.NOT_DEFINE;
                    }
                }

                if (m_bOKCondition == false)
                {
                    if (bResult == true)
                    {
                        m_strOutputString_Result = "2";
                        bResult = true;
                    }
                    else
                    {
                        bResult = true;
                        m_strOutputString_Result = "1";
                    }
                }

                if (display != null && m_bDisplay == true)
                {

                    CogRectangleAffine rect = null;
                    CogCircularAnnulusSection circle = null;
                    CogPolygon poly = null;

                    if (m_nSearchRegionType == 0)
                    {
                        rect = (CogRectangleAffine)m_NewFixtureRegion;
                    }
                    else if (m_nSearchRegionType == 1)
                    {
                        circle = (CogCircularAnnulusSection)m_NewFixtureRegion;
                    }
                    else if (m_nSearchRegionType == 2)
                    {
                        poly = (CogPolygon)m_NewFixtureRegion;
                    }


                    //CogGraphicLabel label = new CogGraphicLabel();
                    if (m_nMode == 0) //Total Area
                    {
                        m_ResultLabel.Text = m_strName + "=" + m_nTotalArea;
                    }
                    else
                    {
                        m_ResultLabel.Text = m_strName + "=" + m_nEachArea[0];
                    }

                    if (m_nSearchRegionType == 0)
                    {
                        m_ResultLabel.X = rect.CenterX;
                        m_ResultLabel.Y = rect.CenterY;
                    }
                    else if (m_nSearchRegionType == 1)
                    {
                        m_ResultLabel.X = circle.CenterX;
                        m_ResultLabel.Y = circle.CenterY + 60;  // circle.Radius + 60;
                    }
                    else if (m_nSearchRegionType == 2)
                    {
                        m_ResultLabel.X = poly.GetVertexX(0);
                        m_ResultLabel.Y = poly.GetVertexY(0) + 60;
                    }

                    if (bResult == true)
                    {
                        // m_bOKCondition이 false 일때만 검사영역을 그려준다.
                        if (m_bOKCondition == false)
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
                            else if (m_nSearchRegionType == 2)
                            {
                                poly.Color = CogColorConstants.Green;
                                display.StaticGraphics.Add(poly, null);
                            }
                        }

                        m_ResultLabel.Color = CogColorConstants.Green;
                    }
                    else if (bResult == false)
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
                        else if (m_nSearchRegionType == 2)
                        {
                            poly.Color = CogColorConstants.Green;
                            display.StaticGraphics.Add(poly, null);
                        }

                        m_ResultLabel.Color = CogColorConstants.Red;
                    }

                    display.StaticGraphics.Add(m_ResultLabel, null);

                }

                // Blob 결과 이미지 
                m_ResultImage = Tool.Results.CreateBlobImage();
            }
            else
            {
                return true; // Tool.Results = null
            }


            return bResult;
        }


        public void set_Polarity_Blob(int pn_Polarity)
        {
            m_nPolarity = pn_Polarity;
        }

        public void set_Threshold_Blob(int pn_Threshold)
        {
            m_nThreshold = pn_Threshold;
        }

        public void set_MinArea_Blob(long pn_MinArea)
        {
            m_nMinArea = pn_MinArea;
        }

        public void set_MaxArea_Blob(long pn_MaxArea)
        {
            m_nMaxArea = pn_MaxArea;
        }


        //////////////////////Region Type set/get//////////////////////////////end

        public CogImage8Grey Get_BlobResultImage()
        {
            return m_ResultImage;
        }

        public void Set_MorphologyCount(int nCount)
        {
            m_nMorphologyCount = nCount;
        }

    }
}
