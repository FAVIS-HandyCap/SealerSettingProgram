using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;
using System.Collections;
using System.IO;

using Advantech;
using Cognex.VisionPro;
using Cognex.VisionPro.Implementation;
using Cognex.VisionPro3D;

using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;

using Lmi3d.GoSdk;
using Lmi3d.Zen;
using Lmi3d.Zen.Io;
using Lmi3d.GoSdk.Messages;
using Lmi3d.GoSdk.AcceleratorMgr;
using Cognex.VisionPro.ID;
using System.Threading;
using System.Net;



namespace FAVIS
{
    
    public class DataContext_Profile
    {
        public Double xResolution;
        public Double zResolution;
        public Double xOffset;
        public Double zOffset;
        public uint serialNumber;
    }

    public class DataContext_Surface
    {
        public double xResolution;
        public double yResolution;
        public double zResolution;
        public double xOffset;
        public double yOffset;
        public double zOffset;
        public uint serialNumber;
    }

    public struct ProfilePoint
    {
        public double x;
        public double z;
        byte intensity;
    }

    public struct GoPoints_2D
    {
        public Int16 x;
        public Int16 y;
    }

    public struct GoPoints_3D
    {
        public Int16 x;
        public Int16 y;
        public Int16 z;
    }

    public struct SurfacePoint
    {
        public double x;
        public double y;
        public double z;
        byte intensity;
    }


    public class Image_3D
    {
        public int nStep;

        public ulong nFrame;
        public CogImage16Grey Heightmap = null;
        public CogImage16Range RangeImage = null;

        public Image_3D()
        {
            Heightmap = new CogImage16Grey();
            RangeImage = new CogImage16Range();
        }

    }

    public class Grabed_Surface
    {
        public int nStep;
        public GoUniformSurfaceMsg surfaceMsg;  // = new GoUniformSurfaceMsg();

     
        public Grabed_Surface()
        {
            //surfaceMsg = new GoUniformSurfaceMsg();
        }

        public Grabed_Surface(IntPtr handle)
        {
            surfaceMsg = new GoUniformSurfaceMsg(handle);
        }

        public void Copy()
        {
            
        }
    }


    class CGocator : ICamera, IDisposable
    {
        GoSensor m_Sensor;
        GoSystem m_System;
        GoAccelerator accelerator;
        GoAcceleratorMgr acceleratorMgr;
        GoDataSet m_dataSet;

        private bool mDisposed = false;

        //Test 20240620 GoAccelerate Modify
        public int m_nindex = 0;
        public uint m_nid = 0;
        public string m_strIp = string.Empty;
        public bool m_bAccelerated = true;

        GoSensor Sensor(int index) { return m_System.GetSensor(index); }
        //Test 20240620 GoAccelerate Modify

        public Queue m_Queue = new Queue();
        public GoStamp stamp = new GoStamp();
        public Image_3D m_Image = new Image_3D();

        public CAM_TYPE TypeOfCamera
        {
            get { return CAM_TYPE.GOCATOR; }
        }

        public String Name
        {
            get { return "GOCATOR"; }
        }

        public String IpAdderss
        {
            get;
            set;
        }

        public bool Open(int id)
        {
            
            return false;
        }

        //Test 20240620 GoAccelerate Modify
        public int GetSensorCount()
        {
            return (int)m_System.SensorCount;
        }
        public uint GetSensorId(int index)
        {
            return Sensor(index).Id;
        }
        public string GetSensorIp(int index)
        {
            return Sensor(index).Address().Address.ToString();
        }
        public bool IsConnected(int index)
        {
            return Sensor(index).IsConnected();
        }

        //Test 20240620 GoAccelerate Modify

