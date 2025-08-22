using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Cognex.VisionPro;
using Cognex.VisionPro.ImageProcessing;
using Cognex.VisionPro.Display;

namespace FAVIS
{
    public class CColorVaule
    {
        public string Name;

        public double nRed;
        public double nGreen;
        public double nBlue;
    }

    class CColorHistogramTool : CTool
    {
 
        public double[] m_dMean_RGB = new double[3];  //0:Red, 1:Green, 2:Blue
        public double[] m_dMin = new double[3];
        public double[] m_dMax = new double[3];
        public double[] m_dStd = new double[3];

        public double[] m_dMean_HSI = new double[3];  //0:HUE(색도), 1:Stauration(채도), 2:Intensity(명도)

        public CColorVaule m_ColorReference = new CColorVaule();

        public double m_dDistance;

        public double m_fTolerance;

        public CColorHistogramTool(string strName)
        {
            m_nToolType = TOOL_TYPE.COLOR_HISTOGRAM;
            m_strName = strName;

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

            szSection = "Color";

            szResult = m_INIfile.ReadValue(szSection, "Name");
            if (szResult != "")
            {
                m_ColorReference.Name = szResult;
            }
            else
            {
                m_ColorReference.Name = "";
            }

            szResult = m_INIfile.ReadValue(szSection, "nRed");
            if (szResult != "")
            {
                m_ColorReference.nRed = (Convert.ToDouble(szResult));
            }

            szResult = m_INIfile.ReadValue(szSection, "nGreen");
            if (szResult != "")
            {
                m_ColorReference.nGreen = (Convert.ToDouble(szResult));
            }

            szResult = m_INIfile.ReadValue(szSection, "nBlue");
            if (szResult != "")
            {
                m_ColorReference.nBlue = (Convert.ToDouble(szResult));
            }

            szResult = m_INIfile.ReadValue(szSection, "tolerance");
            if (szResult != "")
            {
                m_fTolerance = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fTolerance = 10;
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

            szSection = "Color";

            m_INIfile.WriteValue(szSection, "Name", Convert.ToString(m_ColorReference.Name));
            m_INIfile.WriteValue(szSection, "nRed", Convert.ToString(m_ColorReference.nRed));
            m_INIfile.WriteValue(szSection, "nGreen", Convert.ToString(m_ColorReference.nGreen));
            m_INIfile.WriteValue(szSection, "nBlue", Convert.ToString(m_ColorReference.nBlue));
            m_INIfile.WriteValue(szSection, "tolerance", Convert.ToString(m_fTolerance));

            return true;
        }

        public bool TrainColor(int nIndex, ICogImage cogImage)
        {
            if (cogImage == null)
            {
                MessageBox.Show("Can not train! => Image is null");
                return false;
            }

            if (cogImage.ToString() != "Cognex.VisionPro.CogImage24PlanarColor")
            {
                MessageBox.Show("Can not train! => Image is not Color");
                return false;
            }

            double[] Avg = new double[3]; // R,G,B

            CogImageConvertTool ConvertTool = new CogImageConvertTool();
            CogHistogramTool HistTool = new CogHistogramTool();

            CogImage24PlanarColor color_image = (CogImage24PlanarColor)cogImage;

            ConvertTool.InputImage = color_image;

            HistTool.Region = m_SearchRegion;

            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                {
                    ConvertTool.RunParams.RunMode = CogImageConvertRunModeConstants.Plane0;
                }
                else if (i == 1)
                {
                    ConvertTool.RunParams.RunMode = CogImageConvertRunModeConstants.Plane1;
                }
                else if (i == 2)
                {
                    ConvertTool.RunParams.RunMode = CogImageConvertRunModeConstants.Plane2;
                }

                ConvertTool.Run();
                HistTool.InputImage = (CogImage8Grey)ConvertTool.OutputImage;

                HistTool.Run();

                Avg[i] = HistTool.Result.Mean;
            }

            m_ColorReference.nRed = Avg[0];
            m_ColorReference.nGreen = Avg[1];
            m_ColorReference.nBlue = Avg[2];


            return true;
        }


        public bool Save_TrainImage(ICogImage cogImage)
        {
            string strPath = m_strConfigPath + "\\" + "Color.bmp";

            CImageFile mo_ImageFile = new CImageFile();

            if (mo_ImageFile.Save_ImageFile(strPath, cogImage) == false)
            {
                //Call frmMessage.SetMsg("Error", "Failed to Save pattern Trained Image")
                //frmMessage.Show vbModal
                return false;
            }

            return true;

        }

