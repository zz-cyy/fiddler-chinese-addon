# Fiddler Classic 汉化插件

Fiddler Classic 界面汉化插件：运行时翻译主菜单、右键菜单、工具栏、会话列表列头以及 Options 等对话框，**无需修改 Fiddler 程序本体**。

## 功能特性

- 主菜单、会话列表右键菜单、Inspector 右键菜单、托盘菜单汉化
- 会话列表列头汉化（序号、状态代码、请求协议、主机地址、内容长度等）
- Options 对话框完整汉化（常规、HTTPS、连接、网关、外观、脚本、扩展、性能、工具）
- 对话框内 ToolTip 提示文本汉化
- 状态栏、QuickExec 输入提示汉化
- 所有翻译在运行时完成，不修改 `Fiddler.exe` 及任何原文件
- 删除 DLL 即可完全恢复原状

## 安装

1. 关闭 Fiddler Classic
2. 将 `FiddlerChineseAddon.dll` 复制到 Fiddler 安装目录的 `Scripts` 文件夹
3. 启动 Fiddler，若弹出 `Caution: Unverified Extension Detected` 提示，点击 **Always allow**
4. 界面即为中文

## 卸载

删除 `Scripts\FiddlerChineseAddon.dll` 并重启 Fiddler 即可。

## 兼容性

- Fiddler Classic 5.x / 6.x（仅限 Classic，不支持 Fiddler Everywhere）
- Windows 10 / 11（系统自带 .NET Framework 4.x）
- 32 位 / 64 位 Fiddler 均可加载

## 原理

插件实现 Fiddler 的 `IFiddlerExtension` 接口，在 `OnLoad` 时启动一个 WinForms 定时器（250ms），遍历当前打开的窗体控件，将英文界面文本按内置映射替换为中文：

- `Control.Text`（标签、按钮、复选框、标签页等）
- `MainMenu` / `ContextMenu` 菜单项
- `ToolStrip` 工具栏按钮及提示文本
- `ListView` 列头
- `StatusBar` 面板
- `ToolTip` 提示文本

映射数据在编译时作为嵌入资源打包进 DLL（`FiddlerTexts_embedded.txt`），运行时无需外部文件。翻译是幂等的，不会重复替换；发生异常时会弹窗提示并停止翻译，不影响 Fiddler 正常运行。

## 编译

需要 .NET Framework 4.x 自带的 `csc.exe`，并引用 Fiddler 安装目录下的 `Fiddler.exe`：

```bat
csc /target:library /out:FiddlerChineseAddon.dll ^
    /r:Fiddler.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll ^
    /resource:FiddlerTexts_embedded.txt,FiddlerChinese.FiddlerTexts.txt ^
    FiddlerChineseAddon.cs
```

## 文件说明

| 文件 | 说明 |
|---|---|
| `FiddlerChineseAddon.cs` | 插件源码 |
| `FiddlerTexts_embedded.txt` | 界面文本映射（编译时嵌入 DLL，运行时不需要） |
| `FiddlerChineseAddon.dll` | 编译好的插件 |

## 已知限制

- 下拉框选项（如 `Do nothing`、`Warn on critical errors`）暂未翻译，避免影响 Fiddler 设置保存
- 部分动态文本（如证书生成器名称、带 IP 的状态栏文本）保留英文
- 映射表基于 Fiddler 6.0.20262 版本界面整理，其他版本可能有个别条目未匹配，未匹配的文本保持英文显示，不影响功能

## 致谢

- 主界面映射来源于原有汉化包 `FiddlerTexts.txt`（原署名：by V雪落有声V），在此致谢
- Fiddler Classic 版权归 Progress Software Corporation 所有，本插件不包含 Fiddler 程序本体

## License

MIT
