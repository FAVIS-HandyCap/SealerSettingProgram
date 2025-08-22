using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FAVIS
{
    class UserDefine
    {
    }

    static class CONSTANT
    {
        
        public const int NOT_DEFINE = -999;

        public const int RES_X = 2048;
        public const int RES_Y = 1080;

        public const int MAX_MODEL = 99; // action 20190521 
        public const int MAX_INSPECT = 16; // 14
        public const int MAX_LableStep = 16; //9
        public const int MAX_CAMERA = 1;
        public const int MAX_LIGHT = 4;
        public const int MAX_TOOL = 10;
        public const int SUB_PATTERN = 4;

        public const int SMRAY_PROFILE = 150;
        public const int MAX_TAG = 5;

        public const int INTERVAL_HEARTBIT = 1000;
    }

    static class PATH
    {
        public const string CONFIG_PATH = ".\\CONFIG";
    }

    static class TOOL_TYPE
    {
        public static int TotalNum = 12; //20220506 long ==================================

        public static int PATTERN = 0;
        public static int BLOB = 1;
        public static int CALIPER = 2;
        public static int ID = 3;
        public static int COLOR_CONVERT = 4;
        public static int COLOR_HISTOGRAM = 5;
        public static int MEASURE_DISTANCE = 6;
        public static int MEASURE_ANGLE = 7;
        public static int OCV = 8;
        public static int CROSSSECTION = 9;
        public static int SMRAY_HEIGHT = 10;
        public static int SMRAY_HEIGHT2 = 11; //20220506 long ==================================

        //20220506 long ==================================
        public static string[] Name = { "Pattern", "Blob", "Caliper", "ID", "Color_Convert", "Color_Histogram", "Measure_Distance", "Measure_Angle", "OCV", "CrossSection", "SmRay_Height", "SmRay_Height2" };

    }

   
    public class CAM_PARAM
    {
        // Camera
        public int CamID;

        public bool bColor;

        public int X_Resolution;
        public int Y_Resolution;

        public double Exposure;
        public double Gamma;
        public double Gain;
        public double Brightness;
        public double Contrast;
        
        // Light
        public bool[] Light_Use = new bool[CONSTANT.MAX_LIGHT];
        public int[] Light_Value = new int[CONSTANT.MAX_LIGHT];

        // Resolution(mm/pixel)
        public double CalibraionValue;
        

        public CAM_PARAM()
        {
            CamID = CONSTANT.NOT_DEFINE;

            for (int i = 0; i < CONSTANT.MAX_LIGHT; i++)
            {
                Light_Use[i] = false;
            }
        }
    }
}
