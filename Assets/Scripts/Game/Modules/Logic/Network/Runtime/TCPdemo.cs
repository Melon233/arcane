// using System;
// using System.Collections.Concurrent;
// using System.Collections.Generic;
// using System.Net;
// using System.Net.Sockets;
// using System.Threading;
// using UnityEngine;
// using Xuan.Spec;

// namespace Xuan.Network
// {
//     public class TCPDemo : IDisposable, ISocket
//     {
//         public bool ConnectFail = false;//连接标志
//         private Socket m_clientSocket;//套接字
//         private IPEndPoint m_point;//端口
//         private const int m_bufferLength = 1024 * 4;//最大缓存大小
//         private byte[] m_buffer;//字节缓存

//         //接收数据任务
//         private Thread m_receiveTask;

//         //发送数据任务
//         private Thread m_readAndSendTask;

//         //超时任务
//         private Thread timeOutTask;
//         private CancellationTokenSource cancellationToken; //结束任务的信号
//         private EventWaitHandle sendWaiter = new AutoResetEvent(false);

//         private ManualResetEvent connectTimeoutCheck = new ManualResetEvent(false);

//         public ConcurrentQueue<DataFrame> messages = new ConcurrentQueue<DataFrame>();

//         private ConcurrentQueue<DataFrame> waitSendPackdataMessageQueue;

//         public Queue<ConnectionEvent> ConnectionEventQueue;

//         private string serverip;

//         private int port;

//         private IDataParserInterface m_dataParser;

//         public TcpSocket(string serverip, int port)
//         {
//             //初始化客户端
//             InitClient(serverip, port);
//         }

//         //初始化tcp客户端
//         public void InitClient(string ipaddr, int port)
//         {
//             this.serverip = ipaddr;
//             this.port = port;
//             IPAddress ipaddress;
//             AddressFamily addressFamily = AddressFamily.InterNetwork;
//             try
//             {
//                 //创建容器
//                 m_buffer = new byte[m_bufferLength];
//                 ConnectionEventQueue = new Queue<ConnectionEvent>();
//                 waitSendPackdataMessageQueue = new ConcurrentQueue<PackData>();
//                 //初始化解析器
//                 // m_dataParser = new DataParser();

//                 ipaddress = NetworkHelper.ConvertIpAddress(ipaddr);
//                 //创建端口
//                 m_point = new IPEndPoint(ipaddress, port);

//                 if (ipaddress.AddressFamily == AddressFamily.InterNetworkV6)
//                 {
//                     addressFamily = AddressFamily.InterNetworkV6;
//                 }
//                 //创建Socket
//                 m_clientSocket = new Socket(addressFamily, SocketType.Stream, ProtocolType.Tcp);
//             }
//             catch (Exception e)
//             {
//                 NotifyConnectionError(e.Message);
//                 // Logger.LogDebug(e.ToString());
//             }
//             finally
//             {
//                 m_clientSocket = new Socket(addressFamily, SocketType.Stream, ProtocolType.Tcp);
//             }
//         }

//         public void SetDataParserType(int val)
//         {
//             switch (val)
//             {
//                 case 0:
//                     m_dataParser = new DataParser();
//                     break;
//                 case 1:
//                     m_dataParser = new ChamberKillDataParser();
//                     break;
//             }
//         }

//         public ConcurrentQueue<DataFrame> GetMessages()
//         {
//             return messages;
//         }

//         public Queue<ConnectionEvent> GetConnectionEvents()
//         {
//             return ConnectionEventQueue;
//         }

//         public void ClearSocket()
//         {
//             CloseClient();

//             //IP
//             IPAddress ipaddress;
//             try
//             {
//                 ipaddress = NetworkHelper.ConvertIpAddress(serverip);

//                 //创建端口
//                 m_point = new IPEndPoint(ipaddress, port);
//                 m_clientSocket = new Socket(AddressFamily.InterNetwork, //IPV4
//                     SocketType.Stream, //字节流
//                     ProtocolType.Tcp //TCP
//                 );
//             }
//             catch (Exception)
//             {
//                 // Debug.LogError(e);
//             }

//         }

//         /// <summary>
//         /// 开始连接
//         /// </summary>
//         public void Connect()
//         {
//             if (m_clientSocket.Connected && !ConnectFail)
//             {
//                 // Logger.LogDebug("connection has connected");
//                 NotifyConnectionOpen("connect server success");
//                 return;
//             }
//             if (cancellationToken != null)
//             {
//                 cancellationToken.Cancel();
//             }

//             cancellationToken = new CancellationTokenSource();
//             try
//             {
//                 connectTimeoutCheck.Reset();
//                 m_clientSocket.BeginConnect(m_point, ar =>
//                 {
//                     Socket s = (Socket)ar.AsyncState;
//                     s.EndConnect(ar);
//                     connectTimeoutCheck.Set();
//                 }, m_clientSocket);


//                 Thread connectCheck = new Thread(() =>
//                 {
//                     connectTimeoutCheck.WaitOne(5000);
//                     if (!m_clientSocket.Connected)
//                     {
//                         NotifyConnectionError("connect server fail!");
//                         return;
//                     }
//                     //连接成功
//                     // Logger.LogDebug("connect server success");
//                     //初始化工作线程
//                     ConnectFail = false;