        public bool Open(string ip_address)
        {
            KApiLib.Construct();
            GoSdkLib.Construct();
            m_dataSet = new GoDataSet();
            m_System = new GoSystem();

            //Test 20240620 GoAccelerate Modify Get Sensor ID/IP m_bAccelerated      
            int nGosize = GetSensorCount();

            if(nGosize > 0)
            {
                for(int i = 0; i < nGosize; i++)
                {
                    if (GetSensorId(i) == 126213) //Test 20240624 GocatorID현장에서 수정할 것
                    {
                        this.m_nindex = i;
                        this.m_nid = this.GetSensorId(i);
                        this.m_strIp = GetSensorIp(i);
                    }
                }
            }
            m_Sensor = Sensor(m_nindex);
            m_System.Refresh();
            //m_System.Start();
            m_Sensor.Connect();

            for(int i = 0; i < 6; i++)
            {
                if (m_Sensor.AccelerationState == GoSensorAccelState.STATE_ACCELERATED)
                    break;
                Thread.Sleep(500);
            }    

            if (m_Sensor.State == GoState.Running)
                m_Sensor.Stop();

            if (m_Sensor.IsConnected() == true)
            {
                m_Sensor.EnableData(true);
                m_Sensor.SetDataHandler(onData);

                return true;
            }
            /* Test 20240620 Origin
                KApiLib.Construct();
                GoSdkLib.Construct();
                m_dataSet = new GoDataSet();
                m_System = new GoSystem();

                KIpAddress ipAddress = KIpAddress.Parse(ip_address);

                m_Sensor = m_System.FindSensorByIpAddress(ipAddress);
                m_Sensor.Connect();

                if (m_Sensor.IsConnected() == true)
                {
                    m_Sensor.Stop();

                    m_System.EnableData(true);

                    m_System.SetDataHandler(onData);

                    return true;
                }
                */

            return false;
        }

        public void Disconnect(int index)
        {
            //GoSensor sensor = Sensor(index);

            int nGosize = GetSensorCount();

            if (nGosize > 0)
            {
                for (int i = 0; i < nGosize; i++)
                {
                    if (GetSensorId(i) == 126213) //Test 20240624 GocatorID현장에서 수정할 것
                    {
                        this.m_nindex = i;
                        this.m_nid = this.GetSensorId(i);
                        this.m_strIp = GetSensorIp(i);
                    }
                }
            }

            m_Sensor = Sensor(m_nindex);

            if (m_Sensor.State == GoState.Running)
                m_Sensor.Stop();

            //if (m_Sensor.AccelerationState == GoSensorAccelState.STATE_ACCELERATED)
            //{
            //    acceleratorMgr.Decelerate(m_Sensor.Id);

            //    while (true)
            //    {
            //        Console.WriteLine(m_Sensor.AccelerationState);
            //        if (m_Sensor.AccelerationState == GoSensorAccelState.STATE_AVAILABLE) break;
            //        Thread.Sleep(1000);
            //    }
            //}

            m_Sensor.Disconnect();
        }


        public ICogImage Acquire_Image()
        {
  
            return null;
        }


        CogImage16Grey Heightmap = new CogImage16Grey();
        CogImage16Range RangeImage = new CogImage16Range();

        public Image_3D Acquire_3DImage()
        {
            if ( m_Queue.Count > 0)
            {
                Grabed_Surface grabed = (Grabed_Surface)m_Queue.Dequeue();

                long width = grabed.surfaceMsg.Width;
                long length = grabed.surfaceMsg.Length;
                //long bufferSize = width * length;

                ConvertHeightMap(grabed.surfaceMsg.Data, (int)width, (int)length, Convert.ToDouble(grabed.surfaceMsg.XResolution),
                                Convert.ToDouble(grabed.surfaceMsg.YResolution),
                                Convert.ToDouble(grabed.surfaceMsg.ZResolution),
                                out Heightmap, out RangeImage);
                Program.MainForm.PrintLog("YResolution = " + grabed.surfaceMsg.YResolution.ToString());
                Program.MainForm.PrintLog("ZResolution = " + grabed.surfaceMsg.ZResolution.ToString());
                m_Image.nStep = grabed.nStep;
                m_Image.nFrame = stamp.FrameIndex;
                m_Image.Heightmap = (CogImage16Grey)Heightmap.Copy(CogImageCopyModeConstants.CopyPixels);
                if (RangeImage != null)
                {
                    m_Image.RangeImage = (CogImage16Range)RangeImage.Copy(CogImageCopyModeConstants.CopyPixels);
                }

                grabed.surfaceMsg.Dispose();

                
                return m_Image;
            }

            return null;
        }

        public int GetQueueCount()
        {
            return m_Queue.Count;
        }

