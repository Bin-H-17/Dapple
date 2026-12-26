![疏影 · Dapple](docs/cover.png)

[English](README.md) · [离线画册和短片](https://github.com/Bin-H-17/dapple-for-codex/releases/tag/v0.4.0) · [题名、画家与借鉴](desktop/ART.md) · [许可](LICENSE)

唐寅画[《桐阴清梦图》](https://www.dpm.org.cn/collection/paint/229559.html)，树下有个人坐在交椅上小憩。「疏影」省去了人物和交椅，树荫下空出来的地方，留给正在工作的人。

疏影在 Windows 版 Codex 和 ChatGPT 窗口的页边绘制九幅小景。四幅合景各有一条线索把左右连起来。朝颜和松间雾居上，睡莲和空山居下。山脚比水面略高。中间留给聊天和输入。

![朝颜与松间雾在上，睡莲和空山在下](docs/placement.png)

上图是代码绘制的模拟页面。实际运行时只显示两边的画，不显示字和印章。[默认窗口](docs/margins.png) · [合景](docs/合景.png) · [浅色](docs/preview.png) · [深色](docs/night.png)

## 先看一会儿

解压[演示包](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.4.0/Dapple-0.4.0-gallery.zip)，在浏览器打开 `Dapple.html`，可逐景播放、暂停、查看作品出处。也可以直接打开 `Dapple.mp4` 看 108 秒无声短片。画册本身可以离线使用，只有点击外部参考链接才访问对应网站。

## 在 Windows 运行

[下载 0.4.0 源码](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/tags/v0.4.0.zip)并解压。需要 Windows x64、.NET Framework 4.8 和 PowerShell。阅读脚本后在解压根目录执行以下命令。

```powershell
& '.\tools\build.ps1' -Test
```

脚本使用系统自带的 C# 编译器，无需管理员权限或下载依赖。它会生成未签名的 `desktop\Dapple.exe`，由你手动启动。回到较宽的 Codex 或 ChatGPT 窗口，默认右上角会出现「桐阴」。

- 单击托盘绿叶收起或展开。右键换景、调浓淡和风速、切换中英文。托盘退出或再次运行同一程序即可关闭。下次启动恢复默认设置。
- 「留白位置」有独立的左右和高度选项。可分别随景，或固定在上、下、左、右。仅在侧栏确已收起时选「已收起侧栏」。字栏较宽时选「加宽正文留白」。
- 深色底请在「浓淡」中选择「深色页面」。「静止」可暂停动画。系统高对比度下收起，系统减少动画时静止。
- 默认只跟随桌面版 Codex 和 ChatGPT。WorkBuddy 与 Claude 是可选的实验适配。浏览器标签不在此版本范围内。

## 九景

| 景名 | 来处 | 等一会儿，会看见什么 |
| --- | --- | --- |
| 桐阴 | [明 · 唐寅《桐阴清梦图》](https://www.dpm.org.cn/collection/paint/229559.html) | 一枝先弯，两片宽叶绕叶柄转过来。 |
| 空山 | [南宋 · 夏圭《山市晴岚》](https://www.metmuseum.org/art/collection/search/36005) | 两只鸟离开近岸，过些时候才到远岸。 |
| 花信 | [江户 · 清原雪信《太平鸟、樱花与竹》](https://www.metmuseum.org/art/collection/search/77204) | 一阵风只带下一瓣，下一瓣要等很久。 |
| 荷听雨 | [清 · 边寿民《荷叶水芦》](https://www.metmuseum.org/art/collection/search/49236) | 水珠沿着叶面走，落下后是三道细纹。 |
| 隙光 | [丹麦 · 哈默修伊《阳光中的微尘》](https://hammershoi.smk.dk/artwork/sunbeams-or-sunshine-dust-motes-dancing-in-the-sunbeams/) | 让浮尘描出窗外的光，光角和色温随本机时刻变化。 |
| 流萤 | [明治 · 铃木松年《宇治川月下萤》](https://www.metmuseum.org/art/collection/search/57166) | 两点光偶遇，同行一小段再分开。 |
| 朝颜 | [江户 · 铃木其一《朝颜图屏风》](https://www.metmuseum.org/art/collection/search/48982) | 右边向上攀，左边往下垂，花架藏在中间。 |
| 松间雾 | [桃山 · 长谷川等伯《松林图屏风》](https://emuseum.nich.go.jp/detail?content_base_id=100151&content_part_id=1&content_pict_id=3&langId=zh&webView=0) | 远松隐进雾里，树根一直没动。 |
| 睡莲 | [法国 · 克洛德·莫奈《睡莲》三联画](https://www.moma.org/collection/works/80220) | 云的倒影比花走得快一些。 |

## 隐私与边界

程序读取前台窗口进程名、窗口类、几何与可见状态、缩放、少量遮挡采样、系统辅助功能偏好、本地时间和距上次输入的时间。它不读聊天、标题或具体按键，不截屏、不联网、不写配置、不注入宿主、不设置自启动。装饰是独立的鼠标可穿透窗口。

页边位置按窗口几何估算。侧栏宽度、分栏、缩放、字号和界面变化都可能造成偏差。窄窗可能只剩一侧或全部收起。共享整个屏幕时可能连同疏影一起录入，可以先单击收起。

## 制作画册

以下步骤可选。静态预览使用本机中文字体。生成短片需要 PowerShell 7.4 或更新版本、带 libx264 的 FFmpeg，组装画册使用 Python 3.11 标准库。先确认工具路径对应可信的本机安装。

```powershell
& '.\tools\build.ps1' -VerifyOnly -Preview
& '.\tools\make-demo.ps1' -Ffmpeg (Get-Command ffmpeg.exe -CommandType Application | Select-Object -First 1).Source
python -I -B -X utf8 '.\tools\booklet.py'
```

画册写入 `docs/九景.html`，短片写入 `docs/Dapple.mp4`。可选的 `tests/booklet.py` 需要已安装的 Playwright for Python 与 Microsoft Edge，在独立离线环境里核对播放和出处。它们都不是运行桌面程序的依赖。

## 参考与许可

灵感来自 [liliMozi 的 Hanako 树影](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/desktop/src/react/components/LeavesOverlay.tsx)。题名、每一景从画里取了什么、具体使用的工具及其关系见 [ART.md](desktop/ART.md)。程序未移植外部项目源码或影片，也没有放入馆藏图。疏影是独立项目，与 OpenAI 无关。

本项目源码公开，使用 **[PolyForm Noncommercial 1.0.0](LICENSE)**。可在许可范围内学习、使用、修改和分享。分发时请一并提供许可文本或官方链接，并传递 [NOTICE](NOTICE) 中规定的声明。收费版、付费插件等未获本许可允许的商业用途，须事先另获权利人授权。具体范围以许可原文为准。

[如何添一景](CONTRIBUTING.md) · [引用项目](CITATION.cff)
