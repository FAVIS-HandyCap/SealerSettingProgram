using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Cognex.VisionPro;
using Cognex.VisionPro.ImageProcessing;
using Cognex.VisionPro.Display;

namespace FAVIS
{
    public class CColorConvertTool : CTool
    {


        private const int MAX_SUB_COLOR = 8;

        public CogRectangleAffine HistogramRegion = new CogRectangleAffine();

        public bool[] m_bUseSubColor = new bool[MAX_SUB_COLOR];

        public byte[] RedMax = new byte[MAX_SUB_COLOR];
        public byte[] RedMin = new byte[MAX_SUB_COLOR];

        public byte[] GreenMax = new byte[MAX_SUB_COLOR];
        public byte[] GreenMin = new byte[MAX_SUB_COLOR];

        public byte[] BlueMax = new byte[MAX_SUB_COLOR];
        public byte[] BlueMin = new byte[MAX_SUB_COLOR];


        public CogIPTwoImageMinMaxTool MinMaxTool = new CogIPTwoImageMinMaxTool();
        public CogIPOneImagePixelMap PixelMapOperator = new CogIPOneImagePixelMap();


        private CogImage8Grey[] RedImage = new CogImage8Grey[MAX_SUB_COLOR];
        private CogImage8Grey[] GreenImage = new CogImage8Grey[MAX_SUB_COLOR];
        private CogImage8Grey[] BlueImage = new CogImage8Grey[MAX_SUB_COLOR];

        private CogImage8Grey[] step_image = new CogImage8Grey[MAX_SUB_COLOR];

        private byte[] MyMap = new byte[256];

        public ICogImage OutputImage;

        public CColorConvertTool(string strName)
        {
            m_nToolType = TOOL_TYPE.COLOR_CONVERT;
            m_strName = strName;

            for (int i = 0; i < MAX_SUB_COLOR; i++)
            {
                RedImage[i] = new CogImage8Grey();
                GreenImage[i] = new CogImage8Grey();
                BlueImage[i] = new CogImage8Grey();

                step_image[i] = new CogImage8Grey();
            }

            HistogramRegion.GraphicDOFEnable = CogRectangleAffineDOFConstants.All;
            HistogramRegion.Interactive = true;
        }



        public override bool LoadParam()
        {
            string szResult;
            string szSection;

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.LoadParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////


            for (int i = 0; i < MAX_SUB_COLOR; i++)
            {
                szSection = "SubColor" + i;

                szResult = m_INIfile.ReadValue(szSection, "bUse");
                if (szResult != "")
                {
                    m_bUseSubColor[i] = (Convert.ToBoolean(szResult));
                }
                else
                {
                    m_bUseSubColor[i] = false;
                }

                //첫번째 컬러는 무조건 사용해야하므로
                m_bUseSubColor[0] = true;

                szResult = m_INIfile.ReadValue(szSection, "RedMax");
                if (szResult != "")
                {
                    RedMax[i] = (Convert.ToByte(szResult));
                }
                else
                {
                    RedMax[i] = 100;
                }

                szResult = m_INIfile.ReadValue(szSection, "RedMin");
                if (szResult != "")
                {
                    RedMin[i] = (Convert.ToByte(szResult));
                }
                else
                {
                    RedMin[i] = 0;
                }

                szResult = m_INIfile.ReadValue(szSection, "GreenMax");
                if (szResult != "")
                {
                    GreenMax[i] = (Convert.ToByte(szResult));
                }
                else
                {
                    GreenMax[i] = 100;
                }

                szResult = m_INIfile.ReadValue(szSection, "GreenMin");
                if (szResult != "")
                {
                    GreenMin[i] = (Convert.ToByte(szResult));
                }
                else
                {
                    GreenMin[i] = 0;
                }

                szResult = m_INIfile.ReadValue(szSection, "BlueMax");
                if (szResult != "")
                {
                    BlueMax[i] = (Convert.ToByte(szResult));
                }
                else
                {
                    BlueMax[i] = 100;
                }

                szResult = m_INIfile.ReadValue(szSection, "BlueMin");
                if (szResult != "")
                {
                    BlueMin[i] = (Convert.ToByte(szResult));
                }
                else
                {
                    BlueMin[i] = 0;
                }
            }

            return true;
        }

