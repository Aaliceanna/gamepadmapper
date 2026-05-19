# 🎮 GamepadMapper

> **内核级手柄映射工具** — 将 XInput 手柄输入通过 Interception 内核驱动注入为键盘/鼠标操作，绕过游戏反作弊检测。

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet" />
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D4?logo=windows" />
  <img src="https://img.shields.io/badge/Arch-x64-red" />
  <img src="https://img.shields.io/badge/UI-WPF-68217A" />
  <img src="https://img.shields.io/badge/License-MIT-green" />
</p>

---

## ✨ 特性

- 🕹️ **XInput 全按键映射** — A/B/X/Y、肩键、扳机、摇杆按下、D-Pad、Start/Back，全部可自定义映射到键盘或鼠标按键
- 🖱️ **右摇杆 → 鼠标移动** — 支持灵敏度、死区、指数曲线调节，亚像素精度累积
- ⌨️ **左摇杆 → WASD 移动** — 硬件级按键注入，与真实键盘无异
- 🔧 **内核级注入** — 基于 [Interception](https://github.com/oblitum/Interception) 内核驱动，输入路径与真实硬件完全一致
- 🛡️ **可选 HidHide 集成** — 配合 [HidHide](https://github.com/nefarius/HidHide) 隐藏手柄设备，进一步提高隐蔽性
- ⚡ **1ms 轮询** — 1000Hz 高频轮询，零感知延迟
- 📁 **配置文件系统** — JSON 格式保存/加载映射方案，支持多配置切换
- 🎨 **现代暗色 UI** — WPF 深色主题，实时手柄状态可视化
- 📌 **最小化到托盘** — 后台运行不干扰

---

## 📋 系统要求

| 项目 | 要求 |
|------|------|
| 操作系统 | Windows 10/11 64-bit |
| 运行时 | [.NET 8.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0) |
| 驱动 | [Interception 内核驱动](https://github.com/oblitum/Interception) |
| 权限 | **管理员权限**（内核驱动访问必需） |
| 手柄 | 任何 XInput 兼容手柄（Xbox、北通等） |

---

## 🚀 快速开始

### 1. 下载

从 GitHub Releases 下载最新版本：

📦 **[下载 GamepadMapper v1.0.1](https://github.com/Aaliceanna/gamepadmapper/releases/tag/%3Cversion%3Ev1.0.1)**

解压到任意目录即可使用，无需安装 .NET 运行时。

### 2. 安装 Interception 驱动

```bash
# 以管理员身份运行命令提示符，进入解压目录
 install-interception.exe /install

# 重启电脑使驱动生效
shutdown /r /t 0
```

> ⚠️ **必须重启电脑**，驱动才能加载。这是一次性操作，以后不需要再装。

### 3. 运行

右键 **以管理员身份运行** `GamepadMapper.UI.exe`

### 4. 使用

1. 连接 XInput 手柄
2. 点击 **「+ 加载默认配置」** 加载预设映射方案
3. 在右侧面板的 **「按键映射」** 标签页自定义每个按键的映射目标
4. 在 **「摇杆设置」** 标签页调节右摇杆灵敏度、死区和曲线
5. 在 **「组合映射」** 标签页按下手柄按键添加 2 键组合
6. 点击 **「▶ 启动映射」** 开始使用

---

## 🛠️ 开发者构建

```bash
git clone https://github.com/Aaliceanna/gamepadmapper.git
cd gamepadmapper
dotnet build GamepadMapper.sln -c Release
```

---

## 🏗️ 项目结构

```
GamepadMapper/
├── GamepadMapper.sln              # 解决方案文件
├── Interception/                  # Interception 驱动文件
│   ├── library/                   # interception.dll
│   └── command line installer/    # install-interception.exe
└── src/
    ├── GamepadMapper.Core/        # 核心逻辑（无 UI 依赖）
    │   ├── Input/                 # XInput 手柄读取
    │   │   ├── XInputProvider.cs      # SharpDX.XInput 封装
    │   │   ├── ControllerState.cs     # 状态快照 + 轴归一化
    │   │   └── ControllerButton.cs    # 按键/轴枚举
    │   ├── Output/                # 内核级键鼠注入
    │   │   ├── InterceptionNative.cs  # P/Invoke 声明
    │   │   ├── InterceptionOutput.cs  # 键盘/鼠标注入封装
    │   │   └── ScanCodeMap.cs         # VKey → PS/2 扫描码映射
    │   ├── Mapping/               # 映射引擎
    │   │   ├── MappingEngine.cs       # 核心轮询引擎
    │   │   └── MappingProfile.cs      # 配置文件模型
    │   ├── Config/                # 配置持久化
    │   └── Driver/                # 驱动检测与安装引导
    └── GamepadMapper.UI/          # WPF 前端
        ├── MainWindow.xaml/.cs        # 主窗口
        ├── ViewModels/                # MVVM ViewModel
        ├── Controls/                  # 自定义控件
        │   ├── ButtonBadge            # 按键状态徽章
        │   └── StickVisualizer        # 摇杆位置可视化
        ├── Themes/                    # 暗色主题资源
        └── TrayIconHelper.cs          # 系统托盘
```

---

## ⚙️ 默认映射方案

### 按键映射

| 手柄按键 | 映射目标 | 触发方式 |
|----------|----------|----------|
| A | 空格 (Space) | 单击 |
| B | Esc | 单击 |
| X | E | 单击 |
| Y | R | 单击 |
| LB | Q | 单击 |
| RB | Tab | 单击 |
| LT | 鼠标右键 | 按住 |
| RT | 鼠标左键 | 按住 |
| D-Pad ↑↓←→ | 1 / 2 / 3 / 4 | 单击 |
| Start | Enter | 单击 |
| Back | M | 单击 |
| LS (左摇杆按下) | 左 Shift | 按住 |

### 摇杆映射

| 摇杆 | 映射目标 | 参数 |
|------|----------|------|
| 左摇杆 | WASD 方向键 | 阈值 35% |
| 右摇杆 X | 鼠标水平移动 | 灵敏度 20, 死区 0.12, 曲线 2.0 |
| 右摇杆 Y | 鼠标垂直移动 | 灵敏度 20, 死区 0.12, 曲线 2.0 |

---

## 🔧 摇杆参数说明

| 参数 | 范围 | 说明 |
|------|------|------|
| **灵敏度** | 1 ~ 60 | 满摇杆时的鼠标移动速度。20 ≈ 1000px/sec |
| **死区** | 0 ~ 0.5 | 低于此阈值的摇杆偏移被忽略，防止漂移 |
| **曲线指数** | 1.0 ~ 3.0 | 1.0 = 线性响应；2.0 = 小偏移更精准；3.0 = 极精准 |

> 💡 **推荐设置**：灵敏度 15~25，死区 0.10~0.15，曲线 2.0

---

## 🔑 技术栈

| 组件 | 技术 |
|------|------|
| 运行时 | .NET 8.0 |
| UI 框架 | WPF |
| MVVM | CommunityToolkit.Mvvm |
| 手柄输入 | SharpDX.XInput |
| 键鼠注入 | Interception 内核驱动 (P/Invoke) |
| 配置序列化 | System.Text.Json |

---

## ⚠️ 注意事项

1. **必须以管理员权限运行** — 内核驱动访问需要提升权限
2. **首次使用需安装 Interception 驱动并重启** — 这是一次性操作
3. **仅供学习和个人使用** — 请勿在不允许的场景中使用
4. **杀毒软件可能误报** — Interception 内核驱动可能被部分杀软标记，属于正常现象

---

## ❓ 常见问题

### 找不到 `install-interception.exe`？

该文件包含在 Interception 驱动包中，可从以下地址下载：

📦 **[Interception 官方驱动下载](https://github.com/oblitum/Interception/releases)**

下载后解压，在 `command line installer` 文件夹中找到 `install-interception.exe`，以管理员身份运行：

```bash
install-interception.exe /install
# 然后重启电脑
```

### 找不到 `interception.dll`？

同样在 Interception 驱动包中，位于 `library` 文件夹：

📦 **[Interception 官方驱动下载](https://github.com/oblitum/Interception/releases)**

下载解压后，将 `library/x64/interception.dll` 复制到 GamepadMapper.UI.exe 同目录即可。

### 担心安全性，想隐藏手柄设备？

可以安装 HidHide 驱动，隐藏手柄设备使其对其他软件不可见：

📦 **[HidHide 下载](https://github.com/nefarius/HidHide/releases)**

安装后重启电脑，GamepadMapper 启动时会自动检测并启用 HidHide。HidHide 是可选的，不安装也不影响主体功能。

---

## 📄 许可证

MIT License

---

## 🙏 致谢

- [Interception](https://github.com/oblitum/Interception) — Francisco Lopes 开发的内核级输入拦截/注入驱动
- [HidHide](https://github.com/nefarius/HidHide) — Benjamin Höglinger-Stelzer 开发的设备隐藏驱动
- [SharpDX](https://github.com/sharpdx/SharpDX) — .NET DirectX 封装库
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) — .NET MVVM 工具包
