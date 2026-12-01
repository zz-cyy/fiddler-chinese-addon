// 作者：Cyy
// Fiddler 对话框汉化插件：运行时翻译 Options 等对话框的控件文本，不修改 Fiddler 原文件。
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Fiddler;

[assembly: RequiredVersion("5.0.0.0")]

namespace FiddlerChinese
{
    public class ChineseExtension : IFiddlerExtension
    {
        private Timer timer;

        // 精确匹配映射
        private static readonly Dictionary<string, string> Exact = new Dictionary<string, string>();
        // 前缀匹配映射（用于包含动态内容的文本）
        private static readonly Dictionary<string, string> Prefix = new Dictionary<string, string>();

        static ChineseExtension()
        {
            LoadEmbeddedTexts();

            // ===== 窗体标题与标签页 =====
            AddExact("Options", "选项");
            AddExact("General", "常规");
            AddExact("Connections", "连接");
            AddExact("Gateway", "网关");
            AddExact("Appearance", "外观");
            AddExact("Scripting", "脚本");
            AddExact("Extensions", "扩展");
            AddExact("Performance", "性能");
            AddExact("Tools", "工具");

            // ===== General 常规 =====
            AddExact("If protocol &violations are observed:", "当观察到协议&违规时：");
            AddExact("Offer upgrade to &Beta versions", "提供升级到 &Beta 版本");
            AddExact("Enable high-resolution &timers", "启用高精度&计时器");
            AddExact("Participate in the &Fiddler Classic Improvement Program", "参与 &Fiddler Classic 改进计划");
            AddExact("Automatically &stream audio && video", "自动&流式传输音频和视频");
            AddExact("Enable IPv&6 (if available)", "启用 IPv&6（如果可用）");
            AddExact("Systemwide &Hotkey:", "系统级&热键：");
            AddExact("Notify me for &updates on startup", "启动时通知我&更新");

            // ===== HTTPS =====
            AddExact("Skip decryption for the following host&s:", "以下主机&跳过解密：");
            AddExact("&Actions", "&操作");
            AddExact("Check for certificate re&vocation", "检查证书&吊销状态");
            AddExact("Fiddler Classic can decrypt HTTPS sessions by re-signing traffic using self-generated certificates.",
                "Fiddler Classic 可以通过使用自生成证书重新签名流量来解密 HTTPS 会话。");
            AddExact("&Ignore server certificate errors (unsafe)", "&忽略服务器证书错误（不安全）");
            AddExact("D&ecrypt HTTPS traffic", "解&密 HTTPS 流量");
            AddExact("Capture &HTTPS CONNECTs", "捕获 &HTTPS CONNECT 请求");

            // ===== Connections 连接 =====
            AddExact("Captur&e FTP requests", "捕获 F&TP 请求");
            AddExact("Use &PAC Script", "使用 &PAC 脚本");
            AddExact("Allo&w remote computers to connect", "允许&远程计算机连接");
            AddExact("Reuse client co&nnections", "重用客户端连&接");
            AddExact("&Reuse server connections", "&重用服务器连接");
            AddExact("Copy Browser Proxy Configuration URL", "复制浏览器代理配置 URL");
            AddExact("&Monitor all connections", "&监视所有连接");
            AddExact("Bypass F&iddler Classic for URLs that start with:", "对于以此开头的 URL 绕过 F&iddler Classic：");
            AddExact("Fiddler Classic &listens on port:", "Fiddler Classic &监听端口：");
            AddExact("&Act as system proxy on startup", "启动时&作为系统代理");
            AddExact("Learn more...", "了解更多...");
            AddExact("Fiddler Classic can debug traffic from any application that accepts a HTTP Proxy. All WinINET traffic is routed through Fiddler Classic when \"File > Capture Traffic\" is checked.",
                "任何接受 HTTP 代理的应用程序，其流量都可以通过 Fiddler Classic 调试。勾选“文件 > 捕获请求”后，所有 WinINET 流量都会经过 Fiddler Classic。");

            // ===== Gateway 网关 =====
            AddExact("&Manual Proxy Configuration:", "&手动代理配置：");
            AddExact("Automatically Detect Proxy using &WPAD", "使用 &WPAD 自动检测代理");
            AddExact("&No Proxy", "&无代理");
            AddExact("Use &System Proxy (recommended)", "使用&系统代理（推荐）");
            AddExact("Show Current Gateway Info", "显示当前网关信息");
            AddExact("By default, Fiddler Classic \"chains\" to the system's default proxy (Client -> Fiddler Classic -> Gateway -> Web). These settings allow you to override that behavior.",
                "默认情况下，Fiddler Classic 会“链接”到系统的默认代理（客户端 -> Fiddler Classic -> 网关 -> 网站）。这些设置允许你覆盖该行为。");

            // ===== Appearance 外观 =====
            AddExact("Choose Fo&nt...", "选择字&体...");
            AddExact("Set Readonly &Color", "设置只读&颜色");
            AddExact("&Always show tray icon", "&始终显示托盘图标");
            AddExact("&Reset Session ID counter on CTRL+X", "按 CTRL+X 时&重置会话 ID 计数器");
            AddExact("Use &SmartScroll in Session List", "在会话列表中使用&智能滚动");
            AddExact("&Hide Fiddler Classic when minimized", "最小化时&隐藏 Fiddler Classic");
            AddExact("&Font size:", "&字体大小：");

            // ===== Scripting 脚本 =====
            AddExact("&Language:", "&语言：");
            AddExact("Re&ferences:", "引用(&F)：");
            AddExact("Automatically reload &script when changed", "脚本更改时自动重新加载(&S)");

            // ===== Extensions 扩展 =====
            AddExact("Loaded extensions", "已加载的扩展");
            AddExact("Find more extensions...", "查找更多扩展...");
            AddExact("Reset allowed security exceptions...", "重置允许的安全例外...");

            // ===== Performance 性能 =====
            AddExact("Run Fiddler Classic at AboveNormal &Priority", "以高于正常&优先级运行 Fiddler Classic");
            AddExact("Show &Memory panel in status bar", "在状态栏显示&内存面板");
            AddExact("mb", "MB");
            AddExact("Stream and &forget bodies over", "流式传输并&丢弃响应体，超过");
            AddExact("Parse &WebSocket Messages", "解析 &WebSocket 消息");
            AddExact("If client &aborts while streaming:", "如果客户端在流式传输时&中止：");

            // ===== Tools 工具 =====
            AddExact("&Text Editor:", "&文本编辑器：");
            AddExact("File &Diff Tool:", "文件&比较工具：");
            AddExact("&FiddlerScript Editor:", "&FiddlerScript 编辑器：");

            // ===== 底部按钮 =====
            AddExact("Help", "帮助");
            AddExact("Cancel", "取消");
            AddExact("&OK", "&确定");
            AddExact("Note: Changes may not take effect until Fiddler Classic is restarted.",
                "注意：更改可能需要重启 Fiddler Classic 后才会生效。");

            // ===== 动态文本前缀 =====
            AddPrefix("Protocols: ", "协议：");
            AddPrefix("Fiddler generates certificates using:", "Fiddler 使用以下方式生成证书：");
            AddPrefix("Fiddler registers using address: ", "Fiddler 使用地址注册：");

            // ===== 提示文本（ToolTip） =====
            AddExact("Check this box to have Fiddler notify you when an updated Beta version is available.",
                "勾选此项，当有新的 Beta 版本可用时 Fiddler 会通知你。");
            AddExact("Configure Windows for 1ms timer resolution (reduces battery life)",
                "将 Windows 计时器分辨率配置为 1ms（会缩短电池续航）");
            AddExact("Fiddler will send anonymized usage data to a web service.",
                "Fiddler 会向 Web 服务发送匿名使用数据。");
            AddExact("Allow audio and video to stream automatically.", "允许音频和视频自动流式传输。");
            AddExact("Bind Fiddler's listener to the IPv6 adapter on the local host.",
                "将 Fiddler 的监听器绑定到本地主机的 IPv6 适配器。");
            AddExact("Fiddler notify you for updates on startup.", "Fiddler 在启动时通知你更新。");
            AddExact("A certificate-generating plugin is loaded.", "已加载证书生成插件。");
            AddExact("Check to validate remote certificates have not been revoked", "勾选以验证远程证书未被吊销");
            AddExact("Semi-colon delimited list of hostnames for which decryption should not occur.",
                "以分号分隔的主机名列表，这些主机不会解密。");
            AddExact("Select which process types will have HTTPS traffic decrypted.",
                "选择哪些进程类型的 HTTPS 流量将被解密。");
            AddExact("Check to suppress the warning shown when a remote server presents an invalid certificate.",
                "勾选以抑制远程服务器提供无效证书时显示的警告。");
            AddExact("Show HTTPS traffic in plaintext (see 'Actions > Learn more' for details)",
                "以明文显示 HTTPS 流量（详见“操作 > 了解更多”）");
            AddExact("Check to intercept HTTPS and WebSocket Tunneling requests.",
                "勾选以拦截 HTTPS 和 WebSocket 隧道请求。");
            AddExact("The preference fiddler.network.proxy.RegistrationHostName is set.",
                "已设置首选项 fiddler.network.proxy.RegistrationHostName。");
            AddExact("Capture FTP requests", "捕获 FTP 请求");
            AddExact("Registers with WinINET as a ProxyAutoConfig script, allowing for simpler Localhost debugging.",
                "以 ProxyAutoConfig 脚本方式向 WinINET 注册，便于调试本地主机。");
            AddExact("Check to permit remote computers to route traffic through Fiddler.",
                "勾选以允许远程计算机通过 Fiddler 转发流量。");
            AddExact("Allow more than one request from a given client socket.",
                "允许同一个客户端套接字发送多个请求。");
            AddExact("Enable socket reuse when connecting to remote HTTP servers.",
                "连接远程 HTTP 服务器时启用套接字重用。");
            AddExact("When a browser (e.g. Firefox) is configured to point at this URL, it will use Fiddler when Fiddler is running, and go direct otherwise.",
                "当浏览器（如 Firefox）配置为此 URL 时，Fiddler 运行期间会使用 Fiddler，否则直接连接。");
            AddExact("When checked, Fiddler will attach to all WinINET connections.",
                "勾选后，Fiddler 将附加到所有 WinINET 连接。");
            AddExact("Internet Explorer-style Proxy Bypass list. Semicolon-delimited. Requires restart. E.g.  *example.*:8081;https://*.getfiddler.com",
                "IE 风格的代理绕过列表，以分号分隔，需要重启。例如：*example.*:8081;https://*.getfiddler.com");
            AddExact("Browser-style Proxy Bypass list. Semicolon-delimited. Requires restart. E.g.  *example.*:8081;https://*.getfiddler.com",
                "浏览器风格的代理绕过列表，以分号分隔，需要重启。例如：*example.*:8081;https://*.getfiddler.com");
            AddExact("Select the local port on which Fiddler should accept connections.",
                "选择 Fiddler 接受连接的本地端口。");
            AddExact("When checked, Fiddler will automatically attach to WinINET/IE on startup.",
                "勾选后，Fiddler 启动时会自动附加到 WinINET/IE。");
            AddExact("You may select an override font to apply to most controls",
                "你可以选择覆盖字体，应用于大多数控件");
            AddExact("Set the color for uneditable text fields.", "设置不可编辑文本字段的颜色。");
            AddExact("Show Fiddler in the System tray at all times.", "始终在系统托盘中显示 Fiddler。");
            AddExact("When CTRL+X is used to clear the session list, the session identifier counter restarts from 0.",
                "使用 CTRL+X 清空会话列表时，会话标识计数器从 0 重新开始。");
            AddExact("Disables session list auto-scrolling when session list is scrolled.",
                "当会话列表被滚动时禁用自动滚动。");
            AddExact("Font size used in Fiddler. (Requires restart for full effect)",
                "Fiddler 使用的字体大小（完全生效需要重启）。");
            AddExact("Hides Fiddler in the System tray when minimized.",
                "最小化时将 Fiddler 隐藏到系统托盘。");
            AddExact("List any additional assemblies to reference within FiddlerScript.",
                "列出 FiddlerScript 中需要引用的其他程序集。");
            AddExact("Fiddler will automatically reload the script when it detects that the script file has been changed.",
                "当检测到脚本文件发生变化时，Fiddler 会自动重新加载脚本。");
            AddExact("Choose the Text Editor you'd like to use (e.g. NotePad++, EditPadPro, etc).",
                "选择要使用的文本编辑器（例如 NotePad++、EditPadPro 等）。");
            AddExact("Click to browse for an editor.", "点击浏览选择编辑器。");
            AddExact("Choose the program you'd like to use to compare files (e.g. WinMerge, WinDiff, Odd, etc).",
                "选择用于比较文件的程序（例如 WinMerge、WinDiff、Odd 等）。");
            AddExact("Click to browse for a tool.", "点击浏览选择工具。");
            AddExact("Choose the program you'd like to use to edit your FiddlerScript.\n A syntax-highlighting editor is available from getfiddler.com.",
                "选择用于编辑 FiddlerScript 的程序。\n语法高亮编辑器可从 getfiddler.com 获取。");

            // ===== 主界面补充（原汉化包未覆盖的菜单项） =====
            AddExact("&Prune Obsolete", "清理过时会话");
            AddExact("in Archive&Zip...", "在压缩档案中...");
            AddExact("... and Open as Local &File", "...并在本地文件中打开");
            AddExact("...and Open as Local &File", "...并在本地文件中打开");
            AddExact("&Session\tCtrl+Shift+S", "会话(&S)\tCtrl+Shift+S");
            AddExact("&Full Summary\tCtrl+C", "完整摘要(&F)\tCtrl+C");
            AddExact("&Terse Summary\tCtrl+Shift+T", "简要摘要(&T)\tCtrl+Shift+T");
            AddExact("Strikeout\tMinus", "删除线\tMinus");
            AddExact("&Undelete", "撤销删除(&U)");
            AddExact("&Paste as Sessions", "粘贴为会话(&P)");
            AddExact("&Welcome Screen", "欢迎界面(&W)");
            AddExact("Get Fiddler &Book...", "获取 Fiddler 手册(&B)...");
            AddExact("Inspector &Properties", "检查器&属性");
            AddExact("&Copy as Image", "复制为图片(&C)");
            AddExact("&Hide Inspector", "隐藏检查器(&H)");
            AddExact("&Restore", "还原(&R)");
        }

