# 连点器

Windows 鼠标连点器。从 Releases 下载 `QuickClick-Windows.exe` 后双击运行，无需安装。可执行文件未做代码签名。[下载最新版本](https://github.com/raaay666-hash/QuickClick/releases/latest)

## 使用方法

1. 打开连点器，选择左键、右键或中键，再设置点击间隔和次数上限。
2. 把鼠标移到目标位置，按 **F6** 开始，再按一次 **F6** 停止。点击窗口内的「开始连点」按钮有 2 秒倒计时。
3. 光标移回连点器窗口时会暂停，移出后继续。设定次数用完后自动停止。

默认每 100 毫秒点击一次左键，次数上限为 0（不限次数）。间隔可设为 10 至 60,000 毫秒，短间隔受 Windows 定时精度影响。设为 10 毫秒时，实测平均约 16 毫秒。

## 从源码构建

在 Windows 上用 PowerShell 从仓库根目录运行以下命令。脚本使用系统 .NET Framework 自带的 C# 编译器。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

可执行文件生成在 `dist/连点器.exe`。用 `-OutputDirectory` 可以指定输出目录。
