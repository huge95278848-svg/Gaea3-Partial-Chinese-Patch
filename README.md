# Gaea 3.0 Partial Chinese Localization Patch

**Gaea 3.0 部分汉化补丁** · 简体中文 · Windows x64 · 仅适配 **3.0.0.3000**

[**下载免安装版 ZIP**](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/releases/download/v1.0.0/Gaea3-ZH-v1.0.0-win-x64.zip)　·　[发布记录](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/releases/tag/v1.0.0)　·　[English](#english)　·　[反馈问题](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/issues)

通过独立启动器使用中文菜单、节点名和常用参数。按 **Ctrl + Alt + Shift + L** 可随时切回英文，方便对照英文教程。补丁不包含 Gaea 本体，请先安装可正常运行的原版软件。

## 快速开始

1. 保存工程并退出所有 Gaea 窗口。
2. 下载 [`Gaea3-ZH-v1.0.0-win-x64.zip`](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/releases/download/v1.0.0/Gaea3-ZH-v1.0.0-win-x64.zip)，完整解压到独立、可写的文件夹。路径中请避免英文分号 `;`。GitHub 自动生成的 **Source code** 压缩包仅供开发使用。
3. 双击 **`启动 Gaea 中文版.exe`**。如果出现选择窗口，指向原版安装目录中的 `Gaea.exe`。启动器、`GaeaZH.dll` 和 `lang` 文件夹需放在一起。
4. 从中文界面的 **文件 → 打开** 载入工程。双击 `.terrain` 仍会使用原有的文件关联。

**恢复英文**　关闭 Gaea，使用原版入口启动即可。需要移除补丁时，退出 Gaea 后删除独立的补丁文件夹。无需覆盖或删除 Gaea 安装文件。

## 翻译范围

| 内容 | v1.0.0 |
| --- | --- |
| 界面 | 主菜单、工具箱、常用按钮、部分设置与参数 |
| 词表 | 3,431 条文本匹配规则，包含不同拼写，覆盖本机帮助目录列出的 176 个节点名称 |
| 节点速查 | 解压后用浏览器打开 `节点中英速查.html`，可离线检索 177 个条目，其中 171 个链接到造物集手册 |
| 英文保留项 | 部分弹窗、富文本提示、搜索框、系统对话框和自绘区域 |

例如，搜“山脉”可找到 **MountainRange** 和快捷码 **mr**。在 Gaea 里请使用英文名或原有快捷码搜索。速查页仅在打开外部手册链接时需要联网。

## 注意事项

- **版本校验**　启动器会检查原版 `Gaea.exe` 和 `Gaea.dll` 的 SHA-256。若更新后无法匹配，请使用原版入口并等待适配。
- **下载校验**　发布的程序未经数字签名。请从本仓库的 Releases 下载，核对下方校验值。遇到系统拦截请检查源码和来源，保留安全防护。
- **使用边界**　补丁按界面文本匹配，同名自定义标签可能暂时显示为中文。短词可能有歧义，窄面板可能截字。遇到不确定的操作请切回英文核对。
- **测试范围**　已在 Windows x64 测试启动、文件菜单、山脉节点生成、二维与三维预览和语言切换。尚未逐一验证所有节点、长时间运行和完整导出流程。重要工程请先备份。
- **反馈问题**　请在 [Issues](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/issues) 中提供 Gaea 完整版本号、补丁版本、操作步骤、英文原词和建议译名。截图请遮挡个人信息及项目路径。

### 核对下载文件

在 ZIP 所在目录打开 PowerShell 并运行

```powershell
Get-FileHash -Algorithm SHA256 .\Gaea3-ZH-v1.0.0-win-x64.zip
```

v1.0.0 的 [SHA-256](SHA256SUMS) 如下，比较时忽略字母大小写。

```text
16e8ed93bfa8ed1c8507dde30497f9f911d38727b9d38ad2208367f5237868f2
```

## 来源与致谢

本补丁由 **ChatGPT 生成**。中文术语和节点索引参考了 **造物集《Gaea 3 手册》** 的目录及部分节点说明，并与 Gaea 3.0.0.3000 本机帮助目录交叉核对。感谢造物集整理中文资料。译名可能有误，欢迎指正。

**手册原址**　[https://docs.zaovu.com/3gaea3/](https://docs.zaovu.com/3gaea3/)

这是独立的非官方社区项目，与 QuadSpinner 和造物集无隶属关系。补丁不提供原版软件、授权文件或手册全文。

## English

[**Download the portable ZIP**](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/releases/download/v1.0.0/Gaea3-ZH-v1.0.0-win-x64.zip) · [Release notes](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/releases/tag/v1.0.0) · [Report an issue](https://github.com/huge95278848-svg/Gaea3-Partial-Chinese-Patch/issues)

This unofficial patch adds Simplified Chinese labels to menus, nodes and common parameters in **Gaea 3.0.0.3000 for Windows x64**. ChatGPT generated the patch using the [Gaea 3 Chinese manual by 造物集](https://docs.zaovu.com/3gaea3/) and the installed help index as terminology references. This project is independent of QuadSpinner and 造物集.

1. Install Gaea separately. Save your work and close all Gaea windows.
2. Download `Gaea3-ZH-v1.0.0-win-x64.zip` from Releases. Extract the entire archive to a writable folder outside the Gaea installation. Avoid semicolons in the path.
3. Run `启动 Gaea 中文版.exe`. Select the original `Gaea.exe` if prompted. Press **Ctrl + Alt + Shift + L** in the main window to switch languages.
4. Use English node names or shortcodes in Gaea. Open `节点中英速查.html` for the searchable bilingual index. To remove the patch, quit Gaea and delete the extracted patch folder.

The release binaries are unsigned. Verify the ZIP against [SHA256SUMS](SHA256SUMS). The launcher checks both original Gaea binaries and stops if the build differs. Some prompts and custom controls remain in English. Matching text can affect the display of custom labels. Back up important projects and check ambiguous wording in English. Full export workflows and prolonged sessions have not been verified.

## 实现与构建 · Development

启动器只为新开的 Gaea 进程设置 `DOTNET_STARTUP_HOOKS`。翻译模块在启动时清除该进程中的此变量，再通过 WPF 接口翻译可见文本。补丁不替换安装文件，不写入系统级环境变量，也不修改文件关联。补丁目录内的 `status.txt` 记录加载情况。

The launcher loads a process-local .NET startup hook. The module translates WPF display text using [the editable dictionary](lang/zh-CN.tsv). Restart the launcher after editing the second column of the UTF-8 TSV. Keep the tab separator intact.

To build from source on Windows, use PowerShell 7 with Roslyn (tested on 7.7), the .NET 10 Desktop Runtime x64 and the .NET Framework 4 C# compiler. Run these commands from the repository root.

```powershell
./src/Build.ps1
./src/Index.ps1
```

The first command builds the launcher and translation module. The second generates the offline node index. The portable ZIP already includes all three files.

