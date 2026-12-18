using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DeviceDebugTool.Services
{
    /// <summary>
    /// TCP 长连接接收服务。连接和读取都在后台线程，事件在后台线程触发，
    /// 订阅方必须用 Invoke/BeginInvoke 更新界面，或者写入缓冲区由 UI 定时器批量消费。
    /// </summary>
    public sealed class TcpClientService
    {
        private TcpClient? client;
        private volatile bool running;
        private string host = "127.0.0.1";
        private int port = 9000;

        /// <summary>收到一行报文（后台线程触发）。</summary>
        public event Action<string>? LineReceived;

        /// <summary>连接成功（后台线程触发）。</summary>
        public event Action? Connected;

        /// <summary>连接断开（后台线程触发）。</summary>
        public event Action? Disconnected;

        /// <summary>启动连接并开始接收。</summary>
        public void Start(string host, int port)
        {
            this.host = host;
            this.port = port;

            if (running)
            {
                return;
            }

            running = true;

            Thread thread = new Thread(Run);
            thread.IsBackground = true;
            thread.Start();
        }

        /// <summary>停止接收。关闭 socket 用于解除 ReadLine 的阻塞。</summary>
        public void Stop()
        {
            running = false;

            if (client != null)
            {
                client.Close();
                client = null;
            }
        }

        /// <summary>发送一行报文，末尾自动补换行。</summary>
        public async Task SendAsync(string line)
        {
            TcpClient? current = client;
            if (current == null || !current.Connected)
            {
                return;
            }

            byte[] data = Encoding.UTF8.GetBytes(line + "\n");
            await current.GetStream().WriteAsync(data, 0, data.Length);
        }

        private void Run()
        {
            while (running)
            {
                try
                {
                    client = new TcpClient();
                    client.Connect(host, port);

                    Connected?.Invoke();

                    using (NetworkStream stream = client.GetStream())
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        while (running)
                        {
                            string? line = reader.ReadLine();
                            if (line == null)
                            {
                                break; // 服务端断开
                            }

                            LineReceived?.Invoke(line);
                        }
                    }
                }
                catch
                {
                    // 连接失败或读取出错，等 1 秒后重连
                }
                finally
                {
                    if (client != null)
                    {
                        client.Close();
                        client = null;
                    }
                }

                if (running)
                {
                    Thread.Sleep(1000);
                }
            }

            Disconnected?.Invoke();
        }
    }
}
