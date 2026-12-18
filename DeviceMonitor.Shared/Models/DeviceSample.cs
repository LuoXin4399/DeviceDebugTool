namespace DeviceMonitor.Shared.Models
{
    /// <summary>
    /// 采样数据类
    /// </summary>
    public class DeviceSample
    {
        //id
        private readonly string deviceId;
        public string DeviceId { get { return deviceId; } }

        //温度
        private readonly double temperature;
        public double Temperature { get { return temperature; } }

        //压力
        private readonly double pressure;
        public double Pressure { get { return pressure; } }

        //转速
        private readonly double speed;
        public double Speed { get { return speed; } }

        //时间
        private readonly DateTime sampleTime;
        public DateTime SampleTime { get { return sampleTime; }}

        public DeviceSample(string deviceId, double temperature, double pressure, double speed, DateTime sampleTime)
        {
            this.deviceId = deviceId;
            this.temperature = temperature;
            this.pressure = pressure;
            this.speed = speed;
            this.sampleTime = sampleTime;
        }

    }
}
