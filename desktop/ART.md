# 疏影 · Dapple

疏影 0.5.0　·　Windows 桌面版　·　独立爱好者作品，与 OpenAI 无关

## 题名

「疏影」出自北宋林逋[《山园小梅》](https://dfzb.suzhou.gov.cn/dfzb/fzxh/201704/298ecfc1035f44b4b24ed541427af4d5.shtml)中的“疏影横斜水清浅”。横斜的梅枝、淡影与清浅的水面各自留着空隙，互不相扰，却同属一幅画。

英文名 Dapple 取意于 Gerard Manley Hopkins 的 [*Pied Beauty*](https://www.poetryfoundation.org/poems/44399/pied-beauty)，诗人写天空、鱼鳞与田野上斑驳相间的色泽，而 [dapple 一词](https://dictionary.cambridge.org/dictionary/english/dapple)本身也含明暗错落的光斑之意。中文取影，英文取光，合在一起正好对应同一幅画面。

## 写在页首

写中文首页的开头时，我们读过朱自清的[《荷塘月色》](https://zh.wikisource.org/wiki/荷塘月色)和老舍的[《想北平》](https://zh.wikisource.org/wiki/想北平)。前一篇不只写光本身，更留意光穿过树叶后落到何处，所以我们从行间亮起的那一小块纸色写起。后一篇谈及心爱的去处只用平实的家常话，不拔高声调。页首也便只把画面本身平静交代清楚，不交代幕后，也不替读者预写感受。

For the English opening we spent time with Emily Dickinson’s [*A Bird came down the Walk*](https://poets.org/poem/bird-came-down-walk-328) and Robert Frost’s [*Dust of Snow*](https://poets.org/poem/dust-snow/print). Dickinson follows a bird’s movements closely, and Frost lets a slight stir in a tree change the course of a day. Here the change is just a little more light on a line of type.

## 位置

传统园林营造有[仰借、俯借和远借](https://www.osgf.org/blog/2024/3/27/borrowedscenery)的分法，这里借来安排画面在窗口里的高低。「朝颜」的藤梢与「松间雾」的树冠悬在上方。「睡莲」贴近下缘，两边的花瓣落在同一池水里。「空山」同在下半幅，山脚略略抬高，替远处多留出一段水面。

这四幅合景各自左右成对。两侧虽有主次，却共用同一套高度、比例与时间，中间整块留给原本的页面。所有位置都只按窗口尺寸与缩放比例估算，程序不追踪视线。

## 树影怎样落下来

最初的灵感来自 **liliMozi 的 Hanako**。我们查阅了 [OpenHanako 的 LeavesOverlay 组件](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/desktop/src/react/components/LeavesOverlay.tsx)，也对照过[原始叶影的公开预览](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/desktop/src/assets/textures/leaves-overlay.mp4)。正放和倒放的片段已预先拼接。组件循环播放这段影像，以 `cover` 铺满窗口，再于暖白底层上以 0.28 的图层不透明度做正片叠底，亮处近乎纸色，深处才显出影来。

「树影入页」借用了宽屏裁切后的那段疏密。中线偏右聚着一簇较实的叶子，另一枝自画外斜伸向左上方，两枝之间透出纸色，左下方保持明亮，读到中途往往只有行末几个字稍暗一分。Windows 版在单张透明画幅上实时计算三层虚实，分别弯曲枝条、转动叶片，并为叠加后的阴影设了浓度上限。底下没有铺白色底膜。上游仓库该版本的 [LICENSE](https://github.com/liliMozi/openhanako/blob/9a6cabf8c513db5edc6cf8179a538c9075885c6e/LICENSE) 为 Apache-2.0，这里只借鉴视觉思路，未复制其源码、视频或树形数据。

交互上的分寸来自 [Mark Weiser 与 John Seely Brown 的《Designing Calm Technology》（1995）](https://calmtech.com/papers/designing-calm-technology)。什么时候从字里抬眼，应当由人自己决定，因此画面不会在任务完成时庆祝，也不因久未操作就放大来吸引注意，更不分析视线或猜测心情。这些只是设计选择，未作过任何疗效或工作效率测试。

## 九景的来处

下文只记我们从每件作品里借鉴的那一部分。部分中文题名为意译，作者与原名一律以各馆藏记录为准，原作画家未参与或背书本项目。

九景题句是本项目为画面配的文字，题句下方的署名和画名标明取景所据的作品。「空山」的“在乎山水之间”见欧阳修[《醉翁亭记》](https://zh.wikisource.org/wiki/醉翁亭記)。另有几处可对读的旧句。「朝颜」的“朝朝暮暮”见秦观[《鹊桥仙》](https://zh.wikisource.org/wiki/鵲橋仙_%28秦觀%29)，「睡莲」的“水光潋滟”见苏轼[《饮湖上初晴后雨二首》其二](https://zh.wikisource.org/wiki/飲湖上初晴後雨二首)，“田田”见汉乐府[《江南》](https://zh.wikisource.org/wiki/江南_%28漢樂府%29)。

### 桐阴　·　树影入页与一角入画

[明 · 唐寅《桐阴清梦图》 · 故宫博物院](https://www.dpm.org.cn/collection/paint/229559.html)

唐寅画梧桐，树下本有人合眼小憩。这里省去人物与交椅，把树荫底下的空处留给读字的人。起风时枝梢先弯，宽叶绕叶柄翻面。一片侧过身，纸上便透出一小块亮色，邻叶正好转向另一面，影子又慢慢合拢。灰影深处带着一点极淡的绿，风势收小时，叶尖还会轻晃几下。

影子的长短跟着电脑上的一天走。从正午留到傍晚六点，同一根枝梢离画幅上缘的垂直距离会增加约四分之一。这里只按本地时钟作画，不用经纬度。风有自己的节奏，先吹动右边的枝叶，再往左去，有时也会歇上好一会儿。日影几何与阵风参数见 [Canopy.cs](../src/Canopy.cs)。

页角版的叶形参考[南京大学植物资料中的梧桐](https://tian.nju.edu.cn/plantae/25031/list.htm)，取掌状分裂的叶片、渐尖的裂片与长叶柄。绘制时把叶尖略向一侧偏，侧裂的大小也错开，分出宽阔的正面、斜折的侧面与失焦的背影。

#### 枝头来客　·　A Brief Visit

北宋崔白[《寒雀图》][sparrows]里的九只麻雀各有姿态，我们把它们的动静收拢到这一只小雀身上。它斜身掠过的姿态取意于郑振铎的《燕子》（参见人教版《语文》三年级下册第一单元第 2 课，课文有改动），自右向左上方飞行的路线则按页面布局安排。

树冠里原本就留着四处可以落脚的枝条。最初我们曾专门给小雀画过一根枝，它来时枝条才跟着出现，后来觉得未免刻意，便把那根多余的枝子删去——风里的枝条本来就在那里，它要歇脚，随时挑一根就好。落稳之后，它有时只抬一下尾尖，有时低头稍停、再偏过脸看一眼（这个神态取自冯骥才的[《珍珠鸟》][finch]），更多时候只是安静待着，枝条照旧随风摇晃，影子的深浅也和叶影一样。

偶尔，它会跳往邻枝，只略略张开半翅，落稳后再多待片刻。Chin 与 Lentink 记录过[太平洋鹦哥的短距跨枝][bound]。在最短的那段距离上，它们有时只做一次不完整的拍翅动作，有时完全不拍翅。疏影里一趟来访至多跳一次，跳过之后，至少连续三次来访都不会再跳。这里既借了那一下轻巧的身姿，也参考了论文中以剩余距离与接近速度描述减速的方法。

[落枝][touchdown]前，小雀先以双翼收速，脚趾扣住枝条时，胸腹还会顺势往前送出一点，双腿一屈才算站稳。[离枝][liftoff]时则相反，脚还蹬在枝上，身子已经向前，第一下振翅紧随其后。翼与腿的分工参考了 Provini 等人对斑胸草雀和姬地鸠的两项研究。具体姿势、时长、幅度与出现概率由我们按画面调校。小雀的身形、路线与节奏全部由代码绘制，未使用馆藏图，也不读取页面文字。

The nine sparrows in [Cui Bai’s Northern Song handscroll][sparrows] lend their quiet variety to a single bird, while the slant of its glide across the page comes from Zheng Zhenduo’s *Swallows*, routed from right to upper left to suit the layout.

Four branches in the existing canopy already offer a perch. Early on we drew a branch just for the sparrow, appearing whenever the bird arrived, and then removed it so nothing in the tree would feel staged—those branches were already moving in the wind on their own. Once settled, the sparrow may flick its tail, or dip its head, pause, and glance sideways, a gesture borrowed from [Feng Jicai’s *The Zebra Finch*][finch]. Just as often it remains completely still while the branches sway as before and the shadows stay just as light.

Every once in a while it hops lightly to a nearby twig, barely opening its wings. In [Chin and Lentink’s study of Pacific parrotlets][bound], the shortest crossings sometimes needed only a partial wingbeat, or none at all. In Dapple, a hop happens at most once per visit and is followed by at least three visits without another. We borrowed both that light-footed movement and the idea of relating deceleration to remaining distance and approach speed.

On [landing][touchdown], the wings slow the approach first, the toes grip the twig while the breast carries slightly forward, and the legs bend to settle. At [takeoff][liftoff], the legs push the body ahead into the first downstroke. The roles of wings and legs draw on two studies of zebra finches and diamond doves by Provini and colleagues. We chose the poses, timing, distances, and frequency for the screen. Dapple draws and animates the sparrow entirely in code, without using the museum image or reading anything on the page.

[sparrows]: https://www.dpm.org.cn/collection/paint/228138.html
[finch]: https://pickbuy.tongji.edu.cn/Baseinfo/Product?ID=12617712
[liftoff]: https://pubmed.ncbi.nlm.nih.gov/22972887/
[touchdown]: https://pubmed.ncbi.nlm.nih.gov/24855670/
[bound]: https://lentinklab.com/wp-content/uploads/2022/06/1510350738_2017-bimodal-locomotion-chin.pdf

### 空山　·　两侧合景

[南宋 · 夏圭《山市晴岚》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/36005)

这里取了夏圭笔下的山势、林木与晴岚，又借了马远的斜枝与留白。近岸与远岸共用同一条水线，中间开阔的水面交由眼前这页纸铺开。山脊一直留在原处，雾气缓缓走过，偶尔有两只飞鸟离开近岸，隔上一会儿，才在远岸重新露面。

近岸的收笔受[马远《雪滩双鹭》](https://theme.npm.edu.tw/selection/Article.aspx?sNo=04000966)启发，借了画中自岩壁斜伸的树枝、淡下去的墨色与积雪般的空白。两只飞鸟隔岸延时再现，则是专门为相隔的两道页边所作的呼应。

### 花信　·　一角入画

[江户 · 清原雪信《太平鸟、樱花与竹》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/77204)

画里晚春盛放的樱花紧依老枝，这里留住老枝与新花相傍的样子，也从日本美学的“物哀”里借来一分对短暂的体认。隔上很久，风才带走一瓣，它离开之后，下一瓣还要等上很长时间。

关于“物哀”的理解参考[《斯坦福哲学百科》日本美学条目第 2 节](https://plato.stanford.edu/entries/japanese-aesthetics/)。一瓣落下后那段长久的空隙，就是这里对短暂的表达。

### 荷听雨　·　一角入画

[清 · 边寿民《荷叶水芦》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/49236)

借清代写意花鸟中荷叶与水芦的笔意，先铺一块湿墨，再以几条细线托住叶面，把整方水塘的边界交给一圈涟漪交代。水珠沿叶面聚拢、滑下，入水后由近及远散开三道细纹，其余时间纸面上只有一叶轻摇。

### 隙光　·　一角入画

[丹麦 · 哈默修伊《阳光中的微尘》 · 丹麦国家美术馆数字档案](https://hammershoi.smk.dk/artwork/sunbeams-or-sunshine-dust-motes-dancing-in-the-sunbeams/)

取自哈默修伊笔下安静的空房间。我们把窗子留在画面以外，只留下一道斜落的光束与浮尘。斜光的角度与暖色随本机时刻缓缓移换，偶尔有一粒浮尘漂进亮处，慢慢上升。

### 流萤　·　一角入画

[明治 · 铃木松年《宇治川月下萤》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/57166)

从画里的宇治川夏夜取出一片暗草与几粒暖光。这里不画整条长河，只留出一点距离，让眼睛自己找到它们。两点萤光偶尔靠拢，在草边同飞数秒，又顺着各自的弧线散开，在深色页面上更为清楚。

### 朝颜　·　两侧合景

[江户 · 铃木其一《朝颜图屏风》 · 大都会艺术博物馆](https://www.metmuseum.org/art/collection/search/48982)

琳派画家铃木其一把牵牛花分画在两扇屏风上，右边顺势向上攀去，左边从高处垂下，空白处仿佛留着一座没有画出的花架。风从同一侧吹来，右边的藤脚扎稳，左边的藤梢自上方荡下。哪怕风停，两边的枝势依然彼此呼应。

### 松间雾　·　两侧合景

[桃山 · 长谷川等伯《松林图屏风》 · 东京国立博物馆](https://emuseum.nich.go.jp/detail?content_base_id=100151&content_part_id=1&content_pict_id=3&langId=zh&webView=0)

从长谷川等伯的水墨屏风取了松针的断笔与林间湿气。远处的松树只用淡墨扫出，树脚藏在雾里，隐约还能认出几截枝干。树根的位置一直固定，近远两层雾先后经过同一片林子。

### 睡莲　·　两侧合景

[法国 · 克洛德·莫奈《睡莲》三联画 · 纽约现代艺术博物馆](https://www.moma.org/collection/works/80220)

莫奈把一整片水面铺过三块画布，这里借他倒映的天光、断续的色笔与无地平线的视角，把左右页边连成同一池水。水面、倒影与浮叶各有速度，小朵睡莲几乎停在原处，周遭的色光却已轻轻错开。

## 素材与工具边界

- 本项目使用生成式 AI 辅助编程和文案编辑。短片、海报和画册里的场景由本地 C# 程序逐帧绘制。桌面程序运行时无需 AI 服务。

- [阅读页样张程序](../tests/Preview.cs)采用自拟文字与示意图。文字对比计算参照 [W3C 的相对亮度与对比度定义](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)，用来核对样张的纯色区域。

- 程序的树形、画笔、花形、松针、睡莲、光点、风的轨迹和托盘图标由本项目的 C# 代码生成。没有移植外部项目的代码或树形数据，没有将 Hanako 影片、馆藏图或其他第三方图像植入程序、预览或试用包。
- 桌面版使用 Windows 自带的 .NET Framework、WinForms、System.Drawing / GDI+、Win32 和 DWM，未打包第三方运行库。预览含本机字体的光栅化文字，未附字体文件。没有截图、真实侧栏项目名或聊天原文。
- 画册使用本地 HTML、CSS 和 JavaScript。短片由预装的 [FFmpeg 7.1](https://ffmpeg.org/legal.html) 和 [x264](https://www.videolan.org/developers/x264.html) 编码，无音轨。另用 [Python 标准库](https://docs.python.org/3/license.html)组装离线文档，以 [Playwright for Python](https://github.com/microsoft/playwright-python) 和本机 [Edge](https://www.microsoft.com/edge) 测试浏览器播放。检索公开项目使用 [GitHub CLI](https://github.com/cli/cli)。这些是开发工具，均未随程序分发。
- 本项目有权许可的代码、文档及自制示例使用 [PolyForm Noncommercial 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0)。分发时须依条款传递许可文本或官方链接和 NOTICE 中以 Required Notice 开头的声明。商业用途如未获该许可允许，请事先另行取得授权。第三方资料和所引作品的权利归各自权利人，本项目不授予对外部作品的再分发许可。
