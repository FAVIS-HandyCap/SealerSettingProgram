using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Cognex.VisionPro;
using Cognex.VisionPro3D;
using Cognex.VisionPro.Display;
using Cognex.VisionPro.PixelMap;

namespace FAVIS
{
 

    public class CCrossSectionTool : CTool
    {
        public Cog3DRangeImageCrossSectionTool m_csTool = new Cog3DRangeImageCrossSectionTool();

        private Cog3DRangeImageCrossSectionExtractLineSegment opExtractLine = new Cog3DRangeImageCrossSectionExtractLineSegment();
        private Cog3DRangeImageCrossSectionExtractPoint[] opExtractPoint = new Cog3DRangeImageCrossSectionExtractPoint[2];

        private Cog3DRangeImageCrossSectionDistancePointLine LineToPoint = new Cog3DRangeImageCrossSectionDistancePointLine();
        private Cog3DRangeImageCrossSectionDistancePointPoint PointToPoint = new Cog3DRangeImageCrossSectionDistancePointPoint();

        CogRectangleAffine Line_RectLeft = new CogRectangleAffine();
        CogRectangleAffine Line_RectRight = new CogRectangleAffine();
        CogRectangleAffine[] Point_Rect = new CogRectangleAffine[2];


        public int m_nMethod = 0;  // 0 : LineToPoint,  1 : PointToPoint

        public int[] m_nPointType = new int[2];

        public double m_fDistance;
        public double m_fTolerance_Min;
        public double m_fTolerance_Max;

        CogGraphicLabel m_Label = new CogGraphicLabel();

        private CogPixelMapTool m_pixelMapTool = new CogPixelMapTool();

        public CCrossSectionTool(string strName)
        {
            m_nToolType = TOOL_TYPE.CROSSSECTION;
            m_strName = strName;

            for (int i = 0; i < 2; i++)
            {
                opExtractPoint[i] = new Cog3DRangeImageCrossSectionExtractPoint();
                Point_Rect[i] = new CogRectangleAffine();
            }

            m_SearchRegion.SelectedSpaceName = "#";

            base.Init();
        }

        public new void Init()
        {
     
  
            // must set 
            m_SearchRegion.SelectedSpaceName = "#";

            // common
            opExtractPoint[0].PointType = (Cog3DRangeImageCrossSectionPointTypeConstants)m_nPointType[0]; //Cog3DRangeImageCrossSectionPointTypeConstants.Average;
            opExtractPoint[0].Name = "Point1";

            m_csTool.RunParams.OperatorsParams.Clear();

            if (m_nMethod == 0)
            {
                m_csTool.RunParams.OperatorsParams.Add(opExtractLine);
                m_csTool.RunParams.OperatorsParams.Add(opExtractPoint[0]);
                m_csTool.RunParams.OperatorsParams.Add(LineToPoint);

                opExtractLine.Name = "Line";

                //////////////////////////////////////////////////////////////
                // LineToPoint Tool
                //////////////////////////////////////////////////////////////
                LineToPoint.SetLineSegmentPointUsingOperators(m_csTool.RunParams.OperatorsParams,
                                                         opExtractLine,
                                                         opExtractPoint[0]);


                // Enable Distance tolerance
                LineToPoint.DistanceTolerance.Enabled = true;
                LineToPoint.DistanceTolerance.Max = 0.5; //mm
                LineToPoint.DistanceTolerance.Min = 0;

                //////////////////////////////////////////////////////////////
                // Line_RectLeft Regions
                //////////////////////////////////////////////////////////////
                Line_RectLeft.GraphicDOFEnable = CogRectangleAffineDOFConstants.Size |
                                            CogRectangleAffineDOFConstants.Position |
                                            CogRectangleAffineDOFConstants.Rotation;
                Line_RectLeft.Interactive = true;


                //////////////////////////////////////////////////////////////
                // Line_RectRight Regions
                //////////////////////////////////////////////////////////////
                Line_RectRight.GraphicDOFEnable = CogRectangleAffineDOFConstants.Size |
                                            CogRectangleAffineDOFConstants.Position |
                                            CogRectangleAffineDOFConstants.Rotation;
                Line_RectRight.Interactive = true;

                //// Modify the initial region
                opExtractLine.Regions[0] = Line_RectLeft;
                // Add the second region
                opExtractLine.Regions.Add(Line_RectRight);

                Point_Rect[0].GraphicDOFEnable = CogRectangleAffineDOFConstants.Size |
                                        CogRectangleAffineDOFConstants.Position |
                                        CogRectangleAffineDOFConstants.Rotation;
                Point_Rect[0].Interactive = true;
                opExtractPoint[0].Regions[0] = Point_Rect[0];

                LineToPoint.DistanceTolerance.Min = m_fTolerance_Min;
                LineToPoint.DistanceTolerance.Max = m_fTolerance_Max;


            }
            else
            {
                m_csTool.RunParams.OperatorsParams.Add(opExtractPoint[0]);
                m_csTool.RunParams.OperatorsParams.Add(opExtractPoint[1]);
                m_csTool.RunParams.OperatorsParams.Add(PointToPoint);

                opExtractPoint[1].PointType = (Cog3DRangeImageCrossSectionPointTypeConstants)m_nPointType[1]; //Cog3DRangeImageCrossSectionPointTypeConstants.Average;
                opExtractPoint[1].Name = "Point2";

                //////////////////////////////////////////////////////////////
                // PointToPoint Tool
                //////////////////////////////////////////////////////////////
                PointToPoint.SetPointsUsingOperators(m_csTool.RunParams.OperatorsParams,
                                                     opExtractPoint[0],
                                                     opExtractPoint[1]);

                // Enable Distance tolerance
                PointToPoint.DistanceTolerance.Enabled = true;
                PointToPoint.DistanceTolerance.Max = 0.5; //mm
                PointToPoint.DistanceTolerance.Min = 0;

                //////////////////////////////////////////////////////////////
                // Point_Rect Regions
                //////////////////////////////////////////////////////////////
                for (int i = 0; i < 2; i++)
                {
                    Point_Rect[i].GraphicDOFEnable = CogRectangleAffineDOFConstants.Size |
                                        CogRectangleAffineDOFConstants.Position |
                                        CogRectangleAffineDOFConstants.Rotation;
                    Point_Rect[i].Interactive = true;

                    // Modify the initial region
                    opExtractPoint[i].Regions[0] = Point_Rect[i];
                }

                PointToPoint.DistanceTolerance.Min = m_fTolerance_Min;
                PointToPoint.DistanceTolerance.Max = m_fTolerance_Max;
            }


        }

   

        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Load Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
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

