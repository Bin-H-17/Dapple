![疏影 · Dapple](docs/cover.png)

[English](README.md) · [九景画册与无声短片](https://github.com/Bin-H-17/dapple-for-codex/releases/tag/v0.5.0) · [作品与借鉴](desktop/ART.md) · [非商业许可原文](https://polyformproject.org/licenses/noncommercial/1.0.0)

读到一页中间，右上角那几行字的底色有时会亮起一小块，是一片宽大的梧桐叶被风带偏，从淡影里漏出原本的纸色。枝叶间偶尔有只小雀，有时在细枝上安静歇一会儿，有时只从上方掠过。等风收住，叶片转回原位，影子重新覆回字面，一切照旧。

**疏影为 Windows 版的 Codex 和 ChatGPT 添了九幅安静的小景。** 默认的「桐阴」从窗口上缘落下，淡淡覆在开头几行字上，其余八景留在页边。打字、选字、点链接一概照常，画面不挡手，也不抢焦点。

![桐阴，模拟阅读页右上方的枝头停着一只雀](docs/sparrow.png)

*上图用自拟文字演示「树影入页」。[看原尺寸](docs/sparrow.png) · [四幅合景](docs/placement.png) · [四景题签](docs/合景.png) · [浅色九景](docs/preview.png) · [深色九景](docs/night.png)*

## 先看一会儿

[下载九景画册包](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.5.0/Dapple-0.5.0-gallery.zip)，解压后打开 `Dapple.html` 逐景翻看，或播放 `Dapple.mp4`。也可单独下载[离线画册](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.5.0/Dapple-0.5.0.html)或 [108 秒无声短片](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.5.0/Dapple-0.5.0.mp4)。画册已内嵌短片，只有点开外部出处链接时才会联网。

画册里的「桐阴」沿用[页角构图](docs/桐阴.png)。若想让叶影落上正文，等一等枝头那只小雀，请从 [0.5.0 源码](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/tags/v0.5.0.zip)构建桌面程序。此版不提供编译好的程序。

## 在 Windows 运行

在 Windows 11 x64、.NET Framework 4.8 上测试。另需 PowerShell 和目标桌面应用。[下载主分支源码](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/heads/main.zip)，解压到新的文件夹，在含 README 的目录核对脚本后运行以下命令。

```powershell
& '.\tools\build.ps1' -Test
```

脚本调用系统的 C# 编译器并运行测试，无需管理员权限，不下载依赖。测试通过后手动启动 `desktop\Dapple.exe`，回到较宽的 Codex 或 ChatGPT 桌面窗口。自行编译的程序没有发行商数字签名。

- 「桐阴」里，风歇时叶片几乎不动，过上一阵才有风掠过，带着叶子依次翻面，随后又静下来。树影按电脑的本地时刻伸缩，正午最短，早晚伸得更远。勾选「静止」会同时定住风与日影。切回窗口时树影渐显，切往其他应用即刻隐藏。
- 单击托盘绿叶收起或展开。右键换景、调浓淡和风速、切换中英文。托盘退出或再次运行同一程序即可关闭。下次启动恢复默认设置。
- 右键取消「树影入页」可回到[页角版](docs/margins.png)。这一项仅在「桐阴」下出现，只对 Codex 和 ChatGPT 生效。指定左右、选择「靠下」或「加宽正文留白」会自动关闭入页。重新勾选会恢复随景布局。
- 开启「树影入页」后，可右键选择「枝头来客 → 请它来一次」。小雀有时自右向左上方径直掠过，有时在原有的四根枝条里挑一根歇脚，偶尔还会跳往邻枝再待片刻。它的影子和叶影一样淡，飞过时可能经过几行正文。若只想保留树影、关掉随机来访，取消勾选「偶尔来访」即可。画幅不够时它会暂避，留出足够空间便会恢复。勾选「静止」或系统开启减少动画时也会停访。
- 「留白位置」有独立的左右和高度选项。可分别随景，或固定在上、下、左、右。仅在侧栏确已收起时选「已收起侧栏」。字栏较宽时选「加宽正文留白」。
- 深色底请在「浓淡」中选择「深色页面」。「静止」可暂停动画。系统高对比度下收起，系统减少动画时静止。
- 默认只跟随桌面版 Codex 和 ChatGPT。WorkBuddy 与 Claude 是可选的实验适配。浏览器标签不在此版本范围内。

## 九景

唐寅的《桐阴清梦图》里，原本有人在梧桐树下倚着交椅小睡。我们省去了人和交椅，树底下空出的那块阴凉，正好留给你读的这一页。

| 景名 | 等一会儿，会看见什么 |
| --- | --- |
| 桐阴 | 小雀偶尔在原枝上歇一歇，有时径直飞过，枝条照旧随风摇晃。 |
| 空山 | 两只飞鸟离开近岸，过上一阵，才在远岸重新露面。 |
| 花信 | 风过只带走一瓣，再看那枝花，半天也没有动静。 |
| 荷听雨 | 水珠顺着叶面滑落，入水后散开三道细纹。 |
| 隙光 | 几粒微尘浮进斜光，光线的倾角与色温随本地时刻移换。 |
| 流萤 | 两点暖光在暗草边偶遇，同行一小段，又各自转弯分开。 |
| 朝颜 | 右边顺势向上攀去，左边从高处垂下，空白处藏着一座花架。 |
| 松间雾 | 两层雾先后穿过林子，远松隐入雾中，树根始终没动。 |
| 睡莲 | 花和浮叶几乎停在原处，水里的天光与云影已经移开。 |

每幅小景对应的原作、馆藏链接与具体借鉴的细节，都列在「[九景的来处](desktop/ART.md)」中。

## 隐私与边界

程序检查前台进程名、窗口类、位置、大小、可见状态、缩放、局部遮挡和系统辅助功能偏好。「桐阴」和「隙光」按本地时刻调整投影，无需定位。仅在画面有动画且开启「操作时稍淡」时，程序向 Windows 查询距上次输入的时间。程序不读聊天、标题或具体按键，不截屏、不联网、不写配置、不注入宿主、不设置自启动。装饰是独立的鼠标可穿透窗口。

页边位置按窗口几何估算。侧栏宽度、分栏、缩放、字号和界面变化都可能造成偏差。窄窗可能只剩一侧或全部收起。共享整个屏幕时可能连同疏影一起录入，可以先单击收起。

## 制作画册

在本地工作树运行 `& '.\tools\build.ps1' -VerifyOnly -Reading`，可单独生成 `tests/out/reading.png`。再运行 `& '.\tests\out\Preview.exe' --visitor` 可生成落枝样张 `tests/out/sparrow.png`。样张均使用模拟页面，九景画册保留原来的页角版。

以下步骤可选。静态预览使用本机中文字体。生成短片需要 PowerShell 7.4 或更新版本、带 libx264 的 FFmpeg，组装画册使用 Python 3.11 标准库。先确认工具路径对应可信的本机安装。

```powershell
& '.\tools\make-demo.ps1' -Ffmpeg (Get-Command ffmpeg.exe -CommandType Application | Select-Object -First 1).Source
python -I -B -X utf8 '.\tools\booklet.py'
```

制作脚本会重新绘制仓库内的预览图，请在干净副本中运行。画册写入 `docs/九景.html`，短片写入 `docs/Dapple.mp4`。可选的 `tests/booklet.py` 需要已安装的 Playwright for Python 与 Microsoft Edge，在独立离线环境里核对播放和出处。它们都不是运行桌面程序的依赖。

## 许可与出处

本项目源码公开，采用 [PolyForm Noncommercial License 1.0.0（官方原文）](https://polyformproject.org/licenses/noncommercial/1.0.0)。可在许可范围内使用、修改和分享。分发本项目或其中的示例（包括单独转发画册或短片）时，请一并提供[许可文本](LICENSE)或官方链接，并传递 [NOTICE](NOTICE) 中规定的声明。收费版、付费插件等未获本许可允许的商业用途，须事先另获权利人授权。

题名、九景的画作、Hanako 带来的启发和开发工具详见[作品与借鉴](desktop/ART.md)。开发和文案编辑使用了生成式 AI 辅助，所有画面由本项目的 C# 程序绘制。疏影是独立项目，与 OpenAI 无关。

[如何添一景](CONTRIBUTING.md) · [引用项目](CITATION.cff)
