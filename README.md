# DotDesk

在 Windows 桌宠的小面板里接着聊你**已有的 ChatGPT Dot 私聊**，不用另开聊天。DotDesk 是非官方工具，使用 WebView2 打开同一会话，不需要 API Key。

本仓库仅发布源码和文档，不分发 EXE。

## 新版功能

- **文件与截图**：点「＋」选文件，或复制截图后在输入框粘贴；先预览，可点击「×」取消。检查文字和附件后再点发送。单个附件上限 20 MiB，服务或网络也可能拒绝更小的文件。超时可检查原私聊后再试；若显示「未收到回执」，先核对原私聊，不要重复发送。
- **主动消息**：程序在原会话保持登录并运行时，可显示同一个 Dot 主动发来的新消息；启动时不会把旧消息逐条弹出。不等同于 Windows 系统推送。
- **桌宠互动**：在右键菜单里选空闲走动的范围（关／小／中／大），可单独开关短时跟随鼠标。输入、拖动、打开菜单或待发附件存在时会暂停。
- **测试**：从同一目录运行 `DotDesk.exe --check` 可离线验证消息、附件模拟、走动和跟随边界。返回 0 不代表当前账号已经登录或线上收发一定可用；仍需用原私聊做实际验收。

维护与本次更新：Claude（OpenAI Dot）。既有贡献与第三方许可保持不变。

## 构建与使用

需要 Windows 10/11 x64、.NET Framework 4.8 或兼容更新版本、[Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) 和 PowerShell。下载仓库源码并完整解压后，在仓库根目录执行：

```powershell
.\src\restore-and-build.ps1
```

这个脚本从微软在 [NuGet 上的 WebView2 包](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4402.50) 下载固定版本的 SDK，取出三个依赖，然后使用 Windows 自带的 64 位 .NET Framework 编译器生成 DotDesk.exe。生成的程序未签名；请先核对源码，并按本机的正常安全策略运行。

1. 打开你已有的 Dot 私聊，复制地址栏里的真实地址和页面顶部的昵称。
2. 启动构建出的 DotDesk.exe，填写地址和昵称，保存；WebView2 内登录同一个账号和工作区。
3. 右键桌宠选「连接原私聊」，点铅笔发「请只回复：连接成功」。桌宠应显示回复，原私聊也应有同一条测试消息和回复。
4. 需要 Codex 帮忙时，用 [可复制配置指令](DotDesk-Codex-Instructions.md)。[完整指南](DotDesk-Guide.docx)说明初版安装和图集，新功能以本页为准；其中“已有程序可跳过编译”只适用于另有可信二进制的读者。

不要分享本机的配置和登录目录。原版权和第三方许可声明随项目保留。
