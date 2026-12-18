# DeviceDebugTool 设备通信调试助手

WinForms 上位机调试工具：TCP 连接设备、实时列表展示、发送报文。用于回归 WinForms 核心知识，并与 WPF 项目形成对照。

## 界面截图

![DeviceDebugTool 运行截图](docs/images/DeviceDebugTool.png)

## 功能

- 填 IP/端口，连接/断开
- 后台线程按行接收报文，断线自动重连
- 加锁缓冲区 + Forms.Timer 每 100ms 批量刷新界面
- DataGridView 虚拟模式实时列表，同一设备只留最新，上限 5000 条
- 发送文本报文，日志区显示发送记录
- 暂停/清空列表

## 工程结构

```text
DeviceDebugTool.sln
├── DeviceDebugTool\                 WinForms 客户端
│   ├── Program.cs
│   ├── MainForm.cs / MainForm.Designer.cs
│   └── Services\TcpClientService.cs
├── DeviceMonitor.Server\            模拟服务端（TCP 9000 / UDP 9001）
└── DeviceMonitor.Shared\            共享模型与报文协议
```

客户端引用 `DeviceMonitor.Shared`，服务端也引用 `DeviceMonitor.Shared`；三个工程在同一个解决方案里

## 运行步骤

1. 用 VS2022 打开 `DeviceDebugTool.sln`。
2. 右键解决方案 → 属性 → 启动项目 → 多个启动项目：`DeviceMonitor.Server` 和 `DeviceDebugTool` 都设为“启动”。
3. 按 F5，服务端控制台和客户端窗口一起启动；客户端默认连接 `127.0.0.1:9000`，点“连接”。

## 报文格式

一行一条：设备号,温度,压力,转速

```text
DEV-001,24.5,101.3,1450
```

## 文档

- [设计说明](docs/设计说明.md)

## 范围说明

本工具只做 WinForms 演示，不包含 MySQL 落库、UDP 发现、配置对话框和单元测试；这些能力在 WPF 项目 `DeviceMonitor` 中已实现。
