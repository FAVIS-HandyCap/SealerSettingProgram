using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Collections;

using PBS_OUT;

namespace Serial_Communication
{
 
    class CSerialComm
    {
        public System.IO.Ports.SerialPort serialPort1 = null;

        public Queue RxQueue = new Queue();

        public string PortName="COM1";
        public int Baud=9600;

  
        public CSerialComm()
        {
            serialPort1 = new System.IO.Ports.SerialPort();

            serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(serialPort1_DataReceived);
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (serialPort1.BytesToRead > 1024)
            {
               return;
            }

            byte[] bTmp = new byte[1024];

            int nByte = serialPort1.Read(bTmp, 0, serialPort1.BytesToRead);

   
            //Queue에 쌓기만 한다
            for (int i = 0; i < nByte; i++)
            {
                RxQueue.Enqueue(bTmp[i]);
            }
        }

        public bool OpenPort(string strPort, int nBaud)
        {
            serialPort1.DataBits = 8;
            serialPort1.StopBits = StopBits.One;
            serialPort1.Handshake = Handshake.None;

            serialPort1.DtrEnable = true;
            serialPort1.RtsEnable = true;

            try
            {
                serialPort1.PortName = strPort;
                serialPort1.BaudRate = nBaud;

                serialPort1.Open();

                return serialPort1.IsOpen;
            }
            catch
            {
                return false;
            }
        }

        public void Write(string str)
        {
            if (serialPort1.IsOpen == false)
            {
                return;
            }

            serialPort1.Write(str);
        }

        public void Write(byte[] buff, int count)
        {
            if (serialPort1.IsOpen == false)
            {
                return;
            }

            serialPort1.Write(buff, 0, count);
        }

        public void ClosePort()
        {
            serialPort1.Close();
        }

        public void Flush()
        {
            RxQueue.Clear();
        }

    }
}
