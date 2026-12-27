using System.Collections.Generic;
using System.Windows.Forms;

namespace MarginScenes
{
    internal static class MenuText
    {
        // The original labels are also the keys. Changing languages never changes
        // the current scene, contrast, layout or optional target windows.
        private static readonly Dictionary<string,string> English = new Dictionary<string,string> {
            {"桐阴","In the Shade"}, {"空山","Distant Hills"}, {"花信","Cherry Blossom"},
            {"荷听雨","Rain on Lotus"}, {"隙光","Sunbeam"}, {"流萤","Fireflies"},
            {"朝颜","Morning Glories"}, {"松间雾","Pines in Mist"}, {"睡莲","Water Lilies"},
            {"唐寅","Tang Yin"}, {"夏圭","Xia Gui"}, {"清原雪信","Kiyohara Yukinobu"},
            {"边寿民","Bian Shoumin"}, {"哈默修伊","V. Hammershøi"}, {"铃木松年","Suzuki Shōnen"},
            {"铃木其一","Suzuki Kiitsu"}, {"长谷川等伯","Hasegawa Tōhaku"}, {"莫奈","Claude Monet"},
            {"枝头来客","A Brief Visit"}, {"偶尔来访","Occasional visits"}, {"请它来一次","Invite once"},
            {"树影入页","Shade across text"}, {"浓淡","Intensity"}, {"更淡","Faint"}, {"自然","Natural"}, {"清晰","Distinct"},
            {"风与节奏","Motion"}, {"轻拂","Gentle"}, {"风起","Breezy"}, {"静止","Still"},
            {"留白位置","Placement"}, {"左右随景","Sides by scene"}, {"两侧合景","Both sides"},
            {"仅右侧","Right only"}, {"仅左侧","Left only"}, {"高度随景","Height by scene"},
            {"靠上","Upper margins"}, {"靠下","Lower margins"}, {"操作时稍淡","Dim during input"},
            {"深色页面","Dark background"}, {"已收起侧栏","Sidebar is closed"},
            {"加宽正文留白","Allow for wider text"}, {"也显示在","Also show in"},
            {"展开","Show"}, {"收起","Hide"}, {"退出疏影","Quit"}, {"English","中文"}
        };

        internal static string Translate(string label, bool english)
        {
            string result;
            return english && English.TryGetValue(label, out result) ? result : label;
        }

        internal static void Apply(ToolStripItemCollection items, bool english)
        {
            foreach (ToolStripItem entry in items) {
                ToolStripMenuItem item=entry as ToolStripMenuItem;
                if (item==null) continue;
                if (item.Tag==null) item.Tag=item.Text;
                item.Text=Translate((string)item.Tag,english);
                if (item.HasDropDownItems) Apply(item.DropDownItems,english);
            }
        }
    }
}