        private static void AddExact(string en, string zh)
        {
            string lf = en.Replace("\r\n", "\n");
            Exact[lf] = zh;
            Exact[lf.Replace("\n", "\r\n")] = zh;
        }

        private static void AddPrefix(string en, string zh)
        {
            Prefix[en] = zh;
        }

        // 读取编译进程序集的 FiddlerTexts 映射，整合主界面汉化
        private static void LoadEmbeddedTexts()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream stream = asm.GetManifestResourceStream("FiddlerChinese.FiddlerTexts.txt"))
            {
                if (stream == null)
                {
                    return;
                }
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        int idx = line.IndexOf("==", StringComparison.Ordinal);
                        if (idx <= 0)
                        {
                            continue;
                        }
                        string en = line.Substring(0, idx).Replace("[LF]", "\r\n");
                        string zh = line.Substring(idx + 2).Replace("[LF]", "\r\n");
                        if (en.Length == 0 || en == zh)
                        {
                            continue;
                        }
                        AddExact(en, zh);
                    }
                }
            }
        }

        public void OnLoad()
        {
            timer = new Timer();
            timer.Interval = 250;
            timer.Tick += delegate { SafeTranslate(); };
            timer.Start();
        }

        public void OnBeforeUnload()
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
            }
        }

        private void SafeTranslate()
        {
            try
            {
                TranslateOpenForms();
            }
            catch (Exception ex)
            {
                timer.Stop();
                MessageBox.Show(ex.ToString(), "Fiddler 汉化插件错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void TranslateOpenForms()
        {
            FormCollection forms = Application.OpenForms;
            List<Form> snapshot = new List<Form>(forms.Count);
            foreach (Form f in forms)
            {
                snapshot.Add(f);
            }
            foreach (Form f in snapshot)
            {
                if (f == null || f.IsDisposed)
                {
                    continue;
                }
                TranslateControlTree(f);
                TranslateFormExtras(f);
                TranslateToolTips(f);
            }
        }

        private static void TranslateControlTree(Control c)
        {
            TranslateControlText(c);

            ListView lv = c as ListView;
            if (lv != null)
            {
                foreach (ColumnHeader col in lv.Columns)
                {
                    string t = col.Text;
                    string zh = Translate(t);
                    if (zh != t)
                    {
                        col.Text = zh;
                    }
                }
            }

            StatusBar sb = c as StatusBar;
            if (sb != null)
            {
                foreach (StatusBarPanel panel in sb.Panels)
                {
                    string t = panel.Text;
                    string zh = Translate(t);
                    if (zh != t)
                    {
                        panel.Text = zh;
                    }
                }
            }

            ToolStrip ts = c as ToolStrip;
            if (ts != null)
            {
                TranslateItems(ts.Items);
            }

            if (c.ContextMenu != null)
            {
                TranslateMenuItems(c.ContextMenu.MenuItems);
            }
            if (c.ContextMenuStrip != null)
            {
                TranslateItems(c.ContextMenuStrip.Items);
            }

            TranslateCueText(c);

            foreach (Control child in c.Controls)
            {
                TranslateControlTree(child);
            }
        }

        // 翻译 TextBox 子类的 CueText 提示（Fiddler 的 QuickExec 使用该属性）
        private static void TranslateCueText(Control c)
        {
            if (!(c is TextBox))
            {
                return;
            }
            PropertyInfo prop = c.GetType().GetProperty("CueText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop == null || prop.PropertyType != typeof(string) || !prop.CanRead || !prop.CanWrite)
            {
                return;
            }
            string cue = (string)prop.GetValue(c, null);
            string zh = Translate(cue);
            if (zh != cue)
            {
                prop.SetValue(c, zh, null);
            }
        }

        private static void TranslateControlText(Control c)
        {
            string t = c.Text;
            if (string.IsNullOrEmpty(t))
            {
                return;
            }
            string zh = Translate(t);
            if (zh != t)
            {
                ApplyText(c, zh);
            }
        }

        private static string Translate(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return s;
            }

            string zh;
            if (Exact.TryGetValue(s, out zh))
            {
                return zh;
            }

            string lf = s.Replace("\r\n", "\n");
            if (lf != s && Exact.TryGetValue(lf, out zh))
            {
                return zh;
            }

            foreach (KeyValuePair<string, string> kv in Prefix)
            {
                if (s.StartsWith(kv.Key, StringComparison.Ordinal))
                {
                    return kv.Value + s.Substring(kv.Key.Length);
                }
            }
            return s;
        }

        // 设置文本；LinkLabel 的点击区域按字符索引定义，翻译后需重置为全文，避免点击区域错位
        private static void ApplyText(Control c, string zh)
        {
            c.Text = zh;
            LinkLabel link = c as LinkLabel;
            if (link != null)
            {
                link.LinkArea = new LinkArea(0, link.Text.Length);
            }
        }

        private static void TranslateItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                string t = item.Text;
                string zh = Translate(t);
                if (zh != t)
                {
                    item.Text = zh;
                }

                string tip = item.ToolTipText;
                string zhTip = Translate(tip);
                if (zhTip != tip)
                {
                    item.ToolTipText = zhTip;
                }

                ToolStripDropDownItem dd = item as ToolStripDropDownItem;
                if (dd != null)
                {
                    TranslateItems(dd.DropDownItems);
                }
            }
        }

        // 翻译老式 MainMenu/ContextMenu 的菜单项
        private static void TranslateMenuItems(Menu.MenuItemCollection items)
        {
            foreach (MenuItem item in items)
            {
                string t = item.Text;
                string zh = Translate(t);
                if (zh != t)
                {
                    item.Text = zh;
                }
                if (item.MenuItems.Count > 0)
                {
                    TranslateMenuItems(item.MenuItems);
                }
            }
        }

        // 翻译 Form.Menu 以及窗体字段中持有的 MainMenu/ContextMenu/ContextMenuStrip
        private static void TranslateFormExtras(Form form)
        {
            if (form.Menu != null)
            {
                TranslateMenuItems(form.Menu.MenuItems);
            }

            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            Type type = form.GetType();
            while (type != null)
            {
                foreach (FieldInfo f in type.GetFields(flags))
                {
                    object v;
                    try
                    {
                        v = f.GetValue(form);
                    }
                    catch
                    {
                        continue;
                    }
                    if (v == null)
                    {
                        continue;
                    }

                    MainMenu mm = v as MainMenu;
                    if (mm != null)
                    {
                        TranslateMenuItems(mm.MenuItems);
                        continue;
                    }
                    ContextMenu cm = v as ContextMenu;
                    if (cm != null)
                    {
                        TranslateMenuItems(cm.MenuItems);
                        continue;
                    }
                    ToolStrip ts = v as ToolStrip;
                    if (ts != null)
                    {
                        TranslateItems(ts.Items);
                    }
                }
                type = type.BaseType;
            }
        }

        private static void TranslateToolTips(Control root)
        {
            ToolTip tip = FindToolTip(root);
            if (tip == null)
            {
                return;
            }
            ApplyToolTips(tip, root);
        }

        private static ToolTip FindToolTip(Control c)
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            Type type = c.GetType();
            while (type != null)
            {
                foreach (FieldInfo f in type.GetFields(flags))
                {
                    ToolTip t = f.GetValue(c) as ToolTip;
                    if (t != null)
                    {
                        return t;
                    }
                }
                type = type.BaseType;
            }
            foreach (Control child in c.Controls)
            {
                ToolTip t = FindToolTip(child);
                if (t != null)
                {
                    return t;
                }
            }
            return null;
        }

        private static void ApplyToolTips(ToolTip tip, Control c)
        {
            string s = tip.GetToolTip(c);
            if (!string.IsNullOrEmpty(s))
            {
                string zh;
                if (Exact.TryGetValue(s, out zh))
                {
                    tip.SetToolTip(c, zh);
                }
                else
                {
                    string norm = s.Replace("\r\n", "\n");
                    if (norm != s && Exact.TryGetValue(norm, out zh))
                    {
                        tip.SetToolTip(c, zh);
                    }
                }
            }
            foreach (Control child in c.Controls)
            {
                ApplyToolTips(tip, child);
            }
        }

    }
}