            szResult = m_INIfile.ReadValue("CROSS_SECTION", "Method");
            if (szResult != "")
            {
                m_nMethod = (Convert.ToInt16(szResult));
            }
            else
            {
                m_nMethod = 0;
            }

            for (int i = 0; i < 2; i++)
            {
                szResult = m_INIfile.ReadValue("CROSS_SECTION", "PointType" + i );
                if (szResult != "")
                {
                    m_nPointType[i] = (Convert.ToInt16(szResult));
                }
                else
                {
                    m_nPointType[i] = 4;   //Average
                }
            }


            szResult = m_INIfile.ReadValue("Tolerance", "min");
            if (szResult != "")
            {
                m_fTolerance_Min = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fTolerance_Min = 0.01;
            }

            szResult = m_INIfile.ReadValue("Tolerance", "max");
            if (szResult != "")
            {
                m_fTolerance_Max = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fTolerance_Max = 10;
            }

            szResult = m_INIfile.ReadValue("PointToPoint", "DistanceType");
            if (szResult != "")
            {
                PointToPoint.DistanceType = (Cog3DRangeImageCrossSectionDistanceTypeConstants)Convert.ToInt16(szResult);
            }
            else
            {
                PointToPoint.DistanceType = Cog3DRangeImageCrossSectionDistanceTypeConstants.Euclidean;
            }
                //////////////////////////////////////////////////////////////
                // Line_RectLeft Regions
                //////////////////////////////////////////////////////////////
                szResult = m_INIfile.ReadValue("Line_RectLeft", "CenterX");
            if (szResult != "")
            {
                Line_RectLeft.CenterX = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectLeft.CenterX = 50;
            }

            szResult = m_INIfile.ReadValue("Line_RectLeft", "CenterY");
            if (szResult != "")
            {
                Line_RectLeft.CenterY = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectLeft.CenterY = 150;
            }

            szResult = m_INIfile.ReadValue("Line_RectLeft", "Width");
            if (szResult != "")
            {
                Line_RectLeft.SideXLength = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectLeft.SideXLength = 2;
            }

            szResult = m_INIfile.ReadValue("Line_RectLeft", "Height");
            if (szResult != "")
            {
                Line_RectLeft.SideYLength = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectLeft.SideYLength = 6;
            }


            //////////////////////////////////////////////////////////////
            // Line_RectRight Regions
            //////////////////////////////////////////////////////////////
            szResult = m_INIfile.ReadValue("Line_RectRight", "CenterX");
            if (szResult != "")
            {
                Line_RectRight.CenterX = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectRight.CenterX = 50;
            }

