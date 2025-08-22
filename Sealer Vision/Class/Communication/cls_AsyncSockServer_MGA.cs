using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Collections;

namespace Favis_Basic_Form
{
    public class cls_AsyncSockServer_MGA
    {


        public Socket m_ServerSocket;
        private List<Socket> m_ListClientSocket;
        private byte[] szData;
        public int mn_SocketServerStatus = -1;  //Disconnected
        

        //MES Data
        public bool mb_wsk_DataArrival = false;
        public string mstr_ReceivedDataFromSck;
        public bool mb_DataReceivedFromSck = false;

        public Queue RxQueue = new Queue();

        public cls_AsyncSockServer_MGA()
        {
            m_ListClientSocket = new List<Socket>();

            m_ServerSocket = new Socket(
                                AddressFamily.InterNetwork,
                                SocketType.Stream,
                                ProtocolType.Tcp);
            IPEndPoint ipep = new IPEndPoint(IPAddress.Any, 3000);
            m_ServerSocket.Bind(ipep);
            m_ServerSocket.Listen(20);
            mn_SocketServerStatus = 1;  //Listening

            SocketAsyncEventArgs args = new SocketAsyncEventArgs();
            args.Completed
                += new EventHandler<SocketAsyncEventArgs>(Accept_Completed);
            m_ServerSocket.AcceptAsync(args);
        }
        public int get_SocketStatus()
        {
            return mn_SocketServerStatus;
        }
        public cls_AsyncSockServer_MGA(int pn_PortNO)
        {
            m_ListClientSocket = new List<Socket>();

            m_ServerSocket = new Socket(
                                AddressFamily.InterNetwork,
                                SocketType.Stream,
                                ProtocolType.Tcp);
            IPEndPoint ipep = new IPEndPoint(IPAddress.Any, pn_PortNO);
            m_ServerSocket.Bind(ipep);
            m_ServerSocket.Listen(20);
            mn_SocketServerStatus = 1;  //Listening

            SocketAsyncEventArgs args = new SocketAsyncEventArgs();
            args.Completed
                += new EventHandler<SocketAsyncEventArgs>(Accept_Completed);
            m_ServerSocket.AcceptAsync(args);
        }

        public void Listen()
        {
            try
            {
                m_ServerSocket.Listen(20);
                mn_SocketServerStatus = 1;  //Listening
            }
            catch
            {
                mn_SocketServerStatus = -1;  //Disconnected
            }
        }
        private void Accept_Completed(object sender, SocketAsyncEventArgs e)
        {
            Socket ClientSocket = e.AcceptSocket;
            m_ListClientSocket.Add(ClientSocket);

            if (m_ListClientSocket != null)
            {
                SocketAsyncEventArgs args = new SocketAsyncEventArgs();
                szData = new byte[1024];
                args.SetBuffer(szData, 0, 1024);
                args.UserToken = m_ListClientSocket;
                args.Completed
                    += new EventHandler<SocketAsyncEventArgs>(Receive_Completed);

                ClientSocket.ReceiveAsync(args);
            }
            e.AcceptSocket = null;
            m_ServerSocket.AcceptAsync(e);

            mn_SocketServerStatus = 2;  //Connected
        }

        private void Receive_Completed(object sender, SocketAsyncEventArgs e)
        {
            Socket ClientSocket = (Socket)sender;
            string lstr_RecvData;
            try
            {
                if (ClientSocket.Connected && e.BytesTransferred > 0)
                {
                    byte[] szData = e.Buffer;    // 데이터 수신
                    string sData = Encoding.Default.GetString(szData);


                    lstr_RecvData = sData.Replace("\0", "").Trim();
                    //lstr_RecvData = lstr_RecvData.Substring(1, 14);

                    //for (int i = 0; i < szData.Length; i++)
                    //{
                    //    szData[i] = 0;
                    //}
                    //e.SetBuffer(szData, 0, 1024);
                    //ClientSocket.ReceiveAsync(e);

                    byte[] szSendingData;
                    szSendingData = Encoding.Default.GetBytes(lstr_RecvData);
                    SocketAsyncEventArgs args = new SocketAsyncEventArgs();
                    args.SetBuffer(szData, 0, szData.Length);
                    ClientSocket.SendAsync(args);

                    ////'EX) ReadData = Car Date        sp  SEQ     Body        sp  LineName(engine:E, cockpit:C)
                    ////'               20090101121212      0010    IX 000210       C           => "20090622101010 0010 IX 000210 EXXXXXXXX" x는 스페이스

                    //'Complete 신호 보내고 나면 초기화해야함.
                    mstr_ReceivedDataFromSck = lstr_RecvData;

                    mb_wsk_DataArrival = true;
                    mb_DataReceivedFromSck = false;



                    //Queue에 쌓기만 한다
                    RxQueue.Enqueue(lstr_RecvData);


                }
                else
                {
                    mn_SocketServerStatus = 0;  //Disconnected

                    ClientSocket.Disconnect(false);
                    //ClientSocket.Dispose();
                    m_ListClientSocket.Remove(ClientSocket);


                    m_ServerSocket.Listen(20);

                    mn_SocketServerStatus = 1;  //Listening
                }
            }
            catch
            {
                mb_wsk_DataArrival = false;
            }
        }

        protected void Dispose()
        {
            foreach (Socket pBuffer in m_ListClientSocket)
            {
                if(pBuffer.Connected)
                    pBuffer.Disconnect(false);
                pBuffer.Dispose();
            }
            m_ServerSocket.Dispose();
        }
    }
}
