# StockWatcher 任务栏看盘神器安装说明

## 问题分析

根据您的反馈，您执行了 install.bat 脚本，但它没有在任务栏显示。经过分析，问题可能有以下几个原因：

1. **权限不足**：StockWatcher 是一个 COM 组件，需要管理员权限才能正确注册到系统中
2. **签名问题**：CSDeskBand.dll 需要强名称签名才能被正确注册，但项目可能没有正确签名

在手动注册时，我们遇到了这样的错误：
```
RegAsm : error RA0000 : 未能加载文件或程序集"CSDeskBand, Version=3.0.0.0, Culture=neutral, PublicKeyToken=null"或它的某一个依赖项。需要强名称程序集。
```

这表明CSDeskBand.dll需要强名称签名才能被注册。

## 解决方案

### 方法一：以管理员权限运行安装脚本（推荐）

1. 打开文件资源管理器，导航到 `StockWatcher/src/StockWatcher/bin/Release/` 目录
2. 右键点击 `install.bat` 文件
3. 选择"以管理员身份运行"
4. 等待脚本执行完成，期间可能会重启Windows资源管理器
5. 右键点击任务栏空白处，选择"工具栏"，然后查看是否有"看盘神器 v1.0"选项

### 方法二：手动注册组件

1. 打开文件资源管理器，导航到 `StockWatcher/src/StockWatcher/bin/Release/` 目录
2. 按住 Shift 键并右键点击空白处，选择"在此处打开 PowerShell 窗口"
3. 在 PowerShell 中输入以下命令并以管理员身份运行：
   ```powershell
   Start-Process -FilePath ".\StockWatcher.exe" -ArgumentList "i" -Verb RunAs
   ```
4. 等待执行完成，期间可能会重启Windows资源管理器

### 方法三：手动启用组件

如果组件已注册但未显示，可以手动启用：

1. 右键点击任务栏空白处
2. 选择"工具栏" → "看盘神器 v1.0"
3. 如果没有看到该选项，请尝试重启电脑后再试

## 故障排除

### 如果仍然看不到组件：

1. 确认组件是否已注册：
   - 按 `Win + R` 打开运行对话框
   - 输入 `regedit` 并按回车
   - 导航到 `HKEY_CLASSES_ROOT\CLSID`
   - 查找 `{EFD26D5D-1609-4B8A-B51C-843BB9DFD2BE}` 项

2. 如果找不到该项，说明注册失败，请重新按照上述方法执行安装步骤

3. 如果找到了该项，但组件仍未显示：
   - 重启电脑
   - 检查Windows版本兼容性（仅支持Win10/Win11）
   - 查看日志文件：`C:\temp_stock_watcher\log\` 目录下的日志文件

### 卸载组件：

如果需要卸载组件，请同样以管理员权限运行 `uninstall.bat` 脚本。

## 使用说明

1. 安装成功后，在任务栏右侧应该能看到股票信息显示
2. 默认监视上证指数(000001)和深证成指(399001)
3. 右键点击组件可以打开设置窗口
4. 在设置窗口中可以添加其他股票代码和调整刷新间隔

## 技术细节

- 组件基于 .NET Framework 4.8 开发
- 使用腾讯股票API获取实时数据
- 配置文件位置：`C:\temp_stock_watcher\stock_watcher_config.ini`
- 日志文件位置：`C:\temp_stock_watcher\log\`

如果您还有其他问题，请随时联系作者：admin@mruo.com