            szResult = m_INIfile.ReadValue("Line_RectRight", "CenterY");
            if (szResult != "")
            {
                Line_RectRight.CenterY = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectRight.CenterY = 150;
            }

            szResult = m_INIfile.ReadValue("Line_RectRight", "Width");
            if (szResult != "")
            {
                Line_RectRight.SideXLength = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectRight.SideXLength = 2;
            }

            szResult = m_INIfile.ReadValue("Line_RectRight", "Height");
            if (szResult != "")
            {
                Line_RectRight.SideYLength = (Convert.ToDouble(szResult));
            }
            else
            {
                Line_RectRight.SideYLength = 6;
            }

            //////////////////////////////////////////////////////////////
            // Point_Rect Regions
            //////////////////////////////////////////////////////////////

            for (int i = 0; i < 2; i++)
            {
                string szSection = "Point_Rect" + i;

                szResult = m_INIfile.ReadValue(szSection, "CenterX");
                if (szResult != "")
                {
                    Point_Rect[i].CenterX = (Convert.ToDouble(szResult));
                }
                else
                {
                    Point_Rect[i].CenterX = 50;
                }

                szResult = m_INIfile.ReadValue(szSection, "CenterY");
                if (szResult != "")
                {
                    Point_Rect[i].CenterY = (Convert.ToDouble(szResult));
                }
                else
                {
                    Point_Rect[i].CenterY = 150;
                }

                szResult = m_INIfile.ReadValue(szSection, "Width");
                if (szResult != "")
                {
                    Point_Rect[i].SideXLength = (Convert.ToDouble(szResult));
                }
                else
                {
                    Point_Rect[i].SideXLength = 2;
                }

                szResult = m_INIfile.ReadValue(szSection, "Height");
                if (szResult != "")
                {
                    Point_Rect[i].SideYLength = (Convert.ToDouble(szResult));
                }
                else
                {
                    Point_Rect[i].SideYLength = 6;
                }
            }

            Init();

            return true;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Save Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        public override bool SaveParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.SaveParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////

            m_INIfile.WriteValue("CROSS_SECTION", "Method", m_nMethod.ToString());

            for (int i = 0; i < 2; i++)
            {
                //m_INIfile.WriteValue("CROSS_SECTION", "PointType" + i, m_nPointType[i].ToString());
                m_INIfile.WriteValue("CROSS_SECTION", "PointType" + i, ((int)opExtractPoint[i].PointType).ToString());
                
            }

            if (m_nMethod == 0)
            {
                m_INIfile.WriteValue("Tolerance", "min", LineToPoint.DistanceTolerance.Min.ToString());  //m_fTolerance_Min.ToString());
                m_INIfile.WriteValue("Tolerance", "max", LineToPoint.DistanceTolerance.Max.ToString());  // m_fTolerance_Max.ToString());
            }
            else
            {
                m_INIfile.WriteValue("Tolerance", "min", PointToPoint.DistanceTolerance.Min.ToString());  //m_fTolerance_Min.ToString());
                m_INIfile.WriteValue("Tolerance", "max", PointToPoint.DistanceTolerance.Max.ToString());  // m_fTolerance_Max.ToString());
            }

            m_INIfile.WriteValue("PointToPoint", "DistanceType", ((int)PointToPoint.DistanceType).ToString());

