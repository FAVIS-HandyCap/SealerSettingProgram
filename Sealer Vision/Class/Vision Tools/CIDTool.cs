using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Cognex.VisionPro;
//using Cognex.VisionPro.TwoDSymbol;
using Cognex.VisionPro.ID;
using Cognex.VisionPro.Display;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace FAVIS
{
    public class CIDTool : CTool
    {
        public enum ID_TYPE
        {
            BARCODE,
            DATA_MATRIX,
            QR
        }

        private const int MAX_ID = 10;
     
        ////////// Define Cog Tool related on Blob ////////////////////
        private CogIDTool Tool = new CogIDTool();
        public CogRectangleAffine SearchRegion = new CogRectangleAffine();

        public int m_nDecodedStringCodePage;   // 0:ANSILatin1, 1:Japaness, 2:Korean, 3:Simplified Chinese
        public int m_nNumberToFind;

        public int m_nFindedNumber;
        public string[] m_strResult = new string[MAX_ID];

        public CogIDResult[] m_IDResult = new CogIDResult[MAX_ID];

        public ID_TYPE m_TypeOfID;

        public CIDTool()
        {

            m_nToolType = TOOL_TYPE.ID;

            m_TypeOfID = ID_TYPE.BARCODE;

            Init();

            m_bOKCondition = true;
        }

        public CIDTool(string strName)
        {
            m_nToolType = TOOL_TYPE.ID;

            m_TypeOfID = ID_TYPE.BARCODE;

            m_strName = strName;

            Init();

            m_bOKCondition = true;

        }

        public void Set_TypeOfID(ID_TYPE enumType)
        {
            Tool.RunParams.DataMatrix.Enabled = false;
            Tool.RunParams.QRCode.Enabled = false;
            Tool.RunParams.Code128.Enabled = false;  
            Tool.RunParams.UpcEan.Enabled = false;   
            Tool.RunParams.Code39.Enabled = false;   
            Tool.RunParams.Code93.Enabled = false;   
            Tool.RunParams.I2Of5.Enabled = false;
            Tool.RunParams.Codabar.Enabled = false;
            Tool.RunParams.Pharmacode.Enabled = false;
            Tool.RunParams.DataBar.Enabled = false;
            Tool.RunParams.PDF417.Enabled = false;   
            Tool.RunParams.EANUCCComposite.Enabled = false;
            Tool.RunParams.Postnet.Enabled = false;
            Tool.RunParams.Planet.Enabled = false;
            Tool.RunParams.FourState.Enabled = false;

            //Symbology
            if (m_TypeOfID == ID_TYPE.DATA_MATRIX)
            {

                Tool.RunParams.DataMatrix.Enabled = true;
            }
            else if (m_TypeOfID == ID_TYPE.QR)
            {
                Tool.RunParams.QRCode.Enabled = true;
            }
            else
            {
                Tool.RunParams.Code128.Enabled = true;  //true
                Tool.RunParams.UpcEan.Enabled = true;   //true
                Tool.RunParams.Code39.Enabled = true;   //true
                Tool.RunParams.Code93.Enabled = true;   //true
                Tool.RunParams.I2Of5.Enabled = false;
                Tool.RunParams.Codabar.Enabled = false;
                Tool.RunParams.Pharmacode.Enabled = false;
                Tool.RunParams.DataBar.Enabled = false;
                Tool.RunParams.PDF417.Enabled = true;   //true
                Tool.RunParams.EANUCCComposite.Enabled = false;
                Tool.RunParams.Postnet.Enabled = false;
                Tool.RunParams.Planet.Enabled = false;
                Tool.RunParams.FourState.Enabled = false;
            }
        }


        public void Init()
        {
            Tool.Region = SearchRegion;

            SearchRegion.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
            SearchRegion.Interactive = true;

            // Setup ID run parameters
            Tool.RunParams.ProcessingMode = CogIDProcessingModeConstants.IDMax;
            Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.ANSILatin1;
                        
            Tool.RunParams.NumToFind = 1;

            Set_TypeOfID(m_TypeOfID);
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Load Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        public override bool LoadParam()
        {
   
            string szResult;


            //////////////////////////////////////////////////////////////////////////////////////////////////////
            base.LoadParam();
            //////////////////////////////////////////////////////////////////////////////////////////////////////

            // Type of ID
            szResult = m_INIfile.ReadValue("ID", "TypeOfID");

            if (szResult != "")
            {
                m_TypeOfID = (ID_TYPE)(Convert.ToInt32(szResult));
                Set_TypeOfID(m_TypeOfID);
            }
            else
            {
                m_TypeOfID = ID_TYPE.BARCODE;
            }
           

            // Processing mode
            szResult = m_INIfile.ReadValue("ID", "ProcessingMode");

            if (szResult != "")
            {
                //Tool.RunParams.ProcessingMode = (CogIDProcessingModeConstants)(Convert.ToInt32(szResult));
                Tool.RunParams.ProcessingMode = CogIDProcessingModeConstants.IDMax;
            }
            else
            {
                Tool.RunParams.ProcessingMode = CogIDProcessingModeConstants.IDMax;
            }

            // Decoded String Code Page
            szResult = m_INIfile.ReadValue("ID", "DecodedStringCodePage");

            if (szResult != "")
            {

                Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.ANSILatin1;

                //Tool.RunParams.DecodedStringCodePage = (CogIDCodePageConstants)(Convert.ToInt32(szResult));

                if (Tool.RunParams.DecodedStringCodePage == CogIDCodePageConstants.ANSILatin1)
                {
                    m_nDecodedStringCodePage = 0;
                }
                else if (Tool.RunParams.DecodedStringCodePage == CogIDCodePageConstants.Japanese)
                {
                    m_nDecodedStringCodePage = 1;
                }
                else if (Tool.RunParams.DecodedStringCodePage == CogIDCodePageConstants.Korean)
                {
                    m_nDecodedStringCodePage = 2;
                }
                else if (Tool.RunParams.DecodedStringCodePage == CogIDCodePageConstants.SimplifiedChinese)
                {
                    m_nDecodedStringCodePage = 3;
                }

            }
            else
            {
                Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.ANSILatin1;
            }

            // Number to find
            szResult = m_INIfile.ReadValue("ID", "NumToFind");
            if (szResult != "")
            {
                m_nNumberToFind = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nNumberToFind = 1;
            }

            return true;
        }


        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Save Pattern Parameter
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        //public void Save_Param(string strPath)
        public override bool SaveParam()
        {
            base.SaveParam();

            m_INIfile.WriteValue("ID", "TypeOfID", Convert.ToString(Convert.ToInt32(m_TypeOfID)));
            m_INIfile.WriteValue("ID", "ProcessingMode", Convert.ToString( Convert.ToInt32(Tool.RunParams.ProcessingMode)) );
            m_INIfile.WriteValue("ID", "DecodedStringCodePage", Convert.ToString( m_nDecodedStringCodePage) );
            m_INIfile.WriteValue("ID", "NumToFind", Convert.ToString(m_nNumberToFind));

            return true;
        }




        //-----------------------------------------------------------------------------------------------------------------------------------------------
        // Execute
        //-----------------------------------------------------------------------------------------------------------------------------------------------
        #region ID Tool 실행
        public override bool Run(ICogImage image, CogDisplay display = null)
        {
            m_nFindedNumber = 0;

            if (m_bUse == false)
            {
                return true;
            }

            for (int i = 0; i < MAX_ID; i++)
            {
                m_strResult[i] = "";
            }
                

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Fixture값 적용
            base.Run(image, display);
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    

            if (m_nDecodedStringCodePage == 0)
            {
                Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.ANSILatin1;
            }
            else if (m_nDecodedStringCodePage == 1)
            {
                Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.Japanese;
            }
            else if (m_nDecodedStringCodePage == 2)
            {
                Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.Korean;
            }
            else if (m_nDecodedStringCodePage == 3)
            {
                Tool.RunParams.DecodedStringCodePage = CogIDCodePageConstants.SimplifiedChinese;
            }

            Tool.RunParams.NumToFind = m_nNumberToFind;
            Tool.InputImage = image;
            Tool.Region = m_NewFixtureRegion;


            // 툴 실행
            Tool.Run();


            if (Tool.RunStatus.Result != CogToolResultConstants.Error && Tool.Results != null)
            {

 
                m_nFindedNumber = Tool.Results.Count;

                if (m_nFindedNumber > MAX_ID)
                {
                    m_nFindedNumber = MAX_ID;
                }

                for (int i = 0; i < m_nFindedNumber; i++)
                {
                    // ID 툴 결과
                    m_IDResult[i] = Tool.Results[i];

                    if (Tool.Results[i].DecodedData != null)
                    {
                        m_strResult[i] = Tool.Results[i].DecodedData.DecodedString;

                        CogCompositeShape m_ResultGraphic = new CogCompositeShape();
                        m_ResultGraphic = Tool.Results[i].CreateResultGraphics(CogIDResultGraphicConstants.All);

                        CogGraphicLabel label = new CogGraphicLabel();
                        label.Text = m_strResult[i];
                        label.X = Tool.Results[i].CenterX;  // -(Tool.Results[i].PixelPerModule / 2);
                        label.Y = Tool.Results[i].CenterY;
                        label.Color = CogColorConstants.Green;

                        if (display != null)
                        {
                            display.StaticGraphics.Add(m_ResultGraphic, null);
                            display.StaticGraphics.Add(label, null);
                        }
                    }
                }
            }

            if (m_nFindedNumber <= 0)
            {
                if (display != null)
                {
                    CogRectangleAffine rect = new CogRectangleAffine((CogRectangleAffine)m_NewFixtureRegion);

                    rect.Color = CogColorConstants.Red;

                    display.StaticGraphics.Add((ICogGraphic)rect, null);
                }

                return false;
            }

            return true;
        }
        #endregion


    }
}
