namespace DeviceMonitor.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DeviceSimulator simulator = new DeviceSimulator(9000);
            simulator.Start();

            Console.WriteLine("设备模拟服务端已启动");
            Console.WriteLine("  TCP 9000：200 台设备，每 200ms 推送一轮");
            Console.WriteLine("  UDP 9001：响应 discover 发现请求");
            Console.WriteLine("按回车退出。");

            Console.ReadLine();
            simulator.Stop();
        }
    }
}
