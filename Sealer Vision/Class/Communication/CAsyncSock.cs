using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Collections;

namespace FAVIS
{
    

    public class CAsyncSockServer
    {
        public Socket m_ServerSocket;
        public List<Socket> m_List_ConnetedSocket;
        private byte[] szData;
        public int mn_SocketServerStatus = -1;  //Disconnected

        public Queue RxQueue = new Queue();

        public string mstr_ReceivedData;
        public bool mb_DataReceived = false;

        public CAsyncSockServer()
        {
            m_List_ConnetedSocket = new List<Socket>();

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

        public int Get_SocketStatus()
        {
            return mn_SocketServerStatus;
        }

        public CAsyncSockServer(int pn_PortNO)
        {
            m_List_ConnetedSocket = new List<Socket>();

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

                m_List_ConnetedSocket.Clear();
            }
            catch
            {
                mn_SocketServerStatus = -1;  //Disconnected
            }
        }


        public bool Send(string strData)
        {
            if (m_List_ConnetedSocket == null)
            {
                return false;
            }

            byte[] byteData = Encoding.ASCII.GetBytes(strData);

            try
            {
                if (m_List_ConnetedSocket.Count > 0)
                {
                    m_List_ConnetedSocket[0].Send(byteData);
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

            return true;
        }



        private void Accept_Completed(object sender, SocketAsyncEventArgs e)
        {
            Socket ClientSocket = e.AcceptSocket;
            m_List_ConnetedSocket.Add(ClientSocket);

            if (m_List_ConnetedSocket != null)
            {
                SocketAsyncEventArgs args = new SocketAsyncEventArgs();
                szData = new byte[1024];
                args.SetBuffer(szData, 0, 1024);
                args.UserToken = m_List_ConnetedSocket;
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

  
                    //'Complete 신호 보내고 나면 초기화해야함.
                    mstr_ReceivedData = lstr_RecvData;


                    //Queue에 쌓기만 한다
                    RxQueue.Enqueue(lstr_RecvData);

                    ClientSocket.ReceiveAsync(e);

                    //System.Windows.Forms.MessageBox.Show(lstr_RecvData);

     
                }
                else
                {
                    mn_SocketServerStatus = 0;  //Disconnected

                    ClientSocket.Disconnect(false);
                    //ClientSocket.Dispose();
                    m_List_ConnetedSocket.Remove(ClientSocket);


                    m_ServerSocket.Listen(20);

                    mn_SocketServerStatus = 1;  //Listening
                }
            }
            catch
            {
                //mb_wsk_DataArrival = false;
            }
        }

        protected void Dispose()
        {
            foreach (Socket pBuffer in m_List_ConnetedSocket)
            {
                if(pBuffer.Connected)
                    pBuffer.Disconnect(false);
                pBuffer.Dispose();
            }
            m_ServerSocket.Dispose();
        }
    }


    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// Client Socket
    /// </summary>

    public class CAsyncSockClient
    {
        protected int m_nID;

        public Socket m_ClientSocket;

        protected IPEndPoint m_ipep;

        public string   m_strIPAddress;
        public int      m_nPort;

        public Queue RxQueue = new Queue();

        public CAsyncSockClient()
        {
            
            m_ClientSocket = new Socket(
                                AddressFamily.InterNetwork,
                                SocketType.Stream,
                                ProtocolType.Tcp);

        }

        public void SetID( int id )
        {
            m_nID = id;
        }

        

        public bool Connect(string szIpAddress, int port)
        {
            try
            {
                m_ipep = new IPEndPoint(IPAddress.Parse(szIpAddress), port);

                //m_ClientSocket.Blocking = false;
                m_ClientSocket.Connect(m_ipep);

                SocketAsyncEventArgs args = new SocketAsyncEventArgs();

                byte[] szData = new byte[1024];
                args.SetBuffer(szData, 0, 1024);
                args.UserToken = m_ClientSocket;

                args.Completed += new EventHandler<SocketAsyncEventArgs>(OnReceive_Completed);

                
                //m_ClientSocket.ConnectAsync(args);

                m_ClientSocket.ReceiveAsync(args);

            }
            catch (SocketException e)
            {
                e.ToString();
                return false;
            }

 
            return true;
        }

        public void Send(string strData)
        {
            //add min 2016.07.26
            if (m_ClientSocket != null)
            {
                if (m_ClientSocket.Connected == false)
                {
                    return;
                }
                //add min 2016.07.26
                else
                {
                    try
                    {
                        byte[] byteData = Encoding.ASCII.GetBytes(strData);

                        m_ClientSocket.Send(byteData);
                    }
                    catch (Exception ex)
                    {
                        m_ClientSocket.Close();
                        
                    }
                   
                }
            }
            
        }

        private void OnReceive_Completed(object sender, SocketAsyncEventArgs e)
        {
            Socket ReceiveSocket = (Socket)sender;
            string lstr_RecvData;
            try
            {
                if (ReceiveSocket.Connected && e.BytesTransferred > 0)
                {
                    byte[] szData = e.Buffer;    // 데이터 수신
                    string sData = Encoding.Default.GetString(szData);

                    lstr_RecvData = sData.Replace("\0", "").Trim();

                    for (int i = 0; i < szData.Length; i++)
                    {
                        szData[i] = 0;
                    }
                    e.SetBuffer(szData, 0, 1024);
                    ReceiveSocket.ReceiveAsync(e);

                    //Queue에 쌓기만 한다
                    RxQueue.Enqueue(lstr_RecvData);
                }

            }
            catch
            { 
                //mb_wsk_DataArrival = false;
            }
        }

    } //end of class
}
