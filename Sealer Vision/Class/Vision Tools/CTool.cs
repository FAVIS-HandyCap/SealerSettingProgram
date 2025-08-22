// 최종 수정 날짜 : 2018.08.16
// 내용 : 1. Polygon Region 추가

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

using Cognex.VisionPro;
using Cognex.VisionPro.Display;

namespace FAVIS
{
    public class CDisplayString
    {
        public string Text;
        public double sx;
        public double sy;
        public int FontSize;
        //public CogColorConstants color;

        public CDisplayString()
        {
            Text = "";
            sx = 50;
            sy = 50;
            FontSize = 13;
            //color = CogColorConstants.Yellow;
        }
    }

    public class CTool : ICloneable
    {
        protected int m_nParentModelGroup;
        protected string m_strParentModel;
        protected string m_strParentInspect;
        protected int m_nToolID;

        public int m_nToolType; // 0:pattern, 1:blob, 2:caliper ....

        public bool m_bCommon;  // true:common, false:indivisual

        public bool m_bUse;
        public string m_strName;


        // Fixture Name
        public string m_strFixture_X;
        public string m_strFixture_Y;
        public string m_strFixture_Angle;

        public double m_fOriginX, m_fOriginY;                   // 툴의 Origion 좌표
        public double m_fDistFromOriginX, m_fDistFromOriginY;   // 툴의 Origin좌표와 차이
        public double m_fFixtDistX, m_fFixtDistY;               // 적용될 픽스쳐 값

        public string m_strInputImageTool;      // for input image 
        public string m_strInputStringTool;     // for input string 

        public PointF m_ptResult;         // 패턴툴, 블럽툴, 캘리퍼툴 등 결과가 좌표인 경우 여기에 저장(Distance tool에서 사용)

        public bool m_bLastResult;              // 최근 실행 결과값

        // 검사영역
        //===========================================
        //= if mn_SearchRegionType_Blob = 0 than
        //= Rectangle
        //= if mn_SearchRegionType_Blob = 1 than
        //= Circlare Anulus
        //===========================================
        public int m_nSearchRegionType;
        public ICogRegion m_SearchRegion;
        public CogRectangleAffine m_RegionRect = new CogRectangleAffine();
        public CogCircularAnnulusSection m_RegionAnulus = new CogCircularAnnulusSection();
        public CogPolygon m_RegionPoly = new CogPolygon();

        public ICogRegion m_NewFixtureRegion;




        public bool m_bOKCondition; // false => 찾으면 NG 

        public string m_strConfigPath; //설정파일 경로

        public CINIFile m_INIfile = new CINIFile();

        public bool m_bDisplay = true;

        // 읽은 정보를 PLC에 써야 할때 사용(ID tool, OCV tool)
        public bool m_bWriteResult_ToPLC;
        public int m_nTag_ToWrite;
        public int m_nStartIndex_ToWrite;
        public int m_nTagLength_ToWrite;


        // 표현하고 싶은 string
        public CDisplayString m_DisplayString = new CDisplayString();

        public string m_strResultString_To_Display = "";  // Tool마다 다른 결과

        public string m_strOutputString_Result = ""; // ID Tool, OCV Tool, Dataman Tool 등의 읽은 데이터

        public bool m_bForcedOK = false;

        public bool m_bApply;  // 설정이 변함

        public ICogImage m_OutputImage = null;

        public CLog m_Log = new CLog();

        // Lable Text
        protected CogGraphicLabel m_ResultLabel = new CogGraphicLabel();
        //protected double m_fLabelSx;
        //protected double m_fLabelSy;
        //protected int m_nFontSize;
        //protected CogColorConstants m_nLableColor;    

        public CTool()
        {
            m_nToolID = CONSTANT.NOT_DEFINE;

            m_bUse = true;

            Init();
        }

        public CTool(string sName)
        {
            m_strName = sName;

            m_bUse = true;

            Init();
        }

        //public CTool(int id)
        //{
        //    m_nToolID = id;

        //    m_bUse = true;

        //    Init();
        //}

        public object Clone()
        {
            return this;
        }

        public int GetToolType()
        {
            return m_nToolType; // 0:pattern, 1:blob, 2:caliper ....
        }

        public void SetParentModel(string strModel)
        {
            m_strParentModel = strModel;
        }