        public ICogImage Load_TrainImage()
        {
            string strPath = m_strConfigPath + "\\" + "Color.bmp";

            if (System.IO.File.Exists(strPath) == false)
            {
                return null;
            }

            CImageFile mo_ImageFile = new CImageFile();


            return mo_ImageFile.Load_ImageFile(strPath);
        }


        public override bool Run(ICogImage cogImage, CogDisplay display)
        {
            bool bResult = true;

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

            m_fDistFromOriginX = 0;
            m_fDistFromOriginY = 0;


            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Fixture값 적용
            base.Run(cogImage, display);
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


            CogImageConvertTool ConvertTool = new CogImageConvertTool();
            CogHistogramTool HistTool = new CogHistogramTool();

            CogImage24PlanarColor color_image = (CogImage24PlanarColor)cogImage;

            ConvertTool.InputImage = color_image;

            HistTool.Region = m_NewFixtureRegion;  //m_SearchRegion;

            //////////////////////////////////////////////////////////////////////////////
            // RGB
            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                {
                    ConvertTool.RunParams.RunMode = CogImageConvertRunModeConstants.Plane0;
                }
                else if (i == 1)
                {
                    ConvertTool.RunParams.RunMode = CogImageConvertRunModeConstants.Plane1;
                }
                else if (i == 2)
                {
                    ConvertTool.RunParams.RunMode = CogImageConvertRunModeConstants.Plane2;
                }

                ConvertTool.Run();
                HistTool.InputImage = (CogImage8Grey)ConvertTool.OutputImage;

                HistTool.Run();

                m_dMean_RGB[i] = HistTool.Result.Mean;
                m_dMax[i] = HistTool.Result.Maximum;
                m_dMin[i] = HistTool.Result.Minimum;
                m_dStd[i] = HistTool.Result.StandardDeviation;
            }

            //m_dDistance = Math.Sqrt(Math.Pow(m_dMean_RGB[0] - m_ColorReference.nRed, 2) + Math.Pow(m_dMean_RGB[1] - m_ColorReference.nGreen, 2) +
            //                                Math.Pow(m_dMean_RGB[2] - m_ColorReference.nBlue, 2));

            m_dDistance = Math.Pow (Math.Pow(m_dMean_RGB[0] - m_ColorReference.nRed, 100) + Math.Pow(m_dMean_RGB[1] - m_ColorReference.nGreen, 100) +
                                            Math.Pow(m_dMean_RGB[2] - m_ColorReference.nBlue, 100), 1.0/100.0);


      
            if (m_dDistance > m_fTolerance)
            {
                bResult = false;
            }


            if (display != null)
            {

                CogGraphicLabel label = new CogGraphicLabel();

                label.Text = "R = " + string.Format("{0:0.0}", m_dMean_RGB[0]) + " G = " + string.Format("{0:0.0}", m_dMean_RGB[1]) + " B = " + string.Format("{0:0.0}", m_dMean_RGB[2]);
                label.X = 100; // m_SearchRegion.CenterX;
                label.Y = 100;  // m_SearchRegion.CenterY - m_SearchRegion.SideYLength / 2 - 80;
                label.Alignment = CogGraphicLabelAlignmentConstants.TopLeft;

                if (bResult == true)
                {
                    label.Color = CogColorConstants.Green;
                }
                else
                {
                    label.Color = CogColorConstants.Red;
                }

                display.StaticGraphics.Add(label, null);

                label.Text = "Distance = " + string.Format("{0:0.0}", m_dDistance);
                label.X = 100; // m_SearchRegion.CenterX;
                label.Y = 200; // m_SearchRegion.CenterY - m_SearchRegion.SideYLength / 2 - 150;

                display.StaticGraphics.Add(label, null);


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

                if (bResult == true)
                {
                    rect.Color = CogColorConstants.Green;
                    label.Color = CogColorConstants.Green;
                }
                else if (bResult == false)
                {
                    rect.Color = CogColorConstants.Red;
                    label.Color = CogColorConstants.Red;
                }

                //display.StaticGraphics.Add(rect, null);
                display.StaticGraphics.Add((ICogGraphic)m_NewFixtureRegion, null);
            }


            return bResult;
        }







    }
}
