namespace DeviceMonitor.Shared.Models
{
    public class DeviceDescriptor
    {
        //设备号
        private readonly string deviceId;
        public string DeviceId{ get { return deviceId; }}

        //ip
        private readonly string host;
        public string Host { get { return host; } }

        //端口
        private readonly int port;
        public int Port { get { return port; } }

        public DeviceDescriptor(string deviceId, string host, int port)
        {
            this.deviceId = deviceId;
            this.host = host;
            this.port = port;
        }


    }
}