        public string GetParentModel()
        {
            return m_strParentModel;
        }

        public void SetParentInspect(string strInspect)
        {
            m_strParentInspect = strInspect;
        }

        public string GetParentInspect()
        {
            return m_strParentInspect;
        }

        public void SetID(int id)
        {
            m_nToolID = id;
        }

        public int GetID()
        {
            return m_nToolID;
        }

        public void SetName(string strName)
        {
            m_strName = strName;
        }

        public string GetName()
        {
            return m_strName;
        }


        public void SetUse(bool bUse)
        {
            m_bUse = bUse;
        }

        public bool IsUsed()
        {
            return m_bUse;
        }



        public void Init()
        {

            m_nParentModelGroup = CONSTANT.NOT_DEFINE;
            m_strParentModel = "";
            m_strParentInspect = "";

            m_strFixture_X = "";
            m_strFixture_Y = "";
            m_strFixture_Angle = "";

            m_bOKCondition = true;



            m_RegionRect.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
            m_RegionRect.Interactive = true;

            m_RegionAnulus.GraphicDOFEnable = CogCircularAnnulusSectionDOFConstants.All;
            m_RegionAnulus.Interactive = true;

            m_RegionPoly.GraphicDOFEnable = CogPolygonDOFConstants.All;
            m_RegionPoly.Interactive = true;

            m_RegionPoly.NumVertices = 0;
            m_RegionPoly.AddVertex(100, 100, -1);
            m_RegionPoly.AddVertex(150, 100, -1);
            m_RegionPoly.AddVertex(300, 100, -1);
            m_RegionPoly.AddVertex(300, 160, -1);
            m_RegionPoly.AddVertex(150, 160, -1);
            m_RegionPoly.AddVertex(100, 160, -1);

            m_RegionAnulus.CenterX = 400;
            m_RegionAnulus.CenterY = 400;
            m_RegionAnulus.Radius = 300;
            m_RegionAnulus.RadialScale = 0.5;
            m_RegionAnulus.AngleStart = 0;
            m_RegionAnulus.AngleSpan = 360;

            m_nSearchRegionType = 0;
            m_SearchRegion = m_RegionRect;

            m_SearchRegion.SelectedSpaceName = "#";

            // Label
            //m_fLabelSx = CONSTANT.NOT_DEFINE;
            //m_fLabelSy = CONSTANT.NOT_DEFINE;
            //m_nFontSize = CONSTANT.NOT_DEFINE;
            //m_nLableColor = CogColorConstants.Cyan;

            m_ResultLabel.Visible = true;
            //'favResultLabel_Area.Font.Name = "Arial"
            m_ResultLabel.Alignment = CogGraphicLabelAlignmentConstants.TopLeft;
            //favResultLabel_Area.Font.Size = 10;
            //favResultLabel_Area.Font.Bold = true;

            m_ResultLabel.Font = new Font("Arial", 12, FontStyle.Bold);

            m_DisplayString.FontSize = 12;
            m_DisplayString.sx = CONSTANT.NOT_DEFINE;
            m_DisplayString.sy = CONSTANT.NOT_DEFINE;
        }

        public void SetConfigPath(string path)
        {
            m_strConfigPath = path;
        }