            //opExtractLine.Regions[0]
            string szSection = "Line_RectLeft";
            if (opExtractLine.Regions.Count > 0)
            {
                m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[0]).CenterX));
                m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[0]).CenterY));
                m_INIfile.WriteValue(szSection, "Width", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[0]).SideXLength));
                m_INIfile.WriteValue(szSection, "Height", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[0]).SideYLength));
            }


            szSection = "Line_RectRight";
            if (opExtractLine.Regions.Count > 1)
            {
                m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[1]).CenterX));
                m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[1]).CenterY));
                m_INIfile.WriteValue(szSection, "Width", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[1]).SideXLength));
                m_INIfile.WriteValue(szSection, "Height", Convert.ToString(((CogRectangleAffine)opExtractLine.Regions[1]).SideYLength));
            }

            for (int i = 0; i < 2; i++)
            {
                szSection = "Point_Rect" + i;
                //m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(Point_Rect[i].CenterX));
                //m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(Point_Rect[i].CenterY));
                //m_INIfile.WriteValue(szSection, "Width", Convert.ToString(Point_Rect[i].SideXLength));
                //m_INIfile.WriteValue(szSection, "Height", Convert.ToString(Point_Rect[i].SideYLength));
                m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(((CogRectangleAffine)opExtractPoint[i].Regions[0]).CenterX));
                m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(((CogRectangleAffine)opExtractPoint[i].Regions[0]).CenterY));
                m_INIfile.WriteValue(szSection, "Width", Convert.ToString(((CogRectangleAffine)opExtractPoint[i].Regions[0]).SideXLength));
                m_INIfile.WriteValue(szSection, "Height", Convert.ToString(((CogRectangleAffine)opExtractPoint[i].Regions[0]).SideYLength));
            }

            return true;

        }

       

        //public bool Run(ICogImage rangeImage, CogRecordDisplay display)
        public override bool Run(ICogImage rangeImage, CogDisplay display = null)
        {
            bool bRet = false;

            if (m_bUse == false)
            {
                return true;
            }

            if (rangeImage == null)
            {
                return false;
            }
            
            if (rangeImage.ToString() != "Cognex.VisionPro.CogImage16Range")
            {
                return false;
            }

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Fixture값 적용
            base.Run(rangeImage, display);
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


            m_csTool.InputImage =rangeImage;

            // Copy it to the Cross Section tool.
            //m_csTool.RunParams.ProfileParams.Region = (CogRectangleAffine)m_SearchRegion;
            m_csTool.RunParams.ProfileParams.Region = (CogRectangleAffine)m_NewFixtureRegion;                  // Fixture 적용한 영역

            // Run the Cross Section tool
            m_csTool.Run();

            if (m_nMethod == 0)
            {
                if (LineToPoint.Status.ToString() == "Passed" || LineToPoint.Status.ToString() == "FailedTolerance")
                {
                    // Line to point  distance
                    m_fDistance = LineToPoint.Distance;
                }
                else
                {
                    m_fDistance = -1;
                }
            }
            else
            {
                if (PointToPoint.Status.ToString() == "Passed" || PointToPoint.Status.ToString() == "FailedTolerance")
                {
                    m_fDistance = PointToPoint.Distance;
                }
                else
                {
                    m_fDistance = -1;
                }
            }


            if (m_fDistance > m_fTolerance_Min && m_fDistance < m_fTolerance_Max)
            {
                bRet = true;
            }

            if (display != null)
            {
                //m_pixelMapTool.InputImage = rangeImage;
                //m_pixelMapTool.Run();

                //CogImage8Grey greyImage = m_pixelMapTool.OutputImage as CogImage8Grey;
                //greyImage.SelectedSpaceName = "#";

                //display.Image = greyImage;

                // Update profile display
                ICogRecord record = m_csTool.CreateLastRunRecord();

                if (record != null)
                {
                    if (record.SubRecords[0] != null)
                    {

                        ((CogRecordDisplay)display).Record = record.SubRecords[0];
                        display.Fit(true);
                    }
                }

                m_Label.SelectedSpaceName = "#";
                m_Label.X = m_csTool.RunParams.ProfileParams.Region.CenterX;
                m_Label.Y = m_csTool.RunParams.ProfileParams.Region.CenterY + 200;
                m_Label.Text = "d = " + m_fDistance.ToString("0.00") + " (" + m_fTolerance_Min.ToString("0.00") + "~" + m_fTolerance_Max.ToString("0.00") + ")";

                if (bRet == true)
                {
                    m_Label.Color = CogColorConstants.Green;
                    ((CogRectangleAffine)m_NewFixtureRegion).Color = CogColorConstants.Green;
                }
                else
                {
                    m_Label.Color = CogColorConstants.Red;
                    ((CogRectangleAffine)m_NewFixtureRegion).Color = CogColorConstants.Red;
                }

                m_NewFixtureRegion.SelectedSpaceName = "#";
                display.StaticGraphics.Add((ICogGraphic)m_NewFixtureRegion, null);
                display.StaticGraphics.Add(m_Label, null);


                


            }

            return bRet;
        }

        public void ShowResultGraph(CogDisplay display)
        {
            if (display != null)
            {
                // Update profile display
                ICogRecord record = m_csTool.CreateLastRunRecord();

                if (record != null)
                {
                    if (record.SubRecords.Count > 1)
                    {
                        ((CogRecordDisplay)display).Record = m_csTool.CreateLastRunRecord().SubRecords[1];
                        display.Fit(true);
                    }
                }

            }
        }

        public void View3D(Cog3DDisplayV2WF display3D, CogImage16Range rangeImage)
        {
            if (display3D != null)
            {
                display3D.Clear();

                //create graphic wrapper for the range image with its grey overlay
                Cog3DRangeImageGraphic rImgG = new Cog3DRangeImageGraphic(rangeImage);

                //add it to the display
                display3D.Add(rImgG);
                display3D.ResetView();
                display3D.FitView();
            }
        }
    }
}