        public override bool SaveParam()
        {
            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.SaveParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////

            string szSection;

            for (int i = 0; i < MAX_SUB_COLOR; i++)
            {
                szSection = "SubColor" + i;

                m_INIfile.WriteValue(szSection, "bUse", Convert.ToString(m_bUseSubColor[i]));

                m_INIfile.WriteValue(szSection, "RedMax", Convert.ToString(RedMax[i]));
                m_INIfile.WriteValue(szSection, "RedMin", Convert.ToString(RedMin[i]));

                m_INIfile.WriteValue(szSection, "GreenMax", Convert.ToString(GreenMax[i]));
                m_INIfile.WriteValue(szSection, "GreenMin", Convert.ToString(GreenMin[i]));

                m_INIfile.WriteValue(szSection, "BlueMax", Convert.ToString(BlueMax[i]));
                m_INIfile.WriteValue(szSection, "BlueMin", Convert.ToString(BlueMin[i]));

            }

            return true;
        }


        private void InitializePixelMap(byte[] MapArray, byte min, byte max)
        {
            for (int i = 0; i < 256; i++)
            {
                if (i >= min && i <= max)
                {
                    MapArray[i] = 255;
                }
                else
                {
                    MapArray[i] = 0;
                }
            }

        }

        public CogImage8Grey ConvertImage(CogImage24PlanarColor cog_image)
        {
            int nCount = 0;

            for (int i = 0; i < MAX_SUB_COLOR; i++)
            {

                if (m_bUseSubColor[i] == true)
                {
                    InitializePixelMap(MyMap, RedMin[i], RedMax[i]);
                    PixelMapOperator.SetMap(MyMap);
                    RedImage[i] = (CogImage8Grey)PixelMapOperator.Execute(cog_image.GetPlane(CogImagePlaneConstants.Red), CogRegionModeConstants.AffineTransform, null);

                    InitializePixelMap(MyMap, GreenMin[i], GreenMax[i]);
                    PixelMapOperator.SetMap(MyMap);
                    GreenImage[i] = (CogImage8Grey)PixelMapOperator.Execute(cog_image.GetPlane(CogImagePlaneConstants.Green), CogRegionModeConstants.AffineTransform, null);

                    InitializePixelMap(MyMap, BlueMin[i], BlueMax[i]);
                    PixelMapOperator.SetMap(MyMap);
                    BlueImage[i] = (CogImage8Grey)PixelMapOperator.Execute(cog_image.GetPlane(CogImagePlaneConstants.Blue), CogRegionModeConstants.AffineTransform, null);

                    MinMaxTool.InputImageA = RedImage[i];
                    MinMaxTool.InputImageB = BlueImage[i];
                    MinMaxTool.RunParams.Operation = CogIPTwoImageMinMaxOperationConstants.Min;
                    MinMaxTool.Run();

                    MinMaxTool.InputImageA = MinMaxTool.OutputImage;
                    MinMaxTool.InputImageB = GreenImage[i];
                    MinMaxTool.RunParams.Operation = CogIPTwoImageMinMaxOperationConstants.Min;
                    MinMaxTool.Run();


                    step_image[nCount] = (CogImage8Grey)MinMaxTool.OutputImage;


                    nCount = nCount + 1;
                }
            }

            if (nCount == 0)
            {
                return null;
            }
            else if (nCount == 1)
            {
                return step_image[0];
            }
            else
            {
                for (int i = 0; i <= nCount - 2; i++)
                {
                    MinMaxTool.InputImageA = step_image[i];
                    MinMaxTool.InputImageB = step_image[i + 1];

                    MinMaxTool.RunParams.Operation = CogIPTwoImageMinMaxOperationConstants.Max;
                    MinMaxTool.Run();

                    //영상을 합치기위해 종전의 결과를 집어넣음
                    step_image[i + 1] = (CogImage8Grey)MinMaxTool.OutputImage;
                }

                return (CogImage8Grey)MinMaxTool.OutputImage;

            }
        }


        public override bool Run(ICogImage cogImage, CogDisplay display = null)
        {
            OutputImage = null;

            if (m_bUse == false)
            {
                return true;
            }

            if (cogImage == null)
            {
                return false;
            }

            if (cogImage.ToString() != "Cognex.VisionPro.CogImage24PlanarColor")
            {
                return false;
            }

            try
            {
                OutputImage = ConvertImage((CogImage24PlanarColor)cogImage);
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}