        public void GetQueueClear()
        {
            m_Queue.Clear();
        }

        public void Flush()
        {
            m_Sensor.Flush();

            m_Queue.Clear();
        }

        private static int Read_Step()
        {
            bool[] bRet = new bool[5];
            int nStep = 0;

            for (int i = 0; i < 5; i++)
            {
                if (CAdvantech_DIO.Read_Din(i + 0, ref bRet[i]) == false)
                {
                    return -1;
                }

                if (bRet[i] == true)
                {
                    nStep += Convert.ToInt16(bRet[i]) * (int)Math.Pow(2, i);
                }
            }           


            return nStep;
        }

        public void onData(KObject data)
        {
            try
            {
                GoDataSet dataSet = (GoDataSet)data;
                DataContext_Profile profile_data = new DataContext_Profile();
                DataContext_Surface surface_data = new DataContext_Surface();

                for (UInt32 i = 0; i < dataSet.Count; i++)
                {
                    GoDataMsg dataObj = (GoDataMsg)dataSet.Get(i);

                    switch (dataObj.MessageType)
                    {
                        case GoDataMessageType.Stamp:
                            {
                                GoStampMsg stampMsg = (GoStampMsg)dataObj;
                                for (UInt32 j = 0; j < stampMsg.Count; j++)
                                {
                                    stamp = stampMsg.Get(j);
                                    //Program.MainForm.PrintLog(" ");
                                    //Program.MainForm.PrintLog("Frame Index = " + stamp.FrameIndex);
                                    //Program.MainForm.PrintLog("Time Stamp = " + stamp.Timestamp);
                                    //PrintLog("Encoder Value = " + stamp.Encoder);

                                    
                                }


                            }
                            break;

                        case GoDataMessageType.UniformProfile:
                            /*{
                                GoUniformProfileMsg profileMsg = (GoUniformProfileMsg)dataObj;
                                //Program.MainForm.PrintLog("  Resampled Profile Message batch count: " + profileMsg.Count);
                                for (UInt32 k = 0; k < profileMsg.Count; ++k)
                                {
                                    int validPointCount = 0;
                                    int profilePointCount = profileMsg.Width;

                                    //Program.MainForm.PrintLog("    Item[" + k + "]: Profile data (" + profileMsg.Width + " points)");

                                    profile_data.xResolution = (double)profileMsg.XResolution / 1000000;
                                    profile_data.zResolution = (double)profileMsg.ZResolution / 1000000;
                                    profile_data.xOffset = (double)profileMsg.XOffset / 1000;
                                    profile_data.zOffset = (double)profileMsg.ZOffset / 1000;

                                    short[] points = new short[profilePointCount];
                                    ProfilePoint[] profileBuffer = new ProfilePoint[profilePointCount];
                                    IntPtr pointsPtr = profileMsg.Data;
                                    Marshal.Copy(pointsPtr, points, 0, points.Length);

                                    for (UInt32 arrayIndex = 0; arrayIndex < profilePointCount; ++arrayIndex)
                                    {
                                        if (points[arrayIndex] != -32768)
                                        {
                                            profileBuffer[arrayIndex].x = profile_data.xOffset + profile_data.xResolution * arrayIndex;
                                            profileBuffer[arrayIndex].z = profile_data.zOffset + profile_data.zResolution * points[arrayIndex];
                                            validPointCount++;
                                        }
                                        else
                                        {
                                            profileBuffer[arrayIndex].x = profile_data.xOffset + profile_data.xResolution * arrayIndex;
                                            profileBuffer[arrayIndex].z = -32768;
                                        }
                                    }
                                    //Program.MainForm.PrintLog("Received (" + profilePointCount + ") Range Points");
                                    //Program.MainForm.PrintLog("Valid Points : " + validPointCount);
                                }
                            }*/
                            break;

                        case GoDataMessageType.ProfilePointCloud:
                            /*{
                                GoProfilePointCloudMsg profileMsg = (GoProfilePointCloudMsg)dataObj;
                                //PrintLog("  Profile Message batch count: " + profileMsg.Count);
                                for (UInt32 k = 0; k < profileMsg.Count; ++k)
                                {
                                    int validPointCount = 0;
                                    long profilePointCount = profileMsg.Width;
                                    //PrintLog("    Item[" + i + "]: Profile data (" + profileMsg.Width + " points)");
                                    profile_data.xResolution = profileMsg.XResolution / 1000000;
                                    profile_data.zResolution = profileMsg.ZResolution / 1000000;
                                    profile_data.xOffset = profileMsg.XOffset / 1000;
                                    profile_data.zOffset = profileMsg.ZOffset / 1000;
                                    GoPoints_2D[] points = new GoPoints_2D[profilePointCount];
                                    ProfilePoint[] profileBuffer = new ProfilePoint[profilePointCount];
                                    int structSize = Marshal.SizeOf(typeof(GoPoints_2D));
                                    IntPtr pointsPtr = profileMsg.Data;
                                    for (UInt32 array = 0; array < profilePointCount; ++array)
                                    {
                                        IntPtr incPtr = new IntPtr(pointsPtr.ToInt64() + array * structSize);
                                        points[array] = (GoPoints_2D)Marshal.PtrToStructure(incPtr, typeof(GoPoints_2D));
                                    }

                                    for (UInt32 arrayIndex = 0; arrayIndex < profilePointCount; ++arrayIndex)
                                    {
                                        if (points[arrayIndex].x != -32768)
                                        {
                                            profileBuffer[arrayIndex].x = profile_data.xOffset + profile_data.xResolution * points[arrayIndex].x;
                                            profileBuffer[arrayIndex].z = profile_data.zOffset + profile_data.zResolution * points[arrayIndex].y;
                                            validPointCount++;
                                        }
                                        else
                                        {
                                            profileBuffer[arrayIndex].x = -32768;
                                            profileBuffer[arrayIndex].z = -32768;
                                        }
                                    }
                                    Program.MainForm.PrintLog("Received (" + profilePointCount + ") Range Points");
                                    Program.MainForm.PrintLog("Valid Points : " + validPointCount);
                                }
                            }*/
                            break;

                        case GoDataMessageType.ProfileIntensity:
                            /*{
                                GoProfileIntensityMsg profileMsg = (GoProfileIntensityMsg)dataObj;
                                Program.MainForm.PrintLog("  Profile Intensity Message batch count: " + profileMsg.Count);

                                for (UInt32 k = 0; k < profileMsg.Count; ++k)
                                {
                                    byte[] intensity = new byte[profileMsg.Width];
                                    IntPtr intensityPtr = profileMsg.Data;
                                    Marshal.Copy(intensityPtr, intensity, 0, intensity.Length);
                                }
                            }*/
                            break;

                        case GoDataMessageType.UniformSurface:
                            {
                                // 2023.10.04 long ========================================
                                int nStep = CGlobal.m_stReadDataAdd.nNumOfSection;

                                //int nStep = Read_Step(); 원본 주석
                                // 2023.10.04 long ========================================


                                //if( Program.MainForm.m_bAuto == true && nStep == 0)
                                //{
                                //    return;
                                //}

                                GoUniformSurfaceMsg surfaceMsg = (GoUniformSurfaceMsg)dataObj;

                                long width = surfaceMsg.Width;
                                long length = surfaceMsg.Length;
                                long bufferSize = width * length;
                                IntPtr bufferPointer = surfaceMsg.Data;

                                //Program.MainForm.PrintLog("Uniform Surface received:");
                                //Program.MainForm.PrintLog(" Buffer width : " + width);
                                //Program.MainForm.PrintLog(" Buffer length : " + length);

                                //short[] ranges = new short[bufferSize];
                                //Marshal.Copy(bufferPointer, ranges, 0, ranges.Length);

                                //Program.MainForm.Heightmap = new Cognex.VisionPro.CogImage16Grey((int)width, (int)length);
                                //for (int iPxl = 0; iPxl < width; iPxl++)
                                //{
                                //    for (int jPxl = 0; jPxl < length; jPxl++)
                                //    {
                                //        short pixelValue = Marshal.ReadInt16(surfaceMsg.RowAt(jPxl), iPxl * sizeof(short) / sizeof(byte));
                                //        Program.MainForm.Heightmap.SetPixel(iPxl, jPxl, (ushort)(pixelValue - short.MinValue));
                                //    }
                                //}

                                //Program.MainForm.cogDisplay1.Image = Program.MainForm.Heightmap;



                                Grabed_Surface NewObj = new Grabed_Surface();
                                NewObj.surfaceMsg = surfaceMsg.Clone<GoUniformSurfaceMsg>();
                                NewObj.nStep = nStep;
                                m_Queue.Enqueue(NewObj);

                                //Program.MainForm.labelFrameIndex.Text = "Frame : " + stamp.FrameIndex.ToString();

                                //Program.MainForm.labelCurStep.Text = "Step : " + nStep.ToString();

                            }
                            break;
                        case GoDataMessageType.SurfacePointCloud:
                            /*{
                                GoSurfacePointCloudMsg surfaceMsg = (GoSurfacePointCloudMsg)dataObj;
                                surface_data.xResolution = (double)surfaceMsg.XResolution / 1000000;
                                surface_data.yResolution = (double)surfaceMsg.YResolution / 1000000;
                                surface_data.zResolution = (double)surfaceMsg.ZResolution / 1000000;
                                surface_data.xOffset = (double)surfaceMsg.XOffset / 1000;
                                surface_data.yOffset = (double)surfaceMsg.YOffset / 1000;
                                surface_data.zOffset = (double)surfaceMsg.ZOffset / 1000;
                                long surfacePointCount = surfaceMsg.Width * surfaceMsg.Length;
                                Program.MainForm.PrintLog("Surface Point Cloud received:");
                                Program.MainForm.PrintLog(" Buffer width : " + surfaceMsg.Width);
                                Program.MainForm.PrintLog(" Buffer length : " + surfaceMsg.Length);
                                GoPoints_3D[] points = new GoPoints_3D[surfacePointCount];
                                SurfacePoint[] surfaceBuffer = new SurfacePoint[surfacePointCount];
                                int structSize = Marshal.SizeOf(typeof(GoPoints_3D));
                                IntPtr pointsPtr = surfaceMsg.Data;
                                for (UInt32 array = 0; array < surfacePointCount; ++array)
                                {
                                    IntPtr incPtr = new IntPtr(pointsPtr.ToInt64() + array * structSize);
                                    points[array] = (GoPoints_3D)Marshal.PtrToStructure(incPtr, typeof(GoPoints_3D));
                                }
                                for (UInt32 arrayIndex = 0; arrayIndex < surfacePointCount; ++arrayIndex)
                                {
                                    if (points[arrayIndex].x != -32768)
                                    {
                                        surfaceBuffer[arrayIndex].x = surface_data.xOffset + surface_data.xResolution * points[arrayIndex].x;
                                        surfaceBuffer[arrayIndex].y = surface_data.yOffset + surface_data.yResolution * points[arrayIndex].y;
                                        surfaceBuffer[arrayIndex].z = surface_data.zOffset + surface_data.zResolution * points[arrayIndex].z;
                                    }
                                    else
                                    {
                                        surfaceBuffer[arrayIndex].x = -32768;
                                        surfaceBuffer[arrayIndex].y = -32768;
                                        surfaceBuffer[arrayIndex].z = -32768;
                                    }
                                }

                            }*/
                            break;
                        case GoDataMessageType.SurfaceIntensity:
                            /*{
                                GoSurfaceIntensityMsg surfaceMsg = (GoSurfaceIntensityMsg)dataObj;
                                long width = surfaceMsg.Width;
                                long length = surfaceMsg.Length;
                                long bufferSize = width * length;
                                IntPtr bufferPointeri = surfaceMsg.Data;

                                Program.MainForm.PrintLog("Surface Intensity received:");
                                Program.MainForm.PrintLog(" Buffer width : " + width);
                                Program.MainForm.PrintLog(" Buffer length : " + length);
                                byte[] ranges = new byte[bufferSize];
                                Marshal.Copy(bufferPointeri, ranges, 0, ranges.Length);
                            }*/
                            break;
                    }
                }

                //system.Stop();
            }
            catch (KException ex)
            {
                Program.MainForm.PrintLog(ex.ToString());

                //system.Stop();
            }
        }

