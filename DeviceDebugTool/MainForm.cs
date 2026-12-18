using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DeviceDebugTool.Services;
using DeviceMonitor.Shared.Models;
using DeviceMonitor.Shared.Services;

namespace DeviceDebugTool
{
    /// <summary>
    /// 调试助手主窗体：连接设备、实时展示、发送报文。
    /// </summary>
    public partial class MainForm : Form
    {
        private const int MaxRows = 5000;

        private readonly TcpClientService tcp = new TcpClientService();

        private readonly object bufferLock = new object();
        private readonly List<DeviceSample> buffer = new List<DeviceSample>();
        private readonly List<DeviceSample> rows = new List<DeviceSample>();
        //WinForms 的定时器
        private readonly System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer();

        private bool connected;
        private bool paused;

        public MainForm()
        {
            InitializeComponent();

            SetupGrid();

            uiTimer.Interval = 100;
            uiTimer.Tick += OnUiTick;

            tcp.LineReceived += OnLineReceived;
            tcp.Connected += OnConnected;
            tcp.Disconnected += OnDisconnected;

            Load += OnFormLoad;
            FormClosing += OnFormClosing;
        }

        /// <summary>
        /// 初始化列表。虚拟模式下不为每行创建对象，只在需要显示时按需取值。
        /// </summary>
        private void SetupGrid()
        {
            gridRecords.VirtualMode = true;
            gridRecords.Columns.Clear();
            gridRecords.Columns.Add("colDeviceId", "设备号");
            gridRecords.Columns.Add("colTemperature", "温度");
            gridRecords.Columns.Add("colPressure", "压力");
            gridRecords.Columns.Add("colSpeed", "转速");
            gridRecords.Columns.Add("colTime", "时间");
            gridRecords.CellValueNeeded += GridRecords_CellValueNeeded;
        }

        /// <summary>
        /// 后台线程回调：解析报文并写入缓冲区。此处不访问任何控件。
        /// </summary>
        private void OnLineReceived(string line)
        {
            if (SampleProtocol.TryParseLine(line, out DeviceSample? sample) && sample != null)
            {
                lock (bufferLock)
                {
                    buffer.Add(sample);
                }
            }
        }

        /// <summary>
        /// UI 线程定时回调：批量取出缓冲区数据，按设备去重后刷新列表。
        /// </summary>
        private void OnUiTick(object? sender, EventArgs e)
        {
            if (paused)
            {
                return;
            }

            List<DeviceSample> batch;

            lock (bufferLock)
            {
                if (buffer.Count == 0)
                {
                    return;
                }

                // 锁内只做复制和清空，缩短锁持有时间
                batch = new List<DeviceSample>(buffer);
                buffer.Clear();
            }

            // 同一批中同一设备可能有多条，只保留最后一条
            Dictionary<string, DeviceSample> latest = new Dictionary<string, DeviceSample>();
            foreach (DeviceSample sample in batch)
            {
                latest[sample.DeviceId] = sample;
            }

            foreach (DeviceSample sample in latest.Values)
            {
                rows.Add(sample);
            }

            if (rows.Count > MaxRows)
            {
                rows.RemoveRange(0, rows.Count - MaxRows);
            }

            gridRecords.RowCount = rows.Count;
            gridRecords.Invalidate();

            lblStatus.Text = "已接收 " + rows.Count + " 条";
        }

        private void GridRecords_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= rows.Count)
            {
                return;
            }

            DeviceSample record = rows[e.RowIndex];

            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = record.DeviceId;
                    break;
                case 1:
                    e.Value = record.Temperature.ToString("F1");
                    break;
                case 2:
                    e.Value = record.Pressure.ToString("F1");
                    break;
                case 3:
                    e.Value = record.Speed.ToString("F0");
                    break;
                case 4:
                    e.Value = record.SampleTime.ToString("HH:mm:ss");
                    break;
            }
        }

        // 以下三个事件均在后台线程触发，界面更新必须通过 BeginInvoke 切回 UI 线程
        private void OnConnected()
        {
            if (!IsHandleCreated)
            {
                return;
            }

            BeginInvoke((Action)(() =>
            {
                connected = true;
                btnConnect.Text = "断开";
                lblStatus.Text = "已连接";
            }));
        }

        private void OnDisconnected()
        {
            if (!IsHandleCreated)
            {
                return;
            }

            BeginInvoke((Action)(() =>
            {
                connected = false;
                btnConnect.Text = "连接";
                lblStatus.Text = "已断开";
            }));
        }

        private void btnConnect_Click(object? sender, EventArgs e)
        {
            if (connected)
            {
                tcp.Stop();
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port))
            {
                MessageBox.Show("端口必须是数字", "提示");
                return;
            }

            tcp.Start(txtHost.Text.Trim(), port);
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            string text = txtSend.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            await tcp.SendAsync(text);
            txtLog.AppendText("发送：" + text + Environment.NewLine);
        }

        private void btnPause_Click(object? sender, EventArgs e)
        {
            paused = !paused;
            btnPause.Text = paused ? "继续刷新" : "暂停刷新";
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            rows.Clear();
            gridRecords.RowCount = 0;
            gridRecords.Invalidate();
            lblStatus.Text = "已清空";
        }

        private void OnFormLoad(object? sender, EventArgs e)
        {
            uiTimer.Start();
        }

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            uiTimer.Stop();
            tcp.Stop();
        }
    }
}