        public void SetRegionType(int nType)
        {
            m_nSearchRegionType = nType;

            if (m_nSearchRegionType == 0) // Rectangle
            {
                // 인터페이스에 연결
                m_SearchRegion = m_RegionRect;
            }
            else if (m_nSearchRegionType == 1)
            {
                m_SearchRegion = m_RegionAnulus;
            }
            else if (m_nSearchRegionType == 2)
            {
                m_SearchRegion = m_RegionPoly;
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Load Tool Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        #region Load_Param
        public virtual bool LoadParam()
        {


            if (m_strConfigPath == null)
            {
                m_strConfigPath = Application.StartupPath + "\\CONFIG\\MODEL\\" + m_strParentModel + "\\" + m_strParentInspect + "\\" + m_strName;
            }

            string strPath = m_strConfigPath + "\\" + "ToolParam.ini";

            m_INIfile.set_INI_Path(strPath);

            string szResult;
            string szSection = "COMMON";

            // 파일 업데이트 여부를 알기위해
            szResult = m_INIfile.ReadValue("COMMON", "bApply");

            if (szResult != "")
            {
                m_bApply = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bApply = false;
            }

            // m_bUse
            szResult = m_INIfile.ReadValue(szSection, "bUse");

            if (szResult != "")
            {
                m_bUse = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bUse = false;
            }

            // Forced OK
            szResult = m_INIfile.ReadValue(szSection, "ForcedOK");

            if (szResult != "")
            {
                m_bForcedOK = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bForcedOK = false;

                m_INIfile.WriteValue(szSection, "ForcedOK", m_bForcedOK.ToString());
            }

            szResult = m_INIfile.ReadValue(szSection, "bDisplay");

            if (szResult != "")
            {
                m_bDisplay = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bDisplay = true;
            }

            // m_bOKCondition
            szResult = m_INIfile.ReadValue(szSection, "bOKCondition");

            if (szResult != "")
            {
                m_bOKCondition = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bOKCondition = true;
            }

            // m_nSearchRegionType
            szResult = m_INIfile.ReadValue(szSection, "RegionType");

            if (szResult != "")
            {
                m_nSearchRegionType = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nSearchRegionType = 0;    // 0:rectangle, 1:anulus
            }


            // m_SearchRegion
            if (m_nSearchRegionType == 0) // Rectangle
            {
                // 인터페이스에 연결
                m_SearchRegion = m_RegionRect;

                szResult = m_INIfile.ReadValue("SERACH_REGION_RECT", "CenterX");
                if (szResult != "")
                {
                    m_RegionRect.CenterX = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionRect.CenterX = 500;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_RECT", "CenterY");
                if (szResult != "")
                {
                    m_RegionRect.CenterY = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionRect.CenterY = 500;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_RECT", "Width");
                if (szResult != "")
                {
                    m_RegionRect.SideXLength = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionRect.SideXLength = 200;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_RECT", "Height");
                if (szResult != "")
                {
                    m_RegionRect.SideYLength = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionRect.SideYLength = 200;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_RECT", "Rotation");
                if (szResult != "")
                {
                    m_RegionRect.Rotation = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionRect.Rotation = 0;
                }

            }
            else if (m_nSearchRegionType == 1)  // Anulus
            {
                // 인터페이스에 연결
                m_SearchRegion = m_RegionAnulus;

                szResult = m_INIfile.ReadValue("SERACH_REGION_ANULUS", "CenterX");
                if (szResult != "")
                {
                    m_RegionAnulus.CenterX = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionAnulus.CenterX = 300;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_ANULUS", "CenterY");
                if (szResult != "")
                {
                    m_RegionAnulus.CenterY = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionAnulus.CenterY = 300;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_ANULUS", "Radius");
                if (szResult != "")
                {
                    m_RegionAnulus.Radius = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionAnulus.Radius = 100;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_ANULUS", "RadialScale");
                if (szResult != "")
                {
                    m_RegionAnulus.RadialScale = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionAnulus.RadialScale = 0.5; ;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_ANULUS", "AngleStart");
                if (szResult != "")
                {
                    m_RegionAnulus.AngleStart = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionAnulus.AngleStart = 0;
                }

                szResult = m_INIfile.ReadValue("SERACH_REGION_ANULUS", "AngleSpan");
                if (szResult != "")
                {
                    m_RegionAnulus.AngleSpan = (Convert.ToDouble(szResult));
                }
                else
                {
                    m_RegionAnulus.AngleSpan = 360;
                }

            }
            else if (m_nSearchRegionType == 2)  // Polygon
            {
                // 인터페이스에 연결
                m_SearchRegion = m_RegionPoly;

                m_RegionPoly.NumVertices = 0;

                szResult = m_INIfile.ReadValue("SERACH_REGION_POLY", "Num_Vertex");

                if (szResult != "")
                {
                    int nCount = (Convert.ToInt32(szResult));

                    string szKey;
                    double x = 0, y = 0;
                    for (int i = 0; i < nCount; i++)
                    {
                        szKey = "X_" + i;
                        szResult = m_INIfile.ReadValue("SERACH_REGION_POLY", szKey);

                        if (szResult != "")
                        {
                            x = (Convert.ToDouble(szResult));
                        }
                        else
                        {
                            if (i == 0) x = 100;
                            else if (i == 1) x = 150;
                            else if (i == 2) x = 300;
                            else if (i == 3) x = 300;
                            else if (i == 4) x = 150;
                            else if (i == 5) x = 100;
                        }

                        szKey = "Y_" + i;
                        szResult = m_INIfile.ReadValue("SERACH_REGION_POLY", szKey);

                        if (szResult != "")
                        {
                            y = (Convert.ToDouble(szResult));
                        }
                        else
                        {
                            if (i == 0) y = 100;
                            else if (i == 1) y = 100;
                            else if (i == 2) y = 100;
                            else if (i == 3) y = 160;
                            else if (i == 4) y = 160;
                            else if (i == 5) y = 160;
                        }

                        m_RegionPoly.AddVertex(x, y, -1);
                    }

                }
                else
                {
                    m_RegionPoly.NumVertices = 0;

                    m_RegionPoly.AddVertex(100, 100, -1);
                    m_RegionPoly.AddVertex(150, 100, -1);
                    m_RegionPoly.AddVertex(300, 100, -1);
                    m_RegionPoly.AddVertex(300, 160, -1);
                    m_RegionPoly.AddVertex(150, 160, -1);
                    m_RegionPoly.AddVertex(100, 160, -1);
                }

            }



            // m_fOriginX
            szResult = m_INIfile.ReadValue("ORIGIN", "X");

            if (szResult != "")
            {
                m_fOriginX = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fOriginX = 0;
            }

            // m_fOriginY
            szResult = m_INIfile.ReadValue("ORIGIN", "Y");

            if (szResult != "")
            {
                m_fOriginY = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fOriginY = 0;
            }

            // m_strFixture_X
            szResult = m_INIfile.ReadValue("Fixture", "X");

            if (szResult != "")
            {
                m_strFixture_X = szResult;
            }
            else
            {
                m_strFixture_X = "";
            }

            // m_strFixture_Y
            szResult = m_INIfile.ReadValue("Fixture", "Y");

            if (szResult != "")
            {
                m_strFixture_Y = szResult;
            }
            else
            {
                m_strFixture_Y = "";
            }

            // Convert Input Image tool
            szResult = m_INIfile.ReadValue("InputImage", "Name");

            if (szResult != "")
            {
                m_strInputImageTool = szResult;
            }
            else
            {
                m_strInputImageTool = "Original";
            }

            // Input String
            szResult = m_INIfile.ReadValue("InputString", "Name");

            if (szResult != "")
            {
                m_strInputStringTool = szResult;
            }
            else
            {
                m_strInputStringTool = "";
            }


            //Write result to PLC tag;
            szResult = m_INIfile.ReadValue("WRITE_DATA", "bUse");

            if (szResult != "")
            {
                m_bWriteResult_ToPLC = Convert.ToBoolean(szResult);
            }
            else
            {
                m_bWriteResult_ToPLC = false;
            }

            //Tag index;
            szResult = m_INIfile.ReadValue("WRITE_DATA", "WriteTag");
            try
            {
                if (szResult != "")
                {
                    m_nTag_ToWrite = Convert.ToUInt16(szResult);
                }
                else
                {
                    m_nTag_ToWrite = -1;
                }
            }
            catch
            {
                m_nTag_ToWrite = -1;
            }

            //StartIndex;
            szResult = m_INIfile.ReadValue("WRITE_DATA", "StartIndex");

            if (szResult != "")
            {
                m_nStartIndex_ToWrite = Convert.ToInt32(szResult);
            }
            else
            {
                m_nStartIndex_ToWrite = 0;
            }

            //TagLength;
            szResult = m_INIfile.ReadValue("WRITE_DATA", "TagLength");

            if (szResult != "")
            {
                m_nTagLength_ToWrite = Convert.ToInt32(szResult);
            }
            else
            {
                m_nTagLength_ToWrite = 1;
            }



            // Display String (text)
            szResult = m_INIfile.ReadValue("DISPLAY_STRING", "Text");

            if (szResult != "")
            {
                m_DisplayString.Text = szResult;
            }
            else
            {
                m_DisplayString.Text = "";

                m_INIfile.WriteValue("DISPLAY_STRING", "Text", "");
            }

            // Display String (sx)
            szResult = m_INIfile.ReadValue("DISPLAY_STRING", "Sx");

            if (szResult != "")
            {
                m_DisplayString.sx = Convert.ToInt32(szResult);
            }
            else
            {
                m_DisplayString.sx = CONSTANT.NOT_DEFINE;

                m_INIfile.WriteValue("DISPLAY_STRING", "Sx", m_DisplayString.sy.ToString());
            }

            // Display String (sy)
            szResult = m_INIfile.ReadValue("DISPLAY_STRING", "Sy");

            if (szResult != "")
            {
                m_DisplayString.sy = Convert.ToInt32(szResult);
            }
            else
            {
                m_DisplayString.sy = CONSTANT.NOT_DEFINE;

                m_INIfile.WriteValue("DISPLAY_STRING", "Sy", m_DisplayString.sy.ToString());
            }

            // Display String (FontSize)
            szResult = m_INIfile.ReadValue("DISPLAY_STRING", "FontSize");

            if (szResult != "")
            {
                m_DisplayString.FontSize = Convert.ToInt32(szResult);
            }
            else
            {
                m_DisplayString.FontSize = 13;

                m_INIfile.WriteValue("DISPLAY_STRING", "FontSize", m_DisplayString.FontSize.ToString());
            }



            return true;
        }
        #endregion

        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Save Tool Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        #region Save_Param
        public virtual bool SaveParam()
        {
            //if (m_strParentModel == "" || m_strParentInspect == "" || m_strName == "")
            //{
            //    return false;
            //}

            string strPath = m_strConfigPath + "\\" + "ToolParam.ini";

            m_INIfile.set_INI_Path(strPath);

            string szSection = "COMMON";

            m_INIfile.WriteValue(szSection, "bUse", Convert.ToString(m_bUse));

            m_INIfile.WriteValue(szSection, "bDisplay", Convert.ToString(m_bDisplay));

            m_INIfile.WriteValue(szSection, "bOKCondition", Convert.ToString(m_bOKCondition));

            m_INIfile.WriteValue(szSection, "RegionType", Convert.ToString(m_nSearchRegionType));

            if (m_nSearchRegionType == 0)
            {
                szSection = "SERACH_REGION_RECT";

                m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(m_RegionRect.CenterX));
                m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(m_RegionRect.CenterY));
                m_INIfile.WriteValue(szSection, "Width", Convert.ToString(m_RegionRect.SideXLength));
                m_INIfile.WriteValue(szSection, "Height", Convert.ToString(m_RegionRect.SideYLength));
                m_INIfile.WriteValue(szSection, "Rotation", Convert.ToString(m_RegionRect.Rotation));
            }
            else if (m_nSearchRegionType == 1)
            {
                szSection = "SERACH_REGION_ANULUS";

                m_INIfile.WriteValue(szSection, "CenterX", Convert.ToString(m_RegionAnulus.CenterX));
                m_INIfile.WriteValue(szSection, "CenterY", Convert.ToString(m_RegionAnulus.CenterY));
                m_INIfile.WriteValue(szSection, "Radius", Convert.ToString(m_RegionAnulus.Radius));
                m_INIfile.WriteValue(szSection, "RadialScale", Convert.ToString(m_RegionAnulus.RadialScale));
                m_INIfile.WriteValue(szSection, "AngleStart", Convert.ToString(m_RegionAnulus.AngleStart));
                m_INIfile.WriteValue(szSection, "AngleSpan", Convert.ToString(m_RegionAnulus.AngleSpan));
            }
            else if (m_nSearchRegionType == 2)
            {
                szSection = "SERACH_REGION_POLY";

                m_INIfile.WriteValue(szSection, "Num_Vertex", m_RegionPoly.NumVertices.ToString());

                int nCount = m_RegionPoly.NumVertices;

                string szKey;
                for (int i = 0; i < nCount; i++)
                {
                    szKey = "X_" + i;
                    m_INIfile.WriteValue(szSection, szKey, m_RegionPoly.GetVertexX(i).ToString());

                    szKey = "Y_" + i;
                    m_INIfile.WriteValue(szSection, szKey, m_RegionPoly.GetVertexY(i).ToString());
                }

            }

            m_INIfile.WriteValue("ORIGIN", "X", Convert.ToString(m_fOriginX));
            m_INIfile.WriteValue("ORIGIN", "Y", Convert.ToString(m_fOriginY));

            m_INIfile.WriteValue("Fixture", "X", Convert.ToString(m_strFixture_X));
            m_INIfile.WriteValue("Fixture", "Y", Convert.ToString(m_strFixture_Y));

            m_INIfile.WriteValue("InputImage", "Name", m_strInputImageTool);
            m_INIfile.WriteValue("InputString", "Name", m_strInputStringTool);

            //WriteTag;
            m_INIfile.WriteValue("WRITE_DATA", "bUse", m_bWriteResult_ToPLC.ToString());

            //Tag index;
            m_INIfile.WriteValue("WRITE_DATA", "WriteTag", m_nTag_ToWrite.ToString());

            //StartIndex;
            m_INIfile.WriteValue("WRITE_DATA", "StartIndex", m_nStartIndex_ToWrite.ToString());

            //TagLength;
            m_INIfile.WriteValue("WRITE_DATA", "TagLength", m_nTagLength_ToWrite.ToString());


            // Display string
            m_INIfile.WriteValue("DISPLAY_STRING", "Text", m_DisplayString.Text);
            m_INIfile.WriteValue("DISPLAY_STRING", "Sx", m_DisplayString.sx.ToString());
            m_INIfile.WriteValue("DISPLAY_STRING", "Sy", m_DisplayString.sy.ToString());
            m_INIfile.WriteValue("DISPLAY_STRING", "FontSize", m_DisplayString.FontSize.ToString());


            // 파일 업데이트 여부를 알기위해
            m_INIfile.WriteValue("COMMON", "bApply", Convert.ToString(m_bApply));

            return true;
        }
        #endregion


        public virtual void SetOrigin()
        {

        }

        public void SetOrigin(double dX, double dY)
        {
            m_fOriginX = dX;
            m_fOriginY = dY;
        }

        public virtual bool Run(ICogImage image, CogDisplay display = null)
        {
            CogRectangleAffine rect = new CogRectangleAffine(m_RegionRect);
            CogCircularAnnulusSection circle = new CogCircularAnnulusSection(m_RegionAnulus);

            // Fixture 값 적용
            if (m_nSearchRegionType == 0) // Rectangle
            {
                rect.CenterX = m_RegionRect.CenterX + m_fFixtDistX;
                rect.CenterY = m_RegionRect.CenterY + m_fFixtDistY;

                // 인터페이스에 연결
                m_NewFixtureRegion = rect;
            }
            else if (m_nSearchRegionType == 1)  // Anulus
            {
                circle.CenterX = m_RegionAnulus.CenterX + m_fFixtDistX;
                circle.CenterY = m_RegionAnulus.CenterY + m_fFixtDistY;

                // 인터페이스에 연결
                m_NewFixtureRegion = circle;
            }



            return true;
        }

        public void ApplyFixture()
        {
            // Fixture 값 적용

            if (m_nSearchRegionType == 0) // Rectangle
            {
                CogRectangleAffine rect = new CogRectangleAffine(m_RegionRect);

                rect.CenterX = m_RegionRect.CenterX + m_fFixtDistX;
                rect.CenterY = m_RegionRect.CenterY + m_fFixtDistY;

                // 인터페이스에 연결
                m_NewFixtureRegion = rect;
            }
            else if (m_nSearchRegionType == 1)  // Anulus
            {
                CogCircularAnnulusSection circle = new CogCircularAnnulusSection(m_RegionAnulus);

                circle.CenterX = m_RegionAnulus.CenterX + m_fFixtDistX;
                circle.CenterY = m_RegionAnulus.CenterY + m_fFixtDistY;

                // 인터페이스에 연결
                m_NewFixtureRegion = circle;
            }
            else if (m_nSearchRegionType == 2)  // Polygon
            {
                CogPolygon poly = new CogPolygon(m_RegionPoly);

                double New_X, New_Y;
                for (int i = 0; i < m_RegionPoly.NumVertices; i++)
                {
                    New_X = m_RegionPoly.GetVertexX(i) + m_fFixtDistX;
                    poly.SetVertexX(i, New_X);

                    New_Y = m_RegionPoly.GetVertexY(i) + m_fFixtDistY;
                    poly.SetVertexY(i, New_Y);
                }

                // 인터페이스에 연결
                m_NewFixtureRegion = poly;
            }

            m_ptResult.X = 0;
            m_ptResult.Y = 0;

            return;
        }



    }
}
