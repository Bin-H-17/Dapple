![Dapple · 疏影 — Nine quiet scenes for Windows](docs/cover.png)

[简体中文](README.zh-CN.md) · [Gallery and silent film](https://github.com/Bin-H-17/dapple-for-codex/releases/tag/v0.5.0) · [Art and credits](desktop/ART.md) · [Noncommercial license](https://polyformproject.org/licenses/noncommercial/1.0.0)

Partway down a page, a few words near the upper right brighten by a shade as a broad leaf turns edgewise in a passing gust, letting the plain paper show through. Among the branches a small sparrow sometimes appears—pausing on a swaying twig for a moment, or gliding straight past through the leaves. When the wind drops, the foliage settles back into place and the page carries on unchanged.

**Dapple brings nine quiet scenes to the Codex and ChatGPT desktop apps on Windows.** The default scene, *In the Shade*, casts a faint canopy across the top few lines of text, while the other eight stay in the margins. Typing, selecting text, and following links work as usual through the shade.

![A sparrow on a branch in the upper right of a simulated reading page](docs/sparrow.png)

*The reading sample uses invented text. [Full size](docs/sparrow.png) · [Four paired scenes](docs/placement.png) · [Four inscriptions](docs/合景.png) · [Light gallery](docs/preview.png) · [Dark gallery](docs/night.png)*

## Watch the nine scenes

[Download the gallery package](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.5.0/Dapple-0.5.0-gallery.zip) and unzip it. Open `Dapple.html` to browse the nine scenes in Chinese or play `Dapple.mp4`. You can also download just the [offline booklet](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.5.0/Dapple-0.5.0.html) or the [108-second silent film](https://github.com/Bin-H-17/dapple-for-codex/releases/download/v0.5.0/Dapple-0.5.0.mp4). The booklet includes the film. Only the external reference links need a connection.

The film shows the [corner view of In the Shade](docs/桐阴.png). For the canopy across the page and its occasional sparrow, build the desktop app from [the 0.5.0 source](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/tags/v0.5.0.zip). This release contains no prebuilt executable.

## Run on Windows

Tested on Windows 11 x64 with .NET Framework 4.8. You’ll also need PowerShell and a supported desktop app. [Download the main branch](https://github.com/Bin-H-17/dapple-for-codex/archive/refs/heads/main.zip), extract it into a fresh folder and review the script. From the folder containing this README, run

```powershell
& '.\tools\build.ps1' -Test
```

The script uses the framework’s C# compiler and runs the tests. It requires no administrator rights and downloads no dependencies. After the tests pass, run `desktop\Dapple.exe` and bring a wide Codex or ChatGPT window to the front. The local build is unsigned.

- **Click the leaf** in the notification area to hide or show the scene. Right-click to change it or quit. Running the same executable again also quits.
- Right-click the leaf and uncheck **Shade across text** to restore the corner view. This option appears only in **In the Shade** and applies to Codex and ChatGPT. Choosing a specific side, **Lower margins** or **Allow for wider text** turns it off. Checking it again restores automatic placement.
- With **Shade across text** enabled, choose **A Brief Visit → Invite once** to call a sparrow. It may glide straight across toward the upper left, or pause on one of four swaying branches, occasionally hopping to a nearby twig to rest again. Its shadow stays as faint as the leaves as it crosses a line or two of text. Uncheck **Occasional visits** to keep only foliage between manual invitations. Visits pause when there is too little room and respect both **Still** and Windows reduced motion.
- **Placement** lets you follow the scene, use one margin or both, and move the scene up or down. Select **Sidebar is closed** only when it is. If the conversation is wide, try **Allow for wider text**.
- With **In the Shade** selected, the canopy rests nearly still between gusts, stirring as a breeze moves through and settling back again. Shadows follow local time—shortest at noon and stretching farther in the morning and evening—while **Still** freezes both breeze and light angle. The shade eases in when you return to the window and vanishes immediately when you switch to another app.
- **Intensity** includes a dark background option. **Motion** controls the breeze. **Still** freezes it. Windows high contrast hides the panels. Reduced motion keeps them still.
- Switch between English and 中文 in the tray menu. Choices last for this session. WorkBuddy and Claude are experimental, opt-in targets. Browser tabs are outside the scope of this version.

## A view across the page

In Tang Yin’s painting, a man naps in a folding chair beneath a parasol tree. We left out the man and his chair, leaving the shade open for the page before you.

| Scene | What to look for |
| --- | --- |
| In the Shade · 桐阴 | Leaves turn in a passing breeze. A sparrow may pause on an existing branch or glide straight past. |
| Distant Hills · 空山 | Two birds leave the near bank and, a moment later, reappear along the far shore. |
| Cherry Blossom · 花信 | A single petal comes loose, leaving the branch still long after. |
| Rain on Lotus · 荷听雨 | A drop gathers along the leaf, slips off the tip, and opens three fine ripples. |
| Sunbeam · 隙光 | Dust motes drift into a slant of light whose angle and warmth follow local time. |
| Fireflies · 流萤 | Two warm lights meet beside the dark grass, travel briefly side by side, and part. |
| Morning Glories · 朝颜 | One vine climbs the right edge while another hangs down the left from an unseen trellis. |
| Pines in Mist · 松间雾 | Two depths of mist pass through the grove while the roots hold still. |
| Water Lilies · 睡莲 | The blossoms hold near their place on the water as reflected clouds slide past beneath. |

[Art notes](desktop/ART.md) trace each scene to its source painting and record the details borrowed from it.

## What the app can see

The app checks the foreground process name, window class, visibility, position, display scale, occlusion and accessibility settings. In the Shade and Sunbeam use the local clock. Neither needs your location. With motion and **Dim during input** enabled, the app asks Windows how long it has been since the last input. It does not read chat text, window titles or individual keystrokes. It makes no screenshots, sends no network requests, stores no preferences and makes no changes to the host app. Windows renders the scenes in separate click-through panels.

The program estimates the text column from the window geometry. Custom panes, zoom, sidebar widths and future layout changes can move text outside the estimated column. Narrow windows can lose one or both panels. A recording or screen share may capture the decoration. Click the leaf to hide it.

## License and credits

Dapple is source-available under the [PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0). You may use, modify and share it for permitted purposes. When sharing copies, including the booklet or film on its own, pass on the [license text](LICENSE) or its official URL and all required notices in [NOTICE](NOTICE). Commercial uses outside these terms require separate permission.

[Art and credits](desktop/ART.md) covers the names, paintings, Hanako’s influence and the tools used. Generative AI assisted with code and editing. The project’s C# renderer draws every scene. This independent project has no affiliation with OpenAI.

[Add a scene](CONTRIBUTING.md) · [Citation metadata](CITATION.cff) · [Build the optional film and booklet](README.zh-CN.md#制作画册)
