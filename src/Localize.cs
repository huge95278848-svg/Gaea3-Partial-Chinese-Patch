using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

// Display-only translation. This add-on uses public WPF APIs, never writes the graph or Gaea's installation.
public static class StartupHook {
    static readonly string home=Path.GetDirectoryName(typeof(StartupHook).Assembly.Location);
    static readonly Dictionary<string,string> table=new(StringComparer.OrdinalIgnoreCase);
    static readonly ConditionalWeakTable<DependencyObject, Pair> seen=new();
    static FontFamily font;
    sealed class Pair { public string en,zh; public FontFamily original; }
    static DispatcherTimer timer;
    static bool chinese=true;
    static int translated;
    static int failures;
    static void Status(string msg) {
        try {File.WriteAllText(Path.Combine(home,"status.txt"),DateTime.Now.ToString("s")+"  "+msg+Environment.NewLine);}catch{}
    }
    public static void Initialize() {
        try {
            if(!string.Equals(Path.GetFileName(Environment.ProcessPath),"Gaea.exe",StringComparison.OrdinalIgnoreCase)
             || Assembly.GetEntryAssembly()?.GetName().Name!="Gaea")return;
            Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS",null);
            foreach(string row in File.ReadLines(Path.Combine(home,"lang","zh-CN.tsv"))) {
                var pair=row.Split('\t');
                if(pair.Length>=2 && !row.StartsWith("#") && pair[0].Length>0 && pair[1].Length>0)table[pair[0]]=pair[1];
            }
            Status("已载入 "+table.Count+" 条。等待窗口。");
            Register();
        } catch(Exception e){Status("中文加载失败 "+e.GetType().Name);}
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Register() {
        EventManager.RegisterClassHandler(typeof(Window),FrameworkElement.LoadedEvent,new RoutedEventHandler(WindowReady),true);
        EventManager.RegisterClassHandler(typeof(Window),Keyboard.PreviewKeyDownEvent,new KeyEventHandler(KeyDown),true);
        EventManager.RegisterClassHandler(typeof(TextBlock),FrameworkElement.LoadedEvent,new RoutedEventHandler(TextLoaded),true);
        EventManager.RegisterClassHandler(typeof(ContextMenu),ContextMenu.OpenedEvent,new RoutedEventHandler(PopupReady),true);
        EventManager.RegisterClassHandler(typeof(MenuItem),MenuItem.SubmenuOpenedEvent,new RoutedEventHandler(PopupReady),true);
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(Start));
    }
    static void Start() {
        try {
            var a=Application.Current;
            if(a==null || !a.CheckAccess() || timer!=null) return;
            font=new FontFamily("Microsoft YaHei UI");
            timer=new DispatcherTimer(DispatcherPriority.Background,a.Dispatcher){Interval=TimeSpan.FromMilliseconds(650)};
            timer.Tick+=(_,__)=>Refresh();
            timer.Start();
            Refresh();
        }catch(Exception e){Status(e.GetType().Name);}
    }
    static void WindowReady(object o,RoutedEventArgs e){Start();}
    static void PopupReady(object o,RoutedEventArgs e){
        if(timer!=null && timer.Dispatcher.CheckAccess())
          timer.Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(Refresh));
    }
    static void TextLoaded(object o,RoutedEventArgs e){
        if(timer!=null && timer.Dispatcher.CheckAccess() && o is TextBlock t && t.IsVisible) Apply(t);
    }
    static void KeyDown(object sender,KeyEventArgs e) {
        if(e.IsRepeat || Keyboard.Modifiers!=(ModifierKeys.Control|ModifierKeys.Shift|ModifierKeys.Alt) || (e.Key!=Key.L && e.SystemKey!=Key.L)) return;
        chinese=!chinese; e.Handled=true; Refresh();
    }
    static void Apply(TextBlock t) => Display(t,TextBlock.TextProperty);
    static void Set(FrameworkElement t,DependencyProperty dp,Pair p) {
        t.SetCurrentValue(dp,chinese?p.zh:p.en);
        if(t is TextBlock block && p.original!=null)
            block.SetCurrentValue(TextBlock.FontFamilyProperty,chinese?font:p.original);
    }
    static void Display(FrameworkElement t,DependencyProperty dp) {
        try {
            var s=t.GetValue(dp) as string;
            if(string.IsNullOrEmpty(s) || s.Length>300)return;
            if(seen.TryGetValue(t,out var old)) {
                if(old.zh==s) {
                    if(!chinese)Set(t,dp,old);
                    return;
                }
                if(old.en==s) {
                    if(chinese)Set(t,dp,old);
                    return;
                }
                if(t is TextBlock tb && old.original!=null)tb.SetCurrentValue(TextBlock.FontFamilyProperty,old.original);
                seen.Remove(t);
            }
            if(!chinese)return;
            var key=s.Trim();
            if(key.Length==0)return;
            if(!table.TryGetValue(key,out string z)){
                int pos=key.IndexOf('_');
                if(pos>=0 && pos+1<key.Length && table.TryGetValue(key.Remove(pos,1).TrimEnd('.','…'),out z)){
                    if(t is not TextBlock) z+="(_"+char.ToUpperInvariant(key[pos+1])+")";
                    if(key.EndsWith("...") || key.EndsWith("…"))z+="…";
                } else if(key.EndsWith(":") && table.TryGetValue(key.TrimEnd(':'),out z))z+="：";
                else if(key.EndsWith("...") && table.TryGetValue(key[..^3],out z))z+="…";
                else if(key.EndsWith("…") && table.TryGetValue(key[..^1],out z))z+="…";
                else return;
            }
            if(s==z)return;
            if(key=="New" || key=="Add" || key=="Normal"){
                DependencyObject parent=t;
                for(int i=0;i<12 && parent is Visual;i++){
                    if(parent is ComboBox || parent is ComboBoxItem){
                        z=key=="New"?"新版":key=="Add"?"相加":"正常"; break;
                    }
                    parent=VisualTreeHelper.GetParent(parent);
                }
            }
            if(t.TemplatedParent is TextBoxBase || t.TemplatedParent is PasswordBox)return;
            var be=BindingOperations.GetBindingBase(t,dp);
            if(be!=null && (be is not Binding b || b.Mode==BindingMode.TwoWay || b.Mode==BindingMode.OneWayToSource))return;
            if(t is TextBlock block && (block.Inlines.Count>1 || (block.Inlines.FirstInline!=null && block.Inlines.FirstInline is not System.Windows.Documents.Run)))return;
            var info=new Pair{en=s,zh=s.Replace(key,z),original=(t as TextBlock)?.FontFamily};
            seen.Add(t,info);
            Set(t,dp,info);
            translated++;
        } catch { failures++; }
    }
    static void Visit(DependencyObject v,int depth,ref int remaining){
        if(depth>110 || --remaining<0 || v is not Visual || v is TextBoxBase || v is PasswordBox || v is DocumentViewerBase || v is WebBrowser)return;
        if(v is UIElement el && !el.IsVisible)return;
        if(v is ContentPresenter c && c.TemplatedParent is MenuItem && c.Content is string) Display(c,ContentPresenter.ContentProperty);
        if(v is AccessText a) {Display(a,AccessText.TextProperty);return;}
        if(v is TextBlock t){Apply(t);return;}
        var n=VisualTreeHelper.GetChildrenCount(v);
        for(int i=0;i<n && remaining>0;i++)Visit(VisualTreeHelper.GetChild(v,i),depth+1,ref remaining);
    }
    static int last=-1;
    static void Refresh(){
        try{
            if(timer==null || !timer.Dispatcher.CheckAccess())return;
            foreach(PresentationSource source in PresentationSource.CurrentSources) {
                if(source.IsDisposed || !source.CheckAccess() || source.RootVisual is not Visual root)continue;
                int limit=30000; Visit(root,0,ref limit);
            }
            if(last!=translated && (last<10 || translated-last>50)){
                last=translated;
                Status("词表 "+table.Count+" 条，累计翻译 "+translated+" 个显示控件，跳过异常 "+failures+" 次。Ctrl+Alt+Shift+L 切换语言。");
            }
        }catch(Exception e){if(++failures<5)Status("刷新跳过 "+e.GetType().Name);}
    }
}
