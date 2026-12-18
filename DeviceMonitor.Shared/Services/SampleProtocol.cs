using DeviceMonitor.Shared.Models;
using System.Globalization;

namespace DeviceMonitor.Shared.Services
{
    /// <summary>
    /// 文本和对象互转
    /// </summary>
    public static class SampleProtocol
    {
        /// <summary>
        /// 对象转文本
        /// </summary>
        public static string ToLine(DeviceSample sample)
        {
            return sample.DeviceId + ','
                + sample.Temperature.ToString("F1", CultureInfo.InvariantCulture) + ','
                + sample.Pressure.ToString("F1", CultureInfo.InvariantCulture) + ','
                + sample.Speed.ToString("F0", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 文本转对象
        /// </summary>
        /// <param name="line">传入的文本</param>
        /// <param name="sample">传出的对象</param>
        public static bool TryParseLine(string line, out DeviceSample? sample)
        {
            //dev-001,23.1,200,1500
            sample = null;

            if (string.IsNullOrEmpty(line))
            {
                return false;
            }

            string[] parts = line.Split(',');
            if(parts.Length != 4)
            {
                return false;
            }

            //温度转换
            if (!double.TryParse(parts[1], NumberStyles.Float, 
                CultureInfo.InvariantCulture, out double temperature))
            {
                return false;
            }
            //压力转换
            if (!double.TryParse(parts[2], NumberStyles.Float,
                CultureInfo.InvariantCulture, out double pressure))
            {
                return false;
            }
            //转速转换
            if (!double.TryParse(parts[3], NumberStyles.Float,
                CultureInfo.InvariantCulture, out double speed))
            {
                return false;
            }

            sample = new DeviceSample(parts[0], temperature, pressure, speed, DateTime.Now);
            return true;
        }



    }
}
