# 疏影 · Dapple

疏影开发版　·　Windows 桌面版　·　独立爱好者作品，与 OpenAI 无关

## 题名

「疏影」出自北宋林逋[《山园小梅》](https://dfzb.suzhou.gov.cn/dfzb/fzxh/201704/298ecfc1035f44b4b24ed541427af4d5.shtml)的“疏影横斜水清浅”。梅枝、影子和水面隔着空隙，仍然属于同一幅画。

英文名 Dapple 从 Gerard Manley Hopkins 的 [*Pied Beauty*](https://www.poetryfoundation.org/poems/44399/pied-beauty) 中取意。诗人留意到天空、鱼鳞与田地上斑驳的颜色。[Dapple 的词义](https://dictionary.cambridge.org/dictionary/english/dapple)也包含明暗相间的光斑。中文取影，英文取光。

## 写在页首

中文介绍读了朱自清的[《荷塘月色》](https://zh.wikisource.org/wiki/荷塘月色)和老舍的[《想北平》](https://zh.wikisource.org/wiki/想北平)。前一篇写光，也写光隔着树落到了什么地方。这里从行末的几个字写起。后一篇说到心爱的城，常常落在院子里寻常的花和菜上。这里也留了一句家常话，说我们给小雀画过的那根多余的枝子。

For the English introduction we read Emily Dickinson’s [*A Bird came down the Walk*](https://poets.org/poem/bird-came-down-walk-328) and Robert Frost’s [*Dust of Snow*](https://poets.org/poem/dust-snow/print). Dickinson follows the bird closely enough to catch a glance. Frost gives a small disturbance in a tree just enough room to change the course of an afternoon. We took the scale of those observations and set them beside a line of type.

## 位置

园林营造里有[仰借、俯借、远借](https://www.osgf.org/blog/2024/3/27/borrowedscenery)的分法。这里借它安排目光的高度。朝颜的藤梢和松间雾的树冠挂在上方。睡莲贴近下方，两边的花瓣在同一片水里。空山留在下半幅，山脚抬高一些，让远处多出一段水面。

四景各自成对，主次不同，共用高度、比例和时间。中间留给原有页面。位置来自窗口尺寸和缩放比例的估算，程序不追踪视线。

## 树影怎样落下来

最初的灵感来自 **liliMozi 的 Hanako**。我们查阅了 [OpenHanako 的 LeavesOverlay 组件](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/desktop/src/react/components/LeavesOverlay.tsx)，并对照其[原始叶影的公开预览](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/desktop/src/assets/textures/leaves-overlay.mp4)。组件将约 40 秒的竖幅影像正放、倒放，以 `cover` 铺满窗口。暖白底层上，视频以 0.28 的图层不透明度作正片叠底。亮处接近纸色，深处才显影。

「树影入页」借了宽屏裁切后的一段疏密。中线偏右有一簇较实的叶子，另一枝从画外伸向左上方，两枝之间透出纸色。左下方留亮。读到一半，可能只有行末的几个字稍稍暗了一点。Windows 版在单张透明画幅上计算三层虚实，分别弯曲枝条、转动叶片，叠在一起也有浓度上限。没有铺白色底膜。上游仓库该版本的 [LICENSE](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/LICENSE) 为 Apache-2.0。这里只借鉴视觉思路，未复制其源码、视频或树形数据。

[Mark Weiser 与 John Seely Brown 的《Designing Calm Technology》（1995）](https://calmtech.com/papers/designing-calm-technology)给了交互上的依据。人可以自己决定何时从字里抬眼，所以画面不会在任务完成时庆祝，也不因长时间没操作而放大。它不分析视线，不猜测心情。这些是设计选择，未作疗效或工作效率测试。

## 九景的来处

这里写的是我们从作品中选择的部分。题名有中文意译，作者和原名以各馆记录为准。画家没有参与或背书本项目。

### 桐阴　·　树影入页与一角入画

[明 · 唐寅《桐阴清梦图》 · 故宫博物院](https://www.dpm.org.cn/collection/paint/229559.html)

唐寅画梧桐，树下有人合眼小憩。这里省去人物和交椅，把树荫下的空处留给读字的人。枝梢先弯，宽叶绕叶柄翻面。一片叶侧过身，纸上透出一小块亮色。旁边的叶子正好翻向另一面，影子慢慢合上。灰影深处透出一点绿，风小下来时，叶尖还会晃一晃。

电脑上的一天给了影子长短。把同一根枝梢从正午留到傍晚六点，它离画幅上缘的垂直距离会增加约四分之一。这里按本地时钟作画，不用经纬度。风有自己的节奏，先吹到右边，有时歇上好一会儿。日影的几何和阵风参数见 [Canopy.cs](../src/Canopy.cs)。

页角版的形状参考[南京大学植物资料中的梧桐](https://tian.nju.edu.cn/plantae/25031/list.htm)。用偏心的叶尖、不等大的侧裂与长叶柄，区分宽阔的正面、斜折的侧面和失焦的背影。

#### 枝头来客　·　A Brief Visit

北宋崔白的[《寒雀图》][sparrows]里，九只麻雀各有姿态。我们把这几只雀的动静，借给了一只小雀。斜着身子掠过的姿态，取意于郑振铎的《燕子》（参见人教版《语文》三年级下册第一单元第 2 课，课文有改动）。从右往左上方飞的路线由我们按页面布局安排。

树影里原有四处可以落脚。它有时只抬一抬尾尖，有时低头，稍停，偏过脸看一眼。这个小动作来自冯骥才的[《珍珠鸟》][finch]。也有时，它就静静地待着。读过几行，才发觉枝上有只雀。风里的枝条本来就在那里。早先我们给雀单画了一枝，后来把它删了。

偶尔，它向邻枝一跳，只略略开一下翅，落稳后还会再待一会儿。Chin 与 Lentink 记录了[太平洋鹦哥的短距离跨枝动作][bound]，在最短的那段距离上，有的只拍了半翅，有的甚至没有拍翅。一趟来访至多跳一次。它跳过之后，接下来至少三次来访都不会再跳。这里借了那一下轻巧的动作，也参考了文中用剩余距离与接近速度描述减速的办法。

小雀[落枝][touchdown]前先用翅膀减速。脚趾抓住枝条，胸腹还往前送了一点，双腿一屈才站稳。[离枝][liftoff]时，脚还蹬在枝上，身体已经向前，第一下振翅随之而来。两项研究观察的是斑胸草雀与姬地鸠。动作的时间、幅度和出现概率由我们按屏幕上的观感调整。疏影用代码画出小雀，安排飞行路线和节奏，未使用馆藏图，也不读取页面文字。

The nine sparrows in [Cui Bai’s Northern Song handscroll][sparrows] lend their poses to a single bird. The slant of the bird in flight comes from Zheng Zhenduo’s *Swallows*. We chose a course from right to upper left to suit the page.

Four branches offer a perch. The sparrow might flick its tail or dip its head, pause and glance sideways, as the bird does in [Feng Jicai’s *The Zebra Finch*][finch]. Sometimes it sits so still that you read a few more lines before you notice it. The branches sway as always. The shadows stay just as light.

Once in a while it bounds to a nearby twig, barely opening its wings. In [Chin and Lentink’s study of Pacific parrotlets][bound], the shortest crossings sometimes took only a partial wingbeat, or none at all. In Dapple, one hop is followed by at least three visits without another. We borrowed that gesture and the idea of relating remaining distance to approach speed.

On [landing][touchdown], the wings slow the approach. The toes grip first and the legs bend as the breast carries forward. At [takeoff][liftoff], the legs push the body forward into the first downstroke. Both studies observed zebra finches and diamond doves. We chose the timing, distances and frequency for the screen. Dapple draws and animates the sparrow in code, without using the museum image or reading the page.

[sparrows]: https://www.dpm.org.cn/collection/paint/228138.html
[finch]: https://pickbuy.tongji.edu.cn/Baseinfo/Product?ID=12617712
[liftoff]: https://pubmed.ncbi.nlm.nih.gov/22972887/
[touchdown]: https://pubmed.ncbi.nlm.nih.gov/24855670/
[bound]: https://lentinklab.com/wp-content/uploads/2022/06/1510350738_2017-bimodal-locomotion-chin.pdf

### 空山　·　两侧合景

[南宋 · 夏圭《山市晴岚》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/36005)

取夏圭的山、树和晴岚，借马远的斜枝与留白。近岸和远岸共用一条水线，中间的水面由你眼前这页纸铺开。山脊一直留在原处。雾缓缓过去，偶尔有两只飞鸟离开近岸，在远岸再露一面。

[马远《雪滩双鹭》](https://theme.npm.edu.tw/selection/Article.aspx?sNo=04000966)中从岩壁斜伸的树枝、淡处和积雪的空白，影响了近岸的收笔。两只飞鸟延时再现是本项目为相隔的页边所作的安排。

### 花信　·　一角入画

[江户 · 清原雪信《太平鸟、樱花与竹》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/77204)

画家让盛放的晚春樱花依着老枝。这里取老枝与新花相依的样子，又从日本美学中的物哀借来对短暂的感受。每隔一段时间，风只带走一瓣。它离开后，下一瓣会等很久。

“物哀”的理解参考[《斯坦福哲学百科》日本美学条目第 2 节](https://plato.stanford.edu/entries/japanese-aesthetics/)。一瓣之后长久的空隙，是这里对短暂的表达。

### 荷听雨　·　一角入画

[清 · 边寿民《荷叶水芦》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/49236)

借清代写意花鸟中的荷叶与芦草，先铺一块湿墨，再让几条细线托住叶面。水塘的边界交给一圈涟漪。水珠沿叶面聚拢，落水后，三道细纹由近到远散开。其余时间，纸面上只有一叶轻摇。

### 隙光　·　一角入画

[丹麦 · 哈默修伊《阳光中的微尘》 · 丹麦国家美术馆数字档案](https://hammershoi.smk.dk/artwork/sunbeams-or-sunshine-dust-motes-dancing-in-the-sunbeams/)

取画家笔下安静的空房间。只留倾斜的光束和浮尘，让窗子留在画面以外。斜光的角度和暖色随本地时刻改变。偶尔有一粒浮尘进到亮处，慢慢向上。

### 流萤　·　一角入画

[明治 · 铃木松年《宇治川月下萤》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/57166)

从画里的宇治川夏夜取一片暗草和几粒暖光。不画整条河，留一点距离，让眼睛自己找到它们。两点光偶尔靠拢，在草边同飞数秒，又沿着各自的弧线离开。深色底上更明显。

### 朝颜　·　两侧合景

[江户 · 铃木其一《朝颜图屏风》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/48982)

琳派画家铃木其一把牵牛花分在两扇屏风上。右边攀升，左边垂下，让人想到画里没画出的花架。风从同一个方向吹来。右边的藤脚扎稳，左边的藤梢从高处荡下来。风停了，两边的枝势还在呼应。

### 松间雾　·　两侧合景

[桃山 · 长谷川等伯《松林图屏风》 · 东京国立博物馆](https://emuseum.nich.go.jp/detail?content_base_id=100151&content_part_id=1&content_pict_id=3&langId=zh&webView=0)

从等伯的水墨屏风取松针的断笔和林间的湿气。远树只用淡墨，树脚藏在雾里，隐约还能看见几截枝干。根的位置固定。两层雾从近处和远处先后经过同一片林子。

### 睡莲　·　两侧合景

[法国 · 克洛德·莫奈《睡莲》三联画 · 纽约现代艺术博物馆](https://www.moma.org/collection/works/80220)

莫奈把水面铺过三块画布。这里借倒映的天光、断续的色笔和无地平线的视角，把两边接成一池水。水面、倒影和浮叶各有速度。小朵睡莲几乎停在原地，附近的色光轻轻错开。

## 素材与工具边界

- [阅读页样张程序](../tests/Preview.cs)采用自拟文字与示意图。文字对比计算参照 [W3C 的相对亮度与对比度定义](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)，用来核对样张的纯色区域。

- 程序的树形、画笔、花形、松针、睡莲、光点、风的轨迹和托盘图标由本项目的 C# 代码生成。没有移植外部项目的代码或树形数据，没有将 Hanako 影片、馆藏图或其他第三方图像植入程序、预览或试用包。
- 桌面版使用 Windows 自带的 .NET Framework、WinForms、System.Drawing / GDI+、Win32 和 DWM，未打包第三方运行库。预览含本机字体的光栅化文字，未附字体文件。没有截图、真实侧栏项目名或聊天原文。
- 画册使用本地 HTML、CSS 和 JavaScript。短片由预装的 [FFmpeg 7.1](https://ffmpeg.org/legal.html) 和 [x264](https://www.videolan.org/developers/x264.html) 编码，无音轨。另用 [Python 标准库](https://docs.python.org/3/license.html)组装离线文档，以 [Playwright for Python](https://github.com/microsoft/playwright-python) 和本机 [Edge](https://www.microsoft.com/edge) 测试浏览器播放。检索公开项目使用 [GitHub CLI](https://github.com/cli/cli)。这些是开发工具，均未随程序分发。
- 本项目有权许可的代码、文档及自制示例使用 [PolyForm Noncommercial 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0)。分发时须依条款传递许可文本或官方链接和 NOTICE 中以 Required Notice 开头的声明。商业用途如未获该许可允许，请事先另行取得授权。第三方资料和所引作品的权利归各自权利人，本项目不授予对外部作品的再分发许可。
