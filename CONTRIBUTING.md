# Add a scene · 添一景

Start with a work you spent time with, a single quiet movement, and the part of the page you mean to leave empty. A pair of panels needs a clear reason to share one view—in Morning Glories, a vine climbs one edge while its trailing tips hang down the other.

1. Add a link and a note to [the credits](desktop/ART.md). Say which choice came from the reference. Keep code, artwork, external assets and their licenses distinct. Only contribute material you have permission to share.
2. Append to `Scene` in [Garden.cs](src/Garden.cs). Set the painter, label, palette, timing and compositing path. Add translations in [MenuText.cs](src/MenuText.cs). List new files explicitly in [build.ps1](tools/build.ps1).
3. A margin panel uses a 360 × 400 drawing area. See [Botany.cs](src/Botany.cs) for hinged leaves and [Screens.cs](src/Screens.cs) for a shared scene. Keep soft edges and leave room for motion. The narrower bank is cropped at the scale of the other one.
4. Set the default sides and height in [Target.cs](src/Target.cs). Reserve the toolbar and composer. Keep the conversation clear for margin scenes. Only [the wide shade](src/Canopy.cs) crosses text, with a per-pixel opacity cap. Run `-VerifyOnly -Reading -Test` to check the reading sample. Preserve click-through, no activation, high contrast, reduced motion and the offline boundary.
5. Run `& '.\tools\build.ps1' -Test -Preview -VerifyOnly` on Windows. Check narrow, wide, light and dark views. Update the gallery data, renderer, grid, chapter count, duration checks and tests together if the scene count changes.

For an issue or a pull request, describe the visible change, the expected placement and the configuration you tested. Use a synthetic window from [Preview.cs](tests/Preview.cs). Please leave real conversations, screenshots of private desktops, tokens, logs and local paths out of reports.

## 中文

先选一件有出处的作品、一个克制的动势，以及页上需要留白的位置。合景的两侧之间应当有实在的联系，比如共用一株藤、一片雾或一池水。页角景则始终避开正文。「桐阴」的入页版单独限制正文区的浓度，并保留切回页角的选项。

把作品、馆藏链接和具体借鉴点写在 [ART.md](desktop/ART.md)。注明外部代码、素材和许可，只提交有权分享的内容。修改场景表、画笔、左右与高度选择后，同步更新中英文菜单、画册和测试。请用模拟页面说明效果，避开个人聊天、私密截图、凭据和本机路径。

## Rights · 贡献授权

Use [LICENSE](LICENSE) and [NOTICE](NOTICE) for this project. When sharing the software or its examples, pass on the terms or their official URL and all required notices. The standard license does not require a public source release of every modification.

A contributor keeps their rights in their own work. A contribution under the project license alone does not give the maintainer a separate right to sell or commercially relicense that contribution. If a future commercial edition needs a contribution, its rights must be cleared separately before inclusion.

本版为源码公开的非商业许可项目。欢迎在条款范围内分享和修改。贡献者保有自己作品的权利。若将来另做商业版，只使用已取得相应权利的内容。普通贡献不会自动转让著作权或授予额外商业许可。
