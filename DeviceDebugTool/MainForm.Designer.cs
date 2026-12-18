using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DeviceDebugTool
{
    partial class MainForm
    {
        private IContainer components = null;

        private GroupBox grpConnect;
        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnConnect;

        private GroupBox grpRecords;
        private DataGridView gridRecords;

        private GroupBox grpSend;
        private TextBox txtSend;
        private Button btnSend;
        private TextBox txtLog;

        private Button btnPause;
        private Button btnClear;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpConnect = new GroupBox();
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            btnConnect = new Button();

            grpRecords = new GroupBox();
            gridRecords = new DataGridView();

            grpSend = new GroupBox();
            txtSend = new TextBox();
            btnSend = new Button();
            txtLog = new TextBox();

            btnPause = new Button();
            btnClear = new Button();
            lblStatus = new Label();

            SuspendLayout();

            grpConnect.Name = "grpConnect";
            grpConnect.Text = "连接";
            grpConnect.Location = new Point(12, 12);
            grpConnect.Size = new Size(876, 62);
            grpConnect.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpConnect.Controls.Add(lblHost);
            grpConnect.Controls.Add(txtHost);
            grpConnect.Controls.Add(lblPort);
            grpConnect.Controls.Add(txtPort);
            grpConnect.Controls.Add(btnConnect);

            lblHost.Name = "lblHost";
            lblHost.Text = "IP";
            lblHost.Location = new Point(12, 26);
            lblHost.AutoSize = true;

            txtHost.Name = "txtHost";
            txtHost.Text = "127.0.0.1";
            txtHost.Location = new Point(36, 23);
            txtHost.Size = new Size(120, 23);

            lblPort.Name = "lblPort";
            lblPort.Text = "端口";
            lblPort.Location = new Point(170, 26);
            lblPort.AutoSize = true;

            txtPort.Name = "txtPort";
            txtPort.Text = "9000";
            txtPort.Location = new Point(205, 23);
            txtPort.Size = new Size(70, 23);

            btnConnect.Name = "btnConnect";
            btnConnect.Text = "连接";
            btnConnect.Location = new Point(292, 21);
            btnConnect.Size = new Size(90, 28);
            btnConnect.Click += btnConnect_Click;

            grpRecords.Name = "grpRecords";
            grpRecords.Text = "接收记录";
            grpRecords.Location = new Point(12, 82);
            grpRecords.Size = new Size(540, 366);
            grpRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpRecords.Controls.Add(gridRecords);

            gridRecords.Name = "gridRecords";
            gridRecords.Dock = DockStyle.Fill;
            gridRecords.ReadOnly = true;
            gridRecords.AllowUserToAddRows = false;
            gridRecords.AllowUserToDeleteRows = false;
            gridRecords.RowHeadersVisible = false;

            grpSend.Name = "grpSend";
            grpSend.Text = "发送与日志";
            grpSend.Location = new Point(564, 82);
            grpSend.Size = new Size(324, 366);
            grpSend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpSend.Controls.Add(txtSend);
            grpSend.Controls.Add(btnSend);
            grpSend.Controls.Add(txtLog);

            txtSend.Name = "txtSend";
            txtSend.Multiline = true;
            txtSend.Location = new Point(12, 24);
            txtSend.Size = new Size(300, 60);

            btnSend.Name = "btnSend";
            btnSend.Text = "发送";
            btnSend.Location = new Point(12, 92);
            btnSend.Size = new Size(90, 28);
            btnSend.Click += btnSend_Click;

            txtLog.Name = "txtLog";
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Location = new Point(12, 128);
            txtLog.Size = new Size(300, 226);
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnPause.Name = "btnPause";
            btnPause.Text = "暂停刷新";
            btnPause.Location = new Point(12, 458);
            btnPause.Size = new Size(96, 28);
            btnPause.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPause.Click += btnPause_Click;

            btnClear.Name = "btnClear";
            btnClear.Text = "清空";
            btnClear.Location = new Point(116, 458);
            btnClear.Size = new Size(78, 28);
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClear.Click += btnClear_Click;

            lblStatus.Name = "lblStatus";
            lblStatus.Text = "就绪";
            lblStatus.Location = new Point(210, 462);
            lblStatus.Size = new Size(678, 24);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            MinimumSize = new Size(900, 580);
            Controls.Add(grpConnect);
            Controls.Add(grpRecords);
            Controls.Add(grpSend);
            Controls.Add(btnPause);
            Controls.Add(btnClear);
            Controls.Add(lblStatus);
            Name = "MainForm";
            Text = "设备通信调试助手";

            ResumeLayout(false);
        }
    }
}