        public void  ConvertHeightMap(IntPtr data, int width, int height, double xResolution, double yResolution, double zResolution, out CogImage16Grey heightmap, out CogImage16Range range)
        {
            CogImage8Grey mask = null;
            CogTransform2DLinear Trans2D = null;
            Cog3DTransformLinear Trans3D = null;

            // Copy heightmap data and create mask
            heightmap = new CogImage16Grey(width, height);
            mask = new CogImage8Grey(width, height);
            for (int iPxl = 0; iPxl < width; iPxl++)
            {
                for (int jPxl = 0; jPxl < height; jPxl++)
                {
                    short pixelValue = Marshal.ReadInt16(data, (jPxl * width + iPxl) * sizeof(short) / sizeof(byte));
                    if (pixelValue == short.MinValue)
                    {
                        //if (Program.MainForm.checkBox_Show3D.Checked == true)
                        {
                            mask.SetPixel(iPxl, jPxl, 0);
                        }

                        heightmap.SetPixel(iPxl, jPxl, 0);
                    }
                    else
                    {
                        //if (Program.MainForm.checkBox_Show3D.Checked == true)
                        {
                            mask.SetPixel(iPxl, jPxl, 255);
                        }

                        heightmap.SetPixel(iPxl, jPxl, (ushort)(pixelValue - short.MinValue));
                    }
                }
            }

            // Create the range parameters
            double xResolutionMeters = xResolution / 1000000;
            double yResolutionMeters = yResolution / 1000000;
            double zResolutionMeters = zResolution / 1000000;


            //if (Program.MainForm.checkBox_Show3D.Checked == true)
            {
                //TransFrom Mat4*4
                Trans2D = new CogTransform2DLinear();
                Trans2D.SetScalingsRotationsTranslation(1 * 1000000 / xResolution, 1 * 1000000 / yResolution, 0, -Math.PI, width / 2, 0);
                heightmap.CoordinateSpaceTree.AddSpace("@", "Sensor2D", Trans2D, true, CogAddSpaceConstants.DuplicateIsError);
                Trans3D = new Cog3DTransformLinear(
                    new Cog3DMatrix3x3(
                    xResolutionMeters, 0, 0,
                    0, yResolutionMeters, 0,
                    0, 0, zResolutionMeters
                    ),
                    new Cog3DVect3(0, 0, 0)
                    );
                Trans3D = Trans3D.Inverse();
                range = new CogImage16Range(heightmap, mask, Trans3D);

                ICogRecord recordDefects = new CogRecord("Image",
                                                            typeof(CogImage16Range),
                                                            CogRecordUsageConstants.Input,
                                                            false,
                                                            range,
                                                            "Image");

            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        public void Dispose(bool disposing)
        {
            
            //if (m_CamFifo == null)
            //{
            //    return;
            //}

            //if (!mDisposed)
            //{
            //    if (disposing)
            //    {
            //        // Unsubscribe from complete event, disconnect GigE camera
            //        m_CamFifo.Complete -= this.Acquire_Complete;
            //        m_CamFifo.FrameGrabber.Disconnect(false);
            //    }

            //    mDisposed = true;
            //}
        }

        public void Close()
        {

        }

        public void Set_Exposure(double fExp)
        {
            return;
        }

        public bool Set_TriggerMode(TRIGGER_MODE mode)
        {

            return true;
        }

        public void Set_GammaValue(double fGamma)
        {

        }

        public void Set_GammaEnable(bool dValue)
        {

        }

        public void StartSensor()
        {
            m_Sensor.Flush();
            m_System.Start();
        }

        public void StopSensor()
        {
            try
            {
                m_System.Stop();
            }
            catch
            {
                MessageBox.Show("Sensor is abnormal !!!");
            }
        }

        public bool IsConnected()
        {
            if( m_Sensor == null)
            {
                return false;
            }

            try
            {

                if ( m_Sensor.IsConnected() == true)
                {
                    return true;
                }

                
            }
            catch
            {
                return false;
            }

            return false;
        }

        public void Connect()
        {
            if (m_Sensor == null)
            {
                return;
            }

            if (m_Sensor.IsConnected() == true)
            {
                m_Sensor.Disconnect();
            }

            if (m_Sensor.IsConnected() == false)
            {
                m_Sensor.Connect();
            }
        }
    }
}
