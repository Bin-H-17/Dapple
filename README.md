![Dapple · 疏影 — Nine quiet scenes for Windows](docs/cover.png)

[简体中文](README.zh-CN.md) · [Gallery and silent film](https://github.com/Bin-H-17/dapple-for-codex/releases/tag/v0.4.0) · [Art and credits](desktop/ART.md) · [Noncommercial license](https://polyformproject.org/licenses/noncommercial/1.0.0)

A leaf turns edgewise and lets a little daylight through at the end of a line. There’s a sparrow on the twig below it. I couldn’t tell you when it came. I could tell you, to the word, where I was when it left.

In our first drawing the sparrow brought its own branch. No tree is quite that obliging. We rubbed it out. There were good perches there all along.

**Dapple brings nine quiet scenes to the Codex and ChatGPT desktop apps on Windows.** In the Shade, the default scene, casts a faint shadow over the first few lines of text. The other eight stay in the margins. You can type, select text and follow links through the shade.

![A sparrow on a branch in the upper right of a simulated reading page](docs/sparrow.png)

*The reading sample uses invented text. [Full size](docs/sparrow.png) · [Four paired scenes](docs/placement.png) · [Light gallery](docs/preview.png) · [Dark gallery](docs/night.png)*

## Watch the nine scenes

The [offline gallery](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.4.0/Dapple-0.4.0-gallery.zip) includes a 108-second silent film. Unzip it and open `Dapple.mp4`, or open `Dapple.html` in a browser to choose a chapter in the Chinese booklet. Only the external reference links need a connection.

The gallery shows the [corner view from 0.4.0](docs/桐阴.png). For the wider shade and its occasional visitor, build the current main branch. No prebuilt executable is distributed.

## Run on Windows

Tested on Windows 11 x64 with .NET Framework 4.8. You’ll also need PowerShell and a supported desktop app. [Download the main branch](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/heads/main.zip), extract it into a fresh folder and review the script. From the folder containing this README, run

```powershell
& '.\tools\build.ps1' -Test
```

The script uses the framework’s C# compiler and runs the tests. It requires no administrator rights and downloads no dependencies. After the tests pass, run `desktop\Dapple.exe` and bring a wide Codex or ChatGPT window to the front. The local build is unsigned.

- **Click the leaf** in the notification area to hide or show the scene. Right-click to change it or quit. Running the same executable again also quits.
- Right-click the leaf and uncheck **Shade across text** to restore the corner view. This option appears only in **In the Shade** and applies to Codex and ChatGPT. Choosing a specific side, **Lower margins** or **Allow for wider text** turns it off. Checking it again restores automatic placement.
- With **Shade across text** on, choose **A Brief Visit → Invite once** to invite a sparrow. It may pass overhead or pause on one of four swaying branches before flying on to the upper left. Occasionally it hops to a nearby twig and rests again. Its faint shadow can cross a line of text. Uncheck **Occasional visits** to keep only the leaves between invitations. Visits pause in small windows and respect **Still** and Windows reduced motion.
- **Placement** lets you follow the scene, use one margin or both, and move the scene up or down. Select **Sidebar is closed** only when it is. If the conversation is wide, try **Allow for wider text**.
- With **In the Shade** selected, the leaves barely stir between gusts. The shadow is shortest at local noon and stretches farther in the morning and evening. **Still** freezes both the breeze and the angle of the light. The shade eases in when you return and the panels disappear immediately when you switch to another app.
- **Intensity** includes a dark background option. **Motion** controls the breeze. **Still** freezes it. Windows high contrast hides the panels. Reduced motion keeps them still.
- Switch between English and 中文 in the tray menu. Choices last for this session. WorkBuddy and Claude are experimental, opt-in targets. Browser tabs are outside the scope of this version.

## A view across the page

In a painting by Tang Yin, a man naps in a folding chair under a tree. We left out the man and his chair. There was just room in the shade for a page.

| Scene | What to look for |
| --- | --- |
| In the Shade · 桐阴 | A sparrow may linger on a branch or fly straight past. |
| Distant Hills · 空山 | Two birds leave one bank. A moment later, they reach the other. |
| Cherry Blossom · 花信 | A single petal comes loose. |
| Rain on Lotus · 荷听雨 | A drop reaches the tip and sends out ripples. |
| Sunbeam · 隙光 | Dust catches the light. Its angle changes with local time. |
| Fireflies · 流萤 | Two lights travel together briefly at dusk. |
| Morning Glories · 朝颜 | One vine climbs and the other hangs from an unseen trellis. |
| Pines in Mist · 松间雾 | Two depths of mist pass through the same grove. |
| Water Lilies · 睡莲 | A cloud slips past a lily without moving it. |

[Art notes](desktop/ART.md) trace each scene to a painting and explain what we borrowed from it.

## What the app can see

The app checks the foreground process name, window class, visibility, position, display scale, occlusion and accessibility settings. In the Shade and Sunbeam use the local clock. Neither needs your location. With motion and **Dim during input** enabled, the app asks Windows how long it has been since the last input. It does not read chat text, window titles or individual keystrokes. It makes no screenshots, sends no network requests, stores no preferences and makes no changes to the host app. Windows renders the scenes in separate click-through panels.

The program estimates the text column from the window geometry. Custom panes, zoom, sidebar widths and future layout changes can move text outside the estimated column. Narrow windows can lose one or both panels. A recording or screen share may capture the decoration. Click the leaf to hide it.

## License and credits

Dapple is source-available under the [PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0). You may use, modify and share it for permitted purposes. When sharing copies, including the booklet or film on its own, pass on the [license text](LICENSE) or its official URL and all required notices in [NOTICE](NOTICE). Commercial uses outside these terms require separate permission.

[Art and credits](desktop/ART.md) covers the names, paintings, Hanako’s influence and the tools used. All scenes are drawn in C#. This independent project has no affiliation with OpenAI.

[Add a scene](CONTRIBUTING.md) · [Citation metadata](CITATION.cff) · [Build the optional film and booklet](README.zh-CN.md#制作画册)
