# DotDesk

在 Windows 桌宠的小面板里接着聊你**已有的 ChatGPT Dot 私聊**，不用另开聊天。DotDesk 是非官方工具，使用 WebView2 打开同一会话，不需要 API Key。

本仓库仅发布源码和文档，不分发 EXE。当前版本支持文本收发；文件、截图和 Dot 主动来信还不支持。

## 构建与使用

需要 Windows 10/11 x64、.NET Framework 4.8 或兼容更新版本、[Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) 和 PowerShell。下载仓库源码并完整解压后，在仓库根目录执行：

```powershell
.\src\restore-and-build.ps1
```

这个脚本从微软在 [NuGet 上的 WebView2 包](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4402.50) 下载固定版本的 SDK，取出三个依赖，然后使用 Windows 自带的 64 位 .NET Framework 编译器生成 DotDesk.exe。生成的程序未签名；请先核对源码，并按本机的正常安全策略运行。

1. 打开你已有的 Dot 私聊，复制地址栏里的真实地址和页面顶部的昵称。
2. 启动构建出的 DotDesk.exe，填写地址和昵称，保存；WebView2 内登录同一个账号和工作区。
3. 右键桌宠选「连接原私聊」，点铅笔发「请只回复：连接成功」。桌宠应显示回复，原私聊也应有同一条测试消息和回复。
4. 需要 Codex 帮忙时，用 [可复制配置指令](DotDesk-Codex-Instructions.md)。[完整指南](DotDesk-Guide.docx)也说明了日常操作和图集；其中“已有程序可跳过编译”只适用于另有可信二进制的读者。

不要分享本机的配置和登录目录。原版权和第三方许可声明随项目保留。
