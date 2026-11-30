# QuickClick 连点器

QuickClick 是一个免安装的 Windows 鼠标连点器。下载后双击运行。可执行文件尚未做代码签名。

[下载 Windows 最新版](https://github.com/raaay666-hash/QuickClick/releases/latest/download/QuickClick-Windows.exe)

![QuickClick 界面，显示点击间隔、鼠标按键和次数上限](docs/quickclick.png)

## 快速使用

1. 选择左键、右键或中键，再设置点击间隔和次数上限。
2. 把光标移到要点的位置，按 **F6** 开始，再按一次停止。点击位置随光标移动。
3. F6 被占用时，可以用窗口按钮启停。点「开始连点」后有 2 秒时间把光标移到目标位置。

默认每 100 毫秒点一次左键。间隔可设为 10 至 60,000 毫秒。受 Windows 定时精度影响，在测试电脑上设为 10 毫秒时，实际平均间隔约 16 毫秒。

次数上限默认为 0，表示一直连点到手动停止。设定次数后，达到上限会自动停止。光标移回连点器窗口时暂停，移出后继续。

## 从源码构建

在 Windows 上用 PowerShell 从仓库根目录运行以下命令。脚本使用系统 .NET Framework 自带的 C# 编译器。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

可执行文件生成在 `dist/连点器.exe`。用 `-OutputDirectory` 可以指定输出目录。
