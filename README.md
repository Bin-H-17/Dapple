![疏影 · Dapple — Nine scenes for Codex and ChatGPT on Windows](docs/cover.png)

[简体中文](README.zh-CN.md) · [Gallery and silent film](https://github.com/Bin-H-17/dapple-for-codex/releases/tag/v0.4.0) · [Art and credits](desktop/ART.md) · [License](LICENSE)

In Tang Yin’s [painting of a man resting under a tree](https://www.dpm.org.cn/collection/paint/229559.html), a folding chair sits in the shade. Dapple leaves out the man and his chair. The open space under the branches is where you work.

Dapple adds small, animated scenes to the margins of a wide **Codex or ChatGPT desktop window on Windows**. A leaf turns in the breeze. A pair of birds leaves one bank and reappears across the page. The center stays available for your conversation.

![Four simulated windows showing morning glories and pines above, water lilies and distant hills below](docs/placement.png)

The preview uses a simulated page. The app draws only the margins. [Light gallery](docs/preview.png) · [Dark gallery](docs/night.png) · [Paired scenes](docs/合景.png)

## Try it

The [offline gallery](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.4.0/Dapple-0.4.0-gallery.zip) includes a 108-second silent film and a Chinese booklet with nine playable chapters. No installation or sign-in is needed. Open `Dapple.mp4` to watch the film or `Dapple.html` to choose a scene. Only the external reference links require a connection.

For the tray app, download the [source for 0.4.0](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/tags/v0.4.0.zip), extract it, and review the build script. Use PowerShell in the extracted folder on **Windows x64 with .NET Framework 4.8**. The script calls the framework's C# compiler. It does not install dependencies, add a service, or start the app.

```powershell
& '.\tools\build.ps1' -Test
```

Run `desktop\Dapple.exe`, then bring a wide Codex or ChatGPT window to the front. The default scene casts leaves across the upper right. A locally built executable is unsigned.

- **Click the leaf** in the notification area to hide or show the scene. Right-click to change it or quit. Running the same executable again also quits.
- **Placement** lets you follow the scene, use one margin or both, and move the scene up or down. Select **Sidebar is closed** only when it is. If the conversation is wide, try **Allow for wider text**.
- **Intensity** includes a dark background option. **Motion** controls the breeze. **Still** freezes it. Windows high contrast hides the panels. Reduced motion keeps them still.
- Switch between English and 中文 in the tray menu. Choices last for this session. WorkBuddy and Claude are experimental, opt-in targets. Browser tabs are outside the scope of this version.

## A view across the page

| Scene | What to look for | Reference |
| --- | --- | --- |
| In the Shade · 桐阴 | A broad leaf turns after the twig bends. | [Tang Yin](https://www.dpm.org.cn/collection/paint/229559.html) |
| Distant Hills · 空山 | The birds cross the gap out of sight. | [Xia Gui](https://www.metmuseum.org/art/collection/search/36005) and [Ma Yuan](https://theme.npm.edu.tw/selection/Article.aspx?sNo=04000966) |
| Cherry Blossom · 花信 | A single petal comes loose. | [Kiyohara Yukinobu](https://www.metmuseum.org/art/collection/search/77204) |
| Rain on Lotus · 荷听雨 | A drop reaches the tip and sends out ripples. | [Bian Shoumin](https://www.metmuseum.org/art/collection/search/49236) |
| Sunbeam · 隙光 | Dust catches the light. Its angle changes with local time. | [Vilhelm Hammershøi](https://hammershoi.smk.dk/artwork/sunbeams-or-sunshine-dust-motes-dancing-in-the-sunbeams/) |
| Fireflies · 流萤 | Two lights travel together briefly at dusk. | [Suzuki Shōnen](https://www.metmuseum.org/art/collection/search/57166) |
| Morning Glories · 朝颜 | One vine climbs and the other hangs from an unseen trellis. | [Suzuki Kiitsu](https://www.metmuseum.org/art/collection/search/48982) |
| Pines in Mist · 松间雾 | Two depths of mist pass through the same grove. | [Hasegawa Tōhaku](https://emuseum.nich.go.jp/detail?content_base_id=100151&content_part_id=1&content_pict_id=3&langId=zh&webView=0) |
| Water Lilies · 睡莲 | The reflections move faster than the flowers. | [Claude Monet](https://www.moma.org/collection/works/80220) |

## What the app can see

The app uses the foreground process name, window class, visibility, position, display scale, a few occlusion checks, system accessibility flags, local time and time since the last input. It does not read chat text, window titles or individual keystrokes. It makes no screenshots, sends no network requests, stores no preferences and makes no changes to the host app. Windows renders the scenes in separate click-through panels.

Margin widths are estimates. Custom panes, zoom, sidebar widths and future layout changes can move text outside the estimated column. Narrow windows can lose one or both panels. A recording or screen share may capture the decoration. Click the leaf to hide it.

## Origins and reuse

The Chinese name comes from [a plum blossom poem by Lin Bu](https://dfzb.suzhou.gov.cn/dfzb/fzxh/201704/298ecfc1035f44b4b24ed541427af4d5.shtml). The English name draws on Gerard Manley Hopkins’s [*Pied Beauty*](https://www.poetryfoundation.org/poems/44399/pied-beauty). The first leaf shadows were inspired by [liliMozi’s Hanako](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/desktop/src/react/components/LeavesOverlay.tsx). The [credits](desktop/ART.md) document the choices, including the influence of [Designing Calm Technology](https://calmtech.com/papers/designing-calm-technology). All scenes and motion are drawn in C#. No Hanako source, video, museum reproductions or chat captures are included.

**Source available under [PolyForm Noncommercial 1.0.0](LICENSE).** Use, modification and sharing are permitted on the terms of that license. Pass on the terms or their official URL and the required lines in [NOTICE](NOTICE). For commercial uses outside those terms, obtain separate permission from the rights holder first. This is an independent project, unaffiliated with OpenAI.

[Add a scene](CONTRIBUTING.md) · [Citation metadata](CITATION.cff) · [Build the optional film and booklet](README.zh-CN.md#制作画册)
