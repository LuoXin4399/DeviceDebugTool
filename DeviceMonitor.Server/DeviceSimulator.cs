using DeviceMonitor.Shared.Models;
using DeviceMonitor.Shared.Services;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace DeviceMonitor.Server
{
    /// <summary>
    /// TCP服务端推送
    /// </summary>
    public class DeviceSimulator
    {
        private readonly int tcpPort;
        private TcpListener? listener;

        private readonly int udpPort;
        private UdpClient? udpServer;

        private volatile bool running;
        private readonly string[] deviceIds; //所有设备编号

        //构造
        public DeviceSimulator(int tcpPort)
        {
            this.tcpPort = tcpPort;
            udpPort = tcpPort + 1;
            deviceIds = new string[200];
            //DEV-001 - DEV-200
            for (int i = 0; i < deviceIds.Length; i++)
            {
                deviceIds[i] = "DEV-" + (i + 1).ToString("000");
            }
        }

        /// <summary>
        /// 开始发送数据
        /// </summary>
        public void Start()
        {
            if(running)
            {
                return;
            }

            listener = new TcpListener(IPAddress.Any, tcpPort);
            listener.Start();
            running = true;

            //tcp线程
            Thread tcpThread = new Thread(AcceptLoop); //客户端连接
            tcpThread.IsBackground = true;
            tcpThread.Start();

            //udp线程
            Thread udpThread = new Thread(UdpLoop);
            udpThread.IsBackground = true;
            udpThread.Start();
        }

        /// <summary>
        /// 处理客户端的设备发现请求
        /// </summary>
        private void UdpLoop()
        {
            try
            {
                udpServer = new UdpClient(new IPEndPoint(IPAddress.Any, udpPort)); //ip + port
            }
            catch (Exception)
            {
                return;
            }

            while(running)
            {
                IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0); //接收发送方的信息
                byte[] data; //接受报文
                try
                {
                    data = udpServer.Receive(ref remote); //接受发送方的地址
                }
                catch
                {
                    break;
                }

                string text = Encoding.UTF8.GetString(data);
                if(text.Trim() != "discover")
                {
                    continue;
                }

                //循环生成 3 台虚拟设备
                for (int i = 1; i <= 3; i++)
                {
                    string reply = "DEVICE,DEV-" + i.ToString("000")
                        + ",127.0.0.1," + tcpPort;
                    byte[] buffer = Encoding.UTF8.GetBytes(reply);
                    udpServer.Send(buffer, buffer.Length, remote);
                }
            }

            if(udpServer != null)
            {
                udpServer.Close();
                udpServer = null;
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        public void Stop()
        {
            running = false;
            if (listener != null)
            {
                listener.Stop();
                listener = null;
            }

            if(udpServer != null)
            {
                udpServer.Close();
                udpServer = null;
            }
        }

        /// <summary>
        /// 等待客户端连接
        /// </summary>
        private void AcceptLoop()
        {
            while(true) // 只要模拟器处于运行状态，就持续等待客户端连接
            {
                TcpListener? current = listener;
                if(current == null)
                {
                    break;
                }

                TcpClient client;
                try
                {
                    client = current.AcceptTcpClient(); //等待客户端连接
                }
                catch
                {
                    break;
                }
                // 每有一个客户端连接，就创建一个新的线程。
                Thread clientThread = new Thread(() => PushLoop(client));
                clientThread.IsBackground = true;
                clientThread.Start();
            }
           
        }

        /// <summary>
        /// 负责向某一个客户端持续发送设备数据
        /// 每一个连接都会有自己的PushLoop执行线程
        /// </summary>
        private void PushLoop(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8))
                    {
                        while (running)
                        {
                            //遍历200台设备
                            for (int i = 0; i < deviceIds.Length; i++)
                            {
                                double temperature = 24.0 + Random.Shared.NextDouble() * 8.0;   //[24, 32)
                                double pressure = 99.0 + Random.Shared.NextDouble() * 3.0;      //[99, 102)
                                double speed = 1400.0 + Random.Shared.NextDouble() * 300.0;     //[1400, 1700)
                                //生成一条设备采样记录
                                DeviceSample sample = new DeviceSample(deviceIds[i], temperature, pressure, speed, DateTime.Now);

                                writer.WriteLine(SampleProtocol.ToLine(sample));
                            }

                            writer.Flush();
                            Thread.Sleep(200); //当前推送线程暂停200ms
                        }
                    }
                }
            }
            catch
            {

            }
            finally
            {
                client.Close();
            }
        }
    }
}