//                     sendWaiter.Reset();
//                     //发送线程
//                     m_receiveTask = new Thread(Receive);
//                     m_receiveTask.Start();

//                     //接收线程
//                     m_readAndSendTask = new Thread(WaitAndSend);
//                     m_readAndSendTask.Start();

//                     m_dataParser.Clear();

//                     NotifyConnectionOpen("connect server success");
//                     // Logger.LogDebug("connect server success");
//                 });

//                 connectCheck.Start();
//             }
//             catch (Exception e)
//             {
//                 connectTimeoutCheck.Set();
//                 NotifyConnectionError(e.Message);
//                 // Logger.LogDebug(e.ToString());
//             }
//         }

//         /// <summary>
//         /// 接收消息
//         /// </summary>
//         public void Receive()
//         {
//             while (true)
//             {
//                 try
//                 {
//                     if (cancellationToken.Token.IsCancellationRequested)
//                     {
//                         break;
//                     }

//                     //接收消息
//                     int n = m_clientSocket.Receive(m_buffer);
//                     m_dataParser.ConstructPacket(m_buffer, n);
//                     DataFrame message = null;
//                     // Debug.Log($"{string.Join(",", m_buffer)} {n}");
//                     while ((message = m_dataParser.GetSingleData()) != null)
//                     {
//                         messages.Enqueue(message);
//                     }
//                 }
//                 catch (SocketException e)
//                 {
//                     // Logger.LogDebug(e.StackTrace);
//                     Debug.Log(e.Message);
//                     if (!cancellationToken.Token.IsCancellationRequested)
//                     {
//                         NotifyConnectionError(e.Message);
//                     }
//                     break;
//                 }
//             }
//         }

//         public void WaitAndSend()
//         {
//             while (true)
//             {
//                 if (cancellationToken.Token.IsCancellationRequested)
//                 {
//                     break;
//                 }

//                 DataFrame data = null;
//                 if (waitSendPackdataMessageQueue.TryDequeue(out data))
//                 {

//                     _sendMsg(data);
//                 }
//                 else
//                 {
//                     sendWaiter.WaitOne();
//                 }
//             }
//         }

//         public void SendMsg(DataFrame packData)
//         {
//             if (packData == null)
//             {
//                 // Logger.LogDebug("send null message");
//                 return;
//             }

//             if (!m_clientSocket.Connected)
//             {
//                 return;
//             }

//             waitSendPackdataMessageQueue.Enqueue(packData);
//             sendWaiter.Set();
//         }

//         private void _sendMsg(DataFrame packData)
//         {
//             try
//             {
//                 if (m_clientSocket.Connected)
//                 {
//                     var sBuffer = m_dataParser.EncoderData(packData);
//                     // Debug.Log($"snd {string.Join(",", sBuffer.bytes)} len {sBuffer.Length}");
//                     int n = m_clientSocket.Send(sBuffer.bytes, 0, sBuffer.Length, SocketFlags.None);
//                     sBuffer.Release();
//                     packData.Release();
//                 }
//                 else
//                 {
//                     NotifyConnectionError("网络未连接");
//                 }
//             }
//             catch (SocketException e)
//             {
//                 NotifyConnectionError(e.Message);
//                 // Logger.LogDebug(e.ToString());
//             }
//         }

//         private void NotifyConnectionError(string errMsg)
//         {
//             ConnectFail = true;
//             if (cancellationToken != null && !cancellationToken.IsCancellationRequested)
//             {
//                 cancellationToken.Cancel();
//             }
//             ConnectionEventQueue.Enqueue(new ConnectionEvent()
//             {
//                 EventType = ConnectionEventType.OnError,
//                 EventMessage = errMsg
//             });
//         }

//         private void NotifyConnectionOpen(string msg)
//         {
//             ConnectionEventQueue.Enqueue(new ConnectionEvent()
//             {
//                 EventType = ConnectionEventType.OnOpen,
//                 EventMessage = msg
//             });
//         }

//         /// <summary>
//         /// 关闭客户端连接
//         /// </summary>
//         public void CloseClient()
//         {
//             try
//             {
//                 if (m_clientSocket == null)
//                 {
//                     return;
//                 }
//                 // Logger.LogDebug("CloseClient1");
//                 if (cancellationToken != null && !cancellationToken.IsCancellationRequested)
//                 {
//                     cancellationToken.Cancel();
//                     sendWaiter.Set();
//                 }

//                 m_clientSocket.Shutdown(SocketShutdown.Both);
//                 m_clientSocket.Close();

//                 connectTimeoutCheck.Set();
//                 ConnectionEventQueue.Clear();
//                 m_dataParser.Clear();
//                 m_buffer = new byte[m_bufferLength];
//             }
//             catch (Exception)
//             {
//                 // Logger.LogDebug(e.Message);
//             }
//         }

//         private void OnTaskEnded()
//         {
//             // Logger.LogDebug("tcp work task ended");
//         }

//         void IDisposable.Dispose()
//         {
//             sendWaiter.Close();
//         }

//     }
// }