// Ata Asistan - Designed by atakajmer
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

class Toast : Form {
  protected override bool ShowWithoutActivation { get { return true; } }
  protected override CreateParams CreateParams { get { CreateParams p = base.CreateParams; p.ExStyle |= 0x08000088; return p; } }
}

static class Ui {
  public static readonly Color Navy = Color.FromArgb(16,27,61), Cobalt = Color.FromArgb(59,91,255), Mint = Color.FromArgb(46,230,166),
    Side = Color.FromArgb(21,34,42), Card = Color.FromArgb(21,34,42), Paper = Color.FromArgb(10,18,22), Ink = Color.FromArgb(232,236,250),
    Line = Color.FromArgb(50,66,76), Field = Color.FromArgb(14,24,30), Mist = Color.FromArgb(150,162,195), Active = Color.FromArgb(34,56,62);
  public static GraphicsPath Round(RectangleF r, float c) {
    GraphicsPath p = new GraphicsPath(); float d = c * 2;
    p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right-d, r.Y, d, d, 270, 90);
    p.AddArc(r.Right-d, r.Bottom-d, d, d, 0, 90); p.AddArc(r.X, r.Bottom-d, d, d, 90, 90); p.CloseFigure(); return p;
  }
  public static void Shape(Control c, float r) { using (GraphicsPath p = Round(new RectangleF(0, 0, c.Width, c.Height), r)) c.Region = new Region(p); }
  public static void Dark(Control root) {
    foreach (Control c in root.Controls) {
      if (c is TextBox || c is ListBox || c is ComboBox) { c.BackColor = Field; c.ForeColor = Ink; }
      if (c is TextBox) ((TextBox)c).BorderStyle = BorderStyle.None;
      if (c is ListBox) ((ListBox)c).BorderStyle = BorderStyle.None;
      if (c is ComboBox) ((ComboBox)c).FlatStyle = FlatStyle.Flat;
      Dark(c);
    }
  }
  static void Word(Graphics g, string t, Color c, RectangleF to) {
    using (GraphicsPath p = new GraphicsPath()) using (FontFamily f = new FontFamily("Segoe UI")) using (Brush b = new SolidBrush(c)) {
      p.AddString(t, f, (int)FontStyle.Bold, 100, new PointF(0, 0), StringFormat.GenericTypographic);
      RectangleF r = p.GetBounds();
      using (Matrix m = new Matrix(r, new PointF[] { new PointF(to.Left, to.Top), new PointF(to.Right, to.Top), new PointF(to.Left, to.Bottom) })) p.Transform(m);
      g.FillPath(b, p);
    }
  }
  // Simge: üstte "ATA", altta "TexT" ve imleç
  public static void Logo(Graphics g, float x, float y, float s, bool off) {
    g.SmoothingMode = SmoothingMode.AntiAlias;
    RectangleF r = new RectangleF(x, y, s, s);
    using (GraphicsPath p = Round(r, s * .22f))
    using (LinearGradientBrush b = new LinearGradientBrush(r, off ? Color.DarkGray : Cobalt, off ? Color.DimGray : Navy, 60f)) g.FillPath(b, p);
    Word(g, "ATA", Color.White, new RectangleF(x+s*.13f, y+s*.18f, s*.74f, s*.32f));
    Word(g, "TexT", off ? Color.Gainsboro : Mint, new RectangleF(x+s*.15f, y+s*.60f, s*.56f, s*.22f));
    using (Brush b = new SolidBrush(Color.White)) g.FillRectangle(b, x+s*.78f, y+s*.57f, s*.06f, s*.28f);
  }
}

class Toggle : CheckBox {
  public Toggle() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); }
  protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
    TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width - 50, Height), Ui.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    float x = Width - 44, y = (Height - 22) / 2f;
    using (GraphicsPath p = Ui.Round(new RectangleF(x, y, 40, 22), 11)) using (Brush b = new SolidBrush(Checked ? Ui.Mint : Ui.Line)) g.FillPath(b, p);
    g.FillEllipse(Brushes.White, x + (Checked ? 21 : 3), y + 3, 16, 16);
    if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, ClientRectangle);
  }
}

class Flat : Button {
  public bool Primary;
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
    using (GraphicsPath p = Ui.Round(new RectangleF(1, 1, Width - 3, Height - 3), 9)) {
      using (Brush b = new SolidBrush(Primary ? Ui.Mint : Parent.BackColor)) g.FillPath(b, p);
      using (Pen n = new Pen(Ui.Mint, 1.5f)) g.DrawPath(n, p);
    }
    TextRenderer.DrawText(g, Text, Font, ClientRectangle, Primary ? Ui.Paper : Ui.Mint, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
    if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -4, -4));
  }
}

// Sol menü düğmesi (Wide = false) ve ana sayfa satırı (Wide = true)
class Tile : Button {
  public bool Selected, Wide, Divider; public string Note;
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
    if (Wide) {
      using (Font f = new Font("Segoe UI Semibold", 12)) TextRenderer.DrawText(g, Text, f, new Point(4, 24), Ui.Ink);
      TextRenderer.DrawText(g, Note, Font, new Point(5, 58), Ui.Mist);
      if (Divider) using (Pen n = new Pen(Ui.Line)) g.DrawLine(n, 8, Height - 2, Width, Height - 2);
    } else {
      using (GraphicsPath p = Ui.Round(new RectangleF(0, 0, Width - 1, Height - 1), 10))
      using (Brush b = new SolidBrush(Selected ? Ui.Active : Ui.Field)) g.FillPath(b, p);
      if (Selected) using (Brush b = new SolidBrush(Ui.Mint)) g.FillRectangle(b, 0, 10, 3, Height - 20);
      TextRenderer.DrawText(g, Text, Font, new Rectangle(7, 0, Width - 9, Height), Selected ? Ui.Ink : Ui.Mist,
        TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }
    if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -4, -4));
  }
}

class Mic : Button {
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
    using (Brush b = new SolidBrush(Ui.Active)) g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
    float x = Width / 2f;
    using (GraphicsPath p = Ui.Round(new RectangleF(x - 5, 9, 10, 18), 5)) using (Brush b = new SolidBrush(Ui.Mint)) g.FillPath(b, p);
    using (Pen n = new Pen(Ui.Mint, 2)) { g.DrawArc(n, x - 9, 13, 18, 18, 0, 180); g.DrawLine(n, x, 31, x, 36); g.DrawLine(n, x - 5, 36, x + 5, 36); }
    if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, ClientRectangle);
  }
}

class App : Form {
  const string Version = "1.3.1";
  const string Repo = "goodfour32-jpg/ata-asistan";
  const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

  delegate IntPtr Hook(int n, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int id, Hook h, IntPtr mod, uint thread);
  [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h, int n, IntPtr w, IntPtr l);
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern IntPtr GetModuleHandle(string n);
  [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
  [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, IntPtr p);
  [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint t);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int ToUnicodeEx(uint vk, uint sc, byte[] state, StringBuilder buf, int size, uint flags, IntPtr hkl);
  [DllImport("user32.dll")] static extern uint SendInput(uint n, INPUT[] i, int size);
  [StructLayout(LayoutKind.Sequential)] struct MOUSE { public int x, y; public uint data, flags, time; public IntPtr extra; }
  [StructLayout(LayoutKind.Sequential)] struct KEY { public ushort vk, scan; public uint flags, time; public IntPtr extra; }
  [StructLayout(LayoutKind.Explicit)] struct UNION { [FieldOffset(0)] public MOUSE m; [FieldOffset(0)] public KEY k; }
  [StructLayout(LayoutKind.Sequential)] struct INPUT { public uint type; public UNION u; }

  static readonly CultureInfo tr = new CultureInfo("tr-TR");
  static readonly Dictionary<string,string> words = new Dictionary<string,string>();
  static readonly string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AtaAsistan");
  static Mutex mutex;

  // ---- Düzeltme kuralları ----
  static void LoadWords(string text) {
    foreach (string line in text.Split('\n')) {
      string[] p = line.Trim().TrimStart('\uFEFF').Split(new char[] {'='}, 2);
      if (p.Length == 2 && p[0].Trim() != "" && p[1].Trim() != "") words[p[0].Trim().ToLower(tr)] = p[1].Trim();
    }
  }
  static void ReloadWords() {
    words.Clear();
    Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("kelimeler.txt");
    if (s != null) using (StreamReader r = new StreamReader(s, Encoding.UTF8)) LoadWords(r.ReadToEnd());
    string shared = Path.Combine(dir, "ortak-kelimeler.txt");
    if (On("ortak") && File.Exists(shared)) LoadWords(File.ReadAllText(shared, Encoding.UTF8));
    string own = Path.Combine(dir, "kelimeler.txt");
    if (File.Exists(own)) LoadWords(File.ReadAllText(own, Encoding.UTF8));
  }
  static string Cap(string s) { return s.Substring(0,1).ToUpper(tr) + s.Substring(1); }
  static string FixWord(string w) {
    string low = w.ToLower(tr), r;
    if (!words.TryGetValue(low, out r)) {
      Match m = Regex.Match(low, "^(\\p{L}{3,}?)(m[ıiuü]s[ıiuü]n([ıiuü]z)?|m[ıiuü]y[ıiuü][mz])$");
      Match q = Regex.Match(low, "^(\\p{L}{3,}?)(m[ıiuü](d[ıiuü]r|yd[ıiuü]([mk]|n([ıiuü]z)?)?|ym[ıiuü]ş([ıiuü]z)?)?)$");
      if (q.Success && !Regex.IsMatch(q.Groups[1].Value, "^(var|yok|değil|hazır|mümkün|tamam|doğru|müsait|uygun|öyle|oldu|geldi|yapıldı)$|(yor|ecek|acak|miş|mış|ir|ır|ur|ür|ar|er)$")) q = Match.Empty;
      if (q.Success && q.Groups[1].Value == "yir") q = Match.Empty;
      if (m.Success && !Regex.IsMatch(low, "^(resmi|samimi|cami|daimi)") && !Regex.IsMatch(m.Groups[1].Value, "^(bil|gel|git)$"))
        r = m.Groups[1].Value + " " + m.Groups[2].Value;
      else if (q.Success) r = q.Groups[1].Value + " " + q.Groups[2].Value;
      else if (low.Contains("mktay") || low.Contains("mktey")) r = low.Replace("mktay", "maktay").Replace("mktey", "mektey");
    }
    if (r == null) return w;
    return char.IsUpper(w[0]) ? Cap(r) : r;
  }
  static string FixLine(string line) {
    string t = line.Trim();
    if (t == "" || Regex.IsMatch(t, "https?:|www\\.|@|^#\\S*$")) return line;
    t = Regex.Replace(t, "[ \\t]+", " ");
    t = Regex.Replace(t, "#\\S+|\\p{L}+", m => m.Value[0] == '#' ? m.Value : FixWord(m.Value));
    t = Regex.Replace(t, " ([,.;:!?])", "$1");
    t = Regex.Replace(t, "([,;!?])(?=\\p{L})", "$1 ");
    t = Regex.Replace(t, "^([Mm]erhaba|[Ss]elam|[Gg]ünaydın)(?= )", "$1,");
    t = Regex.Replace(t, "([Nn]asılsın(ız)?)(?= \\p{L})", "$1?");
    t = Regex.Replace(t, "(?<!\\p{L})(\\p{L}{2,}) (bey|hanım)(?!\\p{L})", m =>
      Regex.IsMatch(m.Groups[1].Value.ToLower(tr), "^(bir|bu|şu|ve|her|hangi|sayın|değerli|genç|yaşlı)$")
        ? m.Value : Cap(m.Groups[1].Value) + " " + Cap(m.Groups[2].Value));
    if (char.IsLetter(t[t.Length-1]) && !Regex.IsMatch(t, "#\\S*$"))
      t += Regex.IsMatch(t.ToLower(tr), "(^| )(m[ıiuü](s[ıiuü]n([ıiuü]z)?|y[ıiuü][mz]|yd[ıiuü]([mk]|n([ıiuü]z)?)?|ym[ıiuü]ş)?|nasılsın(ız)?|neden|niye|mıdır|midir|mudur|acaba)$") ? "?" : ".";
    return Regex.Replace(t, "(^|[.!?…] )(\\p{L})", m => m.Groups[1].Value + m.Groups[2].Value.ToUpper(tr));
  }
  static string EndMark(string line) {
    string[] parts = line.ToLower(tr).Split('.', '!', '?');
    string t = parts[parts.Length-1].Trim();
    if (t == "" || !char.IsLetter(line[line.Length-1]) || Regex.IsMatch(line, "https?:|www|@")) return "";
    bool q = Regex.IsMatch(t, "(^| )(m[ıiuü](s[ıiuü]n([ıiuü]z)?|y[ıiuü][mz]|yd[ıiuü]([mk]|n([ıiuü]z)?)?|ym[ıiuü]ş|d[ıiuü]r)?|nasılsın(ız)?|acaba)$")
      || (Regex.IsMatch(t, "(^| )(neden|niye|nasıl|kaç)( |$|s)") && !Regex.IsMatch(t, "bil|duğu|düğü|dığı|diği"));
    if (q) return "?";
    return t.Contains(" ") ? "." : "";
  }
  static string Fix(string text) {
    string[] lines = text.Replace("\r\n", "\n").Split('\n');
    for (int i = 0; i < lines.Length; i++) lines[i] = FixLine(lines[i]);
    return string.Join("\r\n", lines);
  }

  // ---- Ayarlar ----
  static readonly Dictionary<string,string> cfg = new Dictionary<string,string>(), cuts = new Dictionary<string,string>();
  const string DefaultCuts = "selam=Selamlar, sizlere nasıl yardımcı olabilirim?\r\nbekle=Kontrol sağlıyorum, lütfen kısa bir süre bekleyiniz.\r\ntsk=Bizi tercih ettiğiniz için teşekkür ederiz.\r\niyigun=İyi günler dileriz.";
  static string Get(string k, string d) { string v; return cfg.TryGetValue(k, out v) ? v : d; }
  static bool On(string k) { return Get(k, "1") == "1"; }
  static void Set(string k, string v) { cfg[k] = v; SaveCfg(); }
  static void SaveCfg() {
    List<string> l = new List<string>(); foreach (var p in cfg) l.Add(p.Key + "=" + p.Value);
    try { File.WriteAllLines(Path.Combine(dir, "ayarlar.txt"), l.ToArray(), Encoding.UTF8); } catch { }
  }
  static void LoadPairs(string file, Dictionary<string,string> into) {
    into.Clear();
    if (File.Exists(file)) foreach (string x in File.ReadAllLines(file, Encoding.UTF8)) {
      string[] p = x.Split(new char[] {'='}, 2); if (p.Length == 2 && p[0].Trim() != "") into[p[0].Trim()] = p[1];
    }
  }
  static void Count() {
    string day = DateTime.Today.ToString("yyyyMMdd");
    int n = Get("gun", "") == day ? int.Parse(Get("sayac", "0")) : 0;
    cfg["gun"] = day; cfg["sayac"] = (n + 1).ToString();
  }
  static void LoadCuts() {
    Dictionary<string,string> own = new Dictionary<string,string>();
    LoadPairs(Path.Combine(dir, "kisaltmalar.txt"), own);
    if (On("ortak")) LoadPairs(Path.Combine(dir, "ortak-kisaltmalar.txt"), cuts); else cuts.Clear();
    Dictionary<string,string> defaults = new Dictionary<string,string>();
    foreach (string x in DefaultCuts.Split('\n')) {
      string[] kv = x.TrimEnd('\r').Split(new char[] {'='}, 2); defaults[kv[0]] = kv[1];
    }
    // Değiştirilmemiş varsayılan satır, ortak listedeki yeni metni ezmesin
    foreach (var p in own) {
      string d;
      if (cuts.ContainsKey(p.Key) && defaults.TryGetValue(p.Key, out d) && d == p.Value) continue;
      cuts[p.Key] = p.Value;
    }
  }
  void SyncShared() {
    if (!On("ortak")) return;
    foreach (string item in new string[] { "ortak-kelimeler.txt", "ortak-kisaltmalar.txt" }) {
      string name = item;
      WebClient w = Client();
      w.DownloadStringCompleted += (s, e) => {
        try {
          if (e.Error != null || e.Result.Length > 200000) return;
          File.WriteAllText(Path.Combine(dir, name), e.Result, Encoding.UTF8);
          ReloadWords(); LoadCuts();
        } catch { }
      };
      w.DownloadStringAsync(new Uri("https://raw.githubusercontent.com/" + Repo + "/main/" + name));
    }
  }
  static string Greeting() { int h = DateTime.Now.Hour; return h < 11 ? "Günaydın" : h < 18 ? "İyi günler" : "İyi akşamlar"; }
  static string Polite(string t) {
    string[] map = {"olmaz","maalesef bu mümkün değildir","bekle","lütfen bekleyiniz","tamam","tabii ki","bilmiyorum","kontrol edip size bilgi vereceğim","hayır","maalesef hayır"};
    for (int i = 0; i < map.Length; i += 2) t = Regex.Replace(t, "(?<!\\p{L})" + map[i] + "(?!\\p{L})", map[i+1], RegexOptions.IgnoreCase);
    return Fix(t);
  }

  // ---- Anlık düzeltme ----
  Hook keyHook, mouseHook;
  StringBuilder word = new StringBuilder();
  bool start, ended, skip;
  StringBuilder line = new StringBuilder();
  CheckBox caps, punct;
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  StringBuilder cmd;
  string undoOld, undoNew;
  bool excluded;
  void SendText(int back, string text) {
    List<INPUT> l = new List<INPUT>();
    for (int i = 0; i < back; i++) Add(l, 8, 0);
    foreach (char ch in text) Add(l, 0, ch);
    SendInput((uint)l.Count, l.ToArray(), Marshal.SizeOf(typeof(INPUT)));
  }
  static bool Excluded(IntPtr h) {
    try {
      int id; GetWindowThreadProcessId(h, out id);
      if (id == Process.GetCurrentProcess().Id) return true;
      string name = Process.GetProcessById(id).ProcessName.ToLowerInvariant();
      foreach (string x in Get("haric", DefaultExcluded).Split(',')) if (x.Trim().ToLowerInvariant() == name) return true;
    } catch { }
    return false;
  }
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out int id);
  const string DefaultExcluded = "keepass,keepassxc,bitwarden,1password,windowsterminal,cmd,powershell,code,devenv,mstsc";
  IntPtr window;
  void Reset() { skip = false; cmd = null; undoOld = null; word.Length = 0; line.Length = 0; start = false; ended = false; }
  static bool Down(int k) { return (GetAsyncKeyState(k) & 0x8000) != 0; }
  static void Add(List<INPUT> list, ushort vk, ushort ch) {
    for (int up = 0; up < 2; up++) {
      INPUT i = new INPUT(); i.type = 1; i.u.k.vk = vk; i.u.k.scan = ch;
      i.u.k.flags = (uint)((vk == 0 ? 4 : 0) | (up == 1 ? 2 : 0));
      list.Add(i);
    }
  }
  bool Replace(string suffix, bool enter) {
    if (word.Length == 0) return false;
    string old = word.ToString(), neu = FixWord(old);
    if (start && caps.Checked) neu = Cap(neu);
    if (Regex.IsMatch(old.ToLower(tr), "^(www|https?)$")) neu = old.ToLower(CultureInfo.InvariantCulture);
    line.Length = Math.Max(0, line.Length - old.Length); line.Append(neu);
    if (old == neu) return false;
    Count();
    if (!enter && On("geri")) { undoOld = old + suffix; undoNew = neu + suffix; }
    List<INPUT> list = new List<INPUT>();
    for (int i = 0; i < old.Length; i++) Add(list, 8, 0);
    foreach (char c in neu + suffix) Add(list, 0, c);
    if (enter) Add(list, 13, 0);
    SendInput((uint)list.Count, list.ToArray(), Marshal.SizeOf(typeof(INPUT)));
    return true;
  }
  IntPtr OnMouse(int n, IntPtr w, IntPtr l) {
    int msg = (int)w;
    if (n >= 0 && (msg == 0x201 || msg == 0x204 || msg == 0x207)) Reset();
    return CallNextHookEx(IntPtr.Zero, n, w, l);
  }
  IntPtr OnKey(int n, IntPtr w, IntPtr l) {
    try {
      if (n >= 0 && ((int)w == 0x100 || (int)w == 0x104) && (Marshal.ReadInt32(l, 8) & 0x10) == 0
          && Handle_((uint)Marshal.ReadInt32(l), (uint)Marshal.ReadInt32(l, 4))) return (IntPtr)1;
    } catch { Reset(); }
    return CallNextHookEx(IntPtr.Zero, n, w, l);
  }
  bool Handle_(uint vk, uint sc) {
    if (!live.Checked || (vk >= 0xA0 && vk <= 0xA5) || (vk >= 0x10 && vk <= 0x12) || vk == 0x14) return false;
    IntPtr now = GetForegroundWindow();
    if (now != window) { Reset(); window = now; excluded = Excluded(now); UpdateIcon(); }
    if (excluded) return false;
    if (ContainsFocus) return false;
    bool altGr = Down(0xA5);
    if (Down(0x5B) || (!altGr && (Down(0x11) || Down(0x12)))) { Reset(); return false; }
    string uo = undoOld, un = undoNew; undoOld = null;
    if (skip && vk == 8) return false;
    if (skip && vk == 13) { Reset(); start = true; return false; }
    if (vk == 8 && uo != null) { SendText(un.Length, uo); line.Length = 0; word.Length = 0; return true; }
    if (vk == 8 && cmd != null) { if (cmd.Length > 0) cmd.Length--; else cmd = null; return false; }
    if (vk == 8) {
      if (line.Length == 0) { Reset(); return false; }
      line.Length--;
      if (word.Length > 0) word.Length--;
      else { string left = line.ToString().TrimEnd(); start = left == "" || ".!?".IndexOf(left[left.Length-1]) >= 0; }
      return false;
    }
    if (vk == 13) {
      bool sent = false;
      if (!Down(0x10)) {
        string old = word.ToString();
        string neu = old == "" ? "" : FixWord(old);
        if (start && caps.Checked && neu != "") neu = Cap(neu);
        string full = line.ToString(0, Math.Max(0, line.Length - old.Length)) + neu;
        string mark = punct.Checked && full != "" ? EndMark(full) : "";
        if (old != neu || mark != "") {
          List<INPUT> keys = new List<INPUT>();
          if (old != neu) for (int i = 0; i < old.Length; i++) Add(keys, 8, 0);
          foreach (char ch in (old != neu ? neu : "") + mark) Add(keys, 0, ch);
          Add(keys, 13, 0);
          SendInput((uint)keys.Count, keys.ToArray(), Marshal.SizeOf(typeof(INPUT)));
          sent = true;
        }
      }
      Reset(); start = true; return sent;
    }
    byte[] state = new byte[256];
    if (Down(0x10)) state[0x10] = 0x80;
    if (Control.IsKeyLocked(Keys.CapsLock)) state[0x14] = 1;
    if (altGr) { state[0x11] = 0x80; state[0x12] = 0x80; }
    StringBuilder buf = new StringBuilder(8);
    if (ToUnicodeEx(vk, sc, state, buf, 8, 4, GetKeyboardLayout(GetWindowThreadProcessId(now, IntPtr.Zero))) != 1) { Reset(); return false; }
    char c = buf[0];
    if (c == '#') { Reset(); skip = true; return false; }
    if (skip) { if (c == ' ') Reset(); return false; }
    if (cmd != null) {
      if (char.IsLetter(c)) { cmd.Append(c); return false; }
      string key = cmd.ToString().ToLower(tr), val; int back = cmd.Length + 1; cmd = null;
      if (c == ' ' && (cuts.TryGetValue(key, out val) || (key == "s" && (val = Greeting()) != null))) {
        SendText(back, val + " "); Count(); line.Length = 0; word.Length = 0; start = false; return true;
      }
      if (c == ' ') { Reset(); return false; }
    }
    if (On("kisa") && word.Length == 0 && c.ToString() == Get("isaret", ">") && (line.Length == 0 || line[line.Length-1] == ' ')) { cmd = new StringBuilder(); return false; }
    if (char.IsLetter(c)) {
      bool big = caps.Checked && start && word.Length == 0 && char.IsLower(c);
      if (big) {
        c = char.ToUpper(c, tr);
        List<INPUT> one = new List<INPUT>(); Add(one, 0, c);
        SendInput((uint)one.Count, one.ToArray(), Marshal.SizeOf(typeof(INPUT)));
      }
      word.Append(c); line.Append(c); ended = false; return big;
    }
    if (" .,!?;:".IndexOf(c) < 0) { Reset(); return false; }
    bool had = word.Length > 0, done = Replace(c.ToString(), false);
    bool shortened = c == '.' && Regex.IsMatch(word.ToString().ToLower(tr), "^(vb|vs|örn|bkz|dr|sn|no)$");
    line.Append(c);
    word.Length = 0;
    if (had) start = false;
    if (".!?".IndexOf(c) >= 0) ended = !shortened;
    else if (c == ' ') { if (ended) start = true; }
    else ended = false;
    return done;
  }

  // ---- Insert ile düzeltme ----
  static string Copy() {
    SendKeys.SendWait("^c");
    for (int n = 0; n < 8 && !Clipboard.ContainsText(); n++) Thread.Sleep(50);
    return Clipboard.GetText();
  }
  void FixSelection(Func<string,string> change) {
    if (ContainsFocus) { input.Text = change(input.Text); return; }
    if (Excluded(GetForegroundWindow())) { Say("Bu programda düzeltme kapalı."); return; }
    string old = null;
    try {
      while (Down(0x2D)) Thread.Sleep(30);
      if (Clipboard.ContainsText()) old = Clipboard.GetText();
      Clipboard.Clear();
      string text = Copy();
      if (text.Trim() == "") { Say("Önce metni seçin."); return; }
      if (text.Length > 5000) { Say("En fazla 5000 karakter seçin."); return; }
      Say("Düzeltiliyor...");
      Clipboard.SetText(change(text));
      Count();
      SendKeys.SendWait("^v");
      Thread.Sleep(400);
    } catch (Exception ex) { Say(ex.Message); }
    finally { try { if (!string.IsNullOrEmpty(old)) Clipboard.SetText(old); } catch { } Reset(); }
  }
  protected override void WndProc(ref Message m) {
    if (m.Msg == 0x0312) {
      int id = (int)m.WParam;
      if (id == 1) FixSelection(Fix); else if (id == 2 && On("ucan")) Finder(); else if (id == 3 && On("menu")) QuickMenu();
    }
    base.WndProc(ref m);
  }

  // ---- Uçan yanıt kutusu ve hızlı menü ----
  Form finder;
  void Finder() {
    IntPtr target = GetForegroundWindow();
    if (finder != null) finder.Dispose();
    Form f = finder = new Form { Text = "Ata hızlı yanıt", ClientSize = new Size(520, 260), StartPosition = FormStartPosition.CenterScreen, TopMost = true, FormBorderStyle = FormBorderStyle.FixedToolWindow, KeyPreview = true, Font = Font, BackColor = Ui.Paper };
    TextBox q = new TextBox { Dock = DockStyle.Top };
    ListBox l = new ListBox { Dock = DockStyle.Fill };
    f.Controls.Add(l); f.Controls.Add(q);
    List<string> all = new List<string>(cuts.Values);
    string file = Path.Combine(dir, "yanitlar.txt");
    if (File.Exists(file)) all.AddRange(File.ReadAllLines(file, Encoding.UTF8));
    Action fill = () => { l.Items.Clear(); foreach (string x in all) if (x != "" && x.ToLower(tr).Contains(q.Text.ToLower(tr))) l.Items.Add(x); if (l.Items.Count > 0) l.SelectedIndex = 0; };
    Action pick = () => {
      if (l.SelectedItem == null) return;
      string text = l.SelectedItem.ToString().Replace(" ¶ ", "\r\n");
      f.Close(); SetForegroundWindow(target); Thread.Sleep(150);
      Clipboard.SetText(text); SendKeys.SendWait("^v"); Reset();
    };
    q.TextChanged += delegate { fill(); };
    l.DoubleClick += delegate { pick(); };
    f.KeyDown += (s, e) => {
      if (e.KeyCode == Keys.Escape) f.Close();
      else if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; pick(); }
      else if (e.KeyCode == Keys.Down && l.SelectedIndex < l.Items.Count - 1) { l.SelectedIndex++; e.Handled = true; }
      else if (e.KeyCode == Keys.Up && l.SelectedIndex > 0) { l.SelectedIndex--; e.Handled = true; }
    };
    Ui.Dark(f); fill(); f.Show(); SetForegroundWindow(f.Handle); q.Focus();
  }
  void QuickMenu() {
    IntPtr target = GetForegroundWindow();
    ContextMenuStrip m = new ContextMenuStrip();
    Action<string, Func<string,string>> add = (name, f) => m.Items.Add(name, null, delegate { SetForegroundWindow(target); Thread.Sleep(150); FixSelection(f); });
    add("Düzelt", Fix); add("Kibarlaştır", Polite); add("TÜMÜ BÜYÜK", t => t.ToUpper(tr)); add("küçük harf", t => t.ToLower(tr));
    m.BackColor = Ui.Field; m.ForeColor = Ui.Ink; m.ShowImageMargin = false;
    SetForegroundWindow(Handle); m.Show(Cursor.Position);
  }

  // ---- Arayüz ----
  Toast toast;
  System.Windows.Forms.Timer toastTimer = new System.Windows.Forms.Timer();
  NotifyIcon tray;
  CheckBox live;
  TextBox input;
  bool quitting;

  void Say(string text) {
    if (toast != null) toast.Dispose();
    Rectangle a = Screen.PrimaryScreen.WorkingArea;
    toast = new Toast { FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual, ShowInTaskbar = false,
      Size = new Size(320, 80), BackColor = Ui.Navy, Location = new Point(a.Right - 332, a.Bottom - 92) };
    toast.Controls.Add(new Label { Text = "Ata Asistan\n" + text, Dock = DockStyle.Fill, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter });
    toast.Show(); toast.Refresh();
    toastTimer.Stop(); toastTimer.Start();
  }
  static T Put<T>(Control parent, string text, int x, int y, int w, int h) where T : Control, new() {
    T c = new T(); c.Text = text; c.SetBounds(x, y, w, h); parent.Controls.Add(c); return c;
  }
  static TextBox Box(Control p, int y, int h) {
    TextBox t = Put<TextBox>(p, "", 10, y, 492, h); t.Multiline = true; t.Height = h; t.ScrollBars = ScrollBars.Vertical; t.MaxLength = 0; return t;
  }
  static Flat Button_(Control p, string text, int x, Action click) {
    Flat b = Put<Flat>(p, text, x, 328, 110, 34); b.Primary = x == 10;
    b.Click += delegate { try { click(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Ata Asistan"); } };
    return b;
  }
  void CopyText(string s) { if (s != "") { Clipboard.SetText(s); Say("Kopyalandı."); } }

  static Icon MakeIcon(Color color) {
    Bitmap b = new Bitmap(32, 32);
    using (Graphics g = Graphics.FromImage(b)) Ui.Logo(g, 0, 0, 31, color == Color.Gray);
    return Icon.FromHandle(b.GetHicon());
  }

  [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);
  // Windows sesle yazma (Win+H)
  void Dictate() {
    input.Focus();
    List<INPUT> keys = new List<INPUT>();
    ushort[] vks = { 0x5B, 0x48, 0x48, 0x5B };
    for (int i = 0; i < 4; i++) {
      INPUT k = new INPUT(); k.type = 1; k.u.k.vk = vks[i]; k.u.k.flags = (uint)(i > 1 ? 2 : 0); keys.Add(k);
    }
    SendInput((uint)keys.Count, keys.ToArray(), Marshal.SizeOf(typeof(INPUT)));
  }
  string Today() { return Get("gun", "") == DateTime.Today.ToString("yyyyMMdd") ? Get("sayac", "0") : "0"; }

  App() {
    Text = "Ata Asistan " + Version; ClientSize = new Size(720, 510); Icon = MakeIcon(Color.RoyalBlue); Font = new Font("Segoe UI", 10);
    StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; BackColor = Ui.Paper; ForeColor = Ui.Ink;
    Panel host = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Paper }, side = new Panel { Dock = DockStyle.Left, Width = 104, BackColor = Ui.Side };
    Label title = new Label { Dock = DockStyle.Top, Height = 90, Padding = new Padding(14, 8, 0, 0), Font = new Font("Segoe UI Semibold", 21) };
    Controls.Add(host); Controls.Add(title); Controls.Add(side);
    string[] names = { "Ana sayfa", "Hazır mesajlar", "Kısaltmalarım", "Kendi kelimelerim", "Ayarlar" };
    string[] shorts = { "Ana sayfa", "Hazır\nmesajlar", "Kısaltma", "Kelimeler", "Ayarlar" };
    Panel[] pages = new Panel[names.Length]; Tile[] nav = new Tile[names.Length];
    title.Paint += (s, e) => {
      if (pages[0] != null && pages[0].Visible) TextRenderer.DrawText(e.Graphics, "Bugün " + Today() + " düzeltme yaptın", Font, new Point(16, 58), Ui.Mist);
    };
    side.Paint += (s, e) => Ui.Logo(e.Graphics, 18, 8, 64, false);
    Action<int> go = n => {
      for (int i = 0; i < pages.Length; i++) { pages[i].Visible = i == n; nav[i].Selected = i == n; nav[i].Invalidate(); }
      title.Text = n == 0 ? Greeting() : names[n]; title.Invalidate();
    };
    for (int i = 0; i < names.Length; i++) {
      int n = i;
      pages[i] = new Panel { Dock = DockStyle.Fill }; host.Controls.Add(pages[i]);
      nav[i] = Put<Tile>(side, shorts[i], 0, 88 + i * 62, 96, 54); nav[i].AccessibleName = names[i];
      nav[i].Click += delegate { go(n); };
    }
    go(0);
    VisibleChanged += delegate { title.Invalidate(); };
    Panel p1 = pages[0], p2 = pages[1], p5 = pages[2], p3 = pages[3], p4 = pages[4];

    Panel card = Put<Panel>(p1, "", 14, 0, 364, 406); card.BackColor = Ui.Card; Ui.Shape(card, 16);
    Panel field = Put<Panel>(card, "", 16, 16, 332, 308); field.BackColor = Ui.Field; Ui.Shape(field, 12);
    input = Put<TextBox>(field, "", 14, 14, 304, 236); input.Multiline = true; input.Height = 236; input.MaxLength = 0;
    Label hint = Put<Label>(field, "Metnini yaz veya yapıştır", 16, 14, 260, 24); hint.ForeColor = Ui.Mist; hint.BackColor = Ui.Field; hint.BringToFront();
    hint.Click += delegate { input.Focus(); };
    input.TextChanged += delegate { hint.Visible = input.Text == ""; };
    Mic mic = Put<Mic>(field, "", 276, 256, 44, 44); mic.AccessibleName = "Sesle yaz";
    mic.Click += delegate { Dictate(); };
    Button_(card, "Düzelt", 10, () => input.Text = Fix(input.Text)).SetBounds(16, 340, 224, 48);
    Button_(card, "Kopyala", 128, () => CopyText(input.Text)).SetBounds(248, 340, 100, 48);
    string[] notes = { "Sık kullandıkların", ">selam, >bekle", "Sözlüğünü büyüt" };
    for (int i = 1; i <= 3; i++) {
      int n = i;
      Tile t = Put<Tile>(p1, names[i], 394, (i - 1) * 134, 222, 122); t.Wide = true; t.Divider = i < 3; t.Note = notes[i - 1];
      t.Click += delegate { go(n); };
    }

    string cutFile = Path.Combine(dir, "kisaltmalar.txt");
    if (!File.Exists(cutFile)) File.WriteAllText(cutFile, DefaultCuts, Encoding.UTF8);
    LoadCuts();
    TextBox ct = Box(p5, 10, 270); ct.Text = File.ReadAllText(cutFile, Encoding.UTF8);
    Put<Label>(p5, "Kısaltma işareti:", 16, 292, 120, 26);
    ComboBox sign = Put<ComboBox>(p5, "", 140, 289, 60, 28); sign.DropDownStyle = ComboBoxStyle.DropDownList;
    sign.Items.AddRange(new object[] { ">", ".", "/" }); sign.SelectedItem = Get("isaret", ">");
    sign.SelectedIndexChanged += delegate { Set("isaret", sign.SelectedItem.ToString()); };
    Button_(p5, "Kaydet", 10, () => { File.WriteAllText(cutFile, ct.Text, Encoding.UTF8); LoadCuts(); Say("Kaydedildi."); });

    string replyFile = Path.Combine(dir, "yanitlar.txt");
    ListBox list = Put<ListBox>(p2, "", 10, 10, 492, 180); list.HorizontalScrollbar = true;
    if (File.Exists(replyFile)) foreach (string s in File.ReadAllLines(replyFile, Encoding.UTF8)) if (s != "") list.Items.Add(s);
    TextBox reply = Box(p2, 198, 120);
    list.SelectedIndexChanged += delegate { if (list.SelectedItem != null) reply.Text = list.SelectedItem.ToString().Replace(" ¶ ", "\r\n"); };
    Action save = () => { List<string> all = new List<string>(); foreach (object o in list.Items) all.Add(o.ToString()); File.WriteAllLines(replyFile, all.ToArray(), Encoding.UTF8); };
    Button_(p2, "Ekle", 10, () => { if (reply.Text.Trim() != "") { list.Items.Add(reply.Text.Trim().Replace("\r\n", " ¶ ")); save(); } });
    Button_(p2, "Sil", 128, () => { if (list.SelectedIndex >= 0) { list.Items.RemoveAt(list.SelectedIndex); save(); } });
    Button_(p2, "Kopyala", 246, () => CopyText(reply.Text));

    string wordFile = Path.Combine(dir, "kelimeler.txt");
    TextBox own = Box(p3, 10, 310);
    if (File.Exists(wordFile)) own.Text = File.ReadAllText(wordFile, Encoding.UTF8);
    Button_(p3, "Kaydet", 10, () => { File.WriteAllText(wordFile, own.Text, Encoding.UTF8); ReloadWords(); Say("Kaydedildi."); });

    p4.AutoScroll = true;
    Action<string, int> head = (t, y) => { Label h2 = Put<Label>(p4, t, 16, y, 300, 26); h2.Font = new Font("Segoe UI Semibold", 12); h2.ForeColor = Ui.Mint; };
    head("Yazım", 4); head("Kısayollar", 184); head("Genel", 300);
    live = Option(p4, "Yazarken anlık düzeltme", "anlik", 32);
    caps = Option(p4, "Cümle başı büyük harf", "buyuk", 60);
    punct = Option(p4, "Enter'da cümle sonu noktalaması", "nokta", 88);
    Option(p4, "Geri alma (hemen Backspace)", "geri", 116);
    Put<Label>(p4, "Kapalı kalacak programlar:", 16, 148, 176, 24);
    TextBox ex = Put<TextBox>(p4, Get("haric", DefaultExcluded), 196, 146, 280, 26);
    ex.Leave += delegate { Set("haric", ex.Text); window = IntPtr.Zero; };
    Option(p4, "Kısaltmalar (>selam, >s)", "kisa", 212);
    Option(p4, "Uçan yanıt kutusu (Ctrl+Shift+Boşluk)", "ucan", 240);
    Option(p4, "Hızlı menü (Ctrl+Shift+Insert)", "menu", 268);
    CheckBox auto = Put<Toggle>(p4, "Bilgisayar açılınca başlat", 16, 328, 460, 28);
    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunKey)) auto.Checked = k.GetValue("AtaAsistan") != null;
    auto.CheckedChanged += delegate {
      using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunKey)) {
        if (auto.Checked) k.SetValue("AtaAsistan", "\"" + Application.ExecutablePath + "\""); else k.DeleteValue("AtaAsistan", false);
      }
    };
    Option(p4, "Kapalıyken gri simge", "gosterge", 356);
    Option(p4, "Açılış ekranı", "acilis", 384);
    Option(p4, "Ortak kelime ve kısaltmaları al (açılışta)", "ortak", 412).CheckedChanged += delegate { ReloadWords(); LoadCuts(); SyncShared(); };
    Put<Flat>(p4, "Güncellemeleri denetle", 16, 450, 220, 34).Click += delegate { CheckUpdate(true); };
    Label stats = Put<Label>(p4, "", 16, 492, 460, 66);
    VisibleChanged += delegate { stats.Text = "Bugün " + Today() + " düzeltme yaptım\nSürüm " + Version + "\nDesigned by atakajmer"; };

    Ui.Dark(host);
    int night = 1; try { DwmSetWindowAttribute(Handle, 20, ref night, 4); } catch { }
    ContextMenuStrip menu = new ContextMenuStrip();
    Action open = () => { Show(); WindowState = FormWindowState.Normal; Activate(); };
    menu.Items.Add("Ana pencere", null, delegate { open(); });
    ToolStripMenuItem item = new ToolStripMenuItem("Anlık düzeltme") { Checked = true, CheckOnClick = true };
    item.CheckedChanged += delegate { live.Checked = item.Checked; };
    item.Checked = live.Checked; live.CheckedChanged += delegate { item.Checked = live.Checked; };
    menu.Items.Add(item);
    menu.Items.Add("Çıkış", null, delegate { Quit(); });
    blue = Icon; gray = MakeIcon(Color.Gray);
    tray = new NotifyIcon { Icon = Icon, Text = "Ata Asistan", ContextMenuStrip = menu, Visible = true };
    tray.DoubleClick += delegate { open(); };
    FormClosing += (s, e) => { if (!quitting && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } };
    toastTimer.Interval = 2500; toastTimer.Tick += delegate { toastTimer.Stop(); if (toast != null) toast.Hide(); };

    IntPtr h = Handle;
    if (!RegisterHotKey(h, 1, 0x4000, 0x2D)) MessageBox.Show("Insert tuşu başka bir program tarafından kullanılıyor.", "Ata Asistan");
    RegisterHotKey(h, 2, 0x4006, 0x20); RegisterHotKey(h, 3, 0x4006, 0x2D);
    UpdateIcon();
    keyHook = OnKey; mouseHook = OnMouse;
    IntPtr mod = GetModuleHandle(null);
    if (SetWindowsHookEx(13, keyHook, mod, 0) == IntPtr.Zero) MessageBox.Show("Anlık düzeltme başlatılamadı.", "Ata Asistan");
    SetWindowsHookEx(14, mouseHook, mod, 0);
  }
  Icon blue, gray;
  void UpdateIcon() {
    if (tray == null) return;
    bool off = On("gosterge") && (!live.Checked || excluded);
    tray.Icon = off ? gray : blue;
  }
  CheckBox Option(Control p, string text, string key, int y) {
    CheckBox c = Put<Toggle>(p, text, 16, y, 460, 28); c.Checked = On(key);
    c.CheckedChanged += delegate { Set(key, c.Checked ? "1" : "0"); UpdateIcon(); };
    return c;
  }
  void Quit() { SaveCfg(); quitting = true; tray.Visible = false; Application.Exit(); }

  void Shortcut() {
    string ico = Path.Combine(dir, "ata4.ico");
    MemoryStream ms = new MemoryStream();
    using (Bitmap big = new Bitmap(256, 256)) { using (Graphics g = Graphics.FromImage(big)) Ui.Logo(g, 0, 0, 255, false); big.Save(ms, System.Drawing.Imaging.ImageFormat.Png); }
    using (BinaryWriter b = new BinaryWriter(File.Create(ico))) {
      b.Write(new byte[] {0,0,1,0,1,0,0,0,0,0,1,0,32,0}); b.Write((int)ms.Length); b.Write(22); b.Write(ms.ToArray());
    }
    Type t = Type.GetTypeFromProgID("WScript.Shell");
    string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Ata Asistan.lnk");
    object link = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, Activator.CreateInstance(t), new object[] { path });
    link.GetType().InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] { Application.ExecutablePath });
    link.GetType().InvokeMember("IconLocation", BindingFlags.SetProperty, null, link, new object[] { ico });
    link.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
  }

  // ---- Güncelleme (GitHub Releases) ----
  static WebClient Client() { WebClient w = new WebClient(); w.Headers.Add("User-Agent", "AtaAsistan"); w.Encoding = Encoding.UTF8; return w; }
  bool updating;
  void CheckUpdate(bool manual) {
    if (updating) return;
    updating = true;
    WebClient w = Client();
    w.DownloadStringCompleted += (s, e) => {
      try {
        string json = e.Result;
        string latest = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"v([0-9.]+)\"").Groups[1].Value;
        if (new System.Version(latest) <= new System.Version(Version)) { updating = false; if (manual) Say("Uygulama güncel."); return; }
        if (MessageBox.Show("Yeni sürüm var: " + latest + "\nŞimdi güncellensin mi?", "Ata Asistan", MessageBoxButtons.YesNo) != DialogResult.Yes) { updating = false; return; }
        Download(latest);
      } catch (Exception) { updating = false; if (manual) Say("Güncelleme denetlenemedi."); }
    };
    w.DownloadStringAsync(new Uri("https://api.github.com/repos/" + Repo + "/releases/latest"));
  }
  void Download(string v) {
    string exe = Application.ExecutablePath, tmp = exe + ".new", url = "https://github.com/" + Repo + "/releases/download/v" + v + "/AtaAsistan.exe";
    WebClient w = Client();
    Action<Exception> fail = ex => { updating = false; MessageBox.Show("Güncelleme başarısız: " + ex.Message, "Ata Asistan"); };
    w.DownloadFileCompleted += (s, e) => {
      if (e.Error != null) { fail(e.Error); return; }
      WebClient h = Client();
      h.DownloadStringCompleted += (s2, e2) => {
        try {
          string expected = e2.Result.Trim().ToLowerInvariant(), actual;
          using (SHA256 sha = SHA256.Create()) using (FileStream f = File.OpenRead(tmp)) actual = BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
          if (expected != actual) throw new Exception("İndirilen dosya doğrulanamadı.");
          File.Delete(exe + ".old");
          File.Move(exe, exe + ".old");
          try { File.Move(tmp, exe); } catch { File.Move(exe + ".old", exe); throw; }
          mutex.Dispose();
          Process.Start(exe);
          Quit();
        } catch (Exception ex) { fail(ex); }
      };
      h.DownloadStringAsync(new Uri(url + ".sha256"));
    };
    Say("Güncelleme indiriliyor...");
    w.DownloadFileAsync(new Uri(url), tmp);
  }

  static void Splash() {
    using (Form f = new Form { FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.CenterScreen, Size = new Size(640, 360), TopMost = true, Opacity = 0, ShowInTaskbar = false }) {
      System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
      path.AddArc(0, 0, 40, 40, 180, 90); path.AddArc(600, 0, 40, 40, 270, 90); path.AddArc(600, 320, 40, 40, 0, 90); path.AddArc(0, 320, 40, 40, 90, 90); path.CloseFigure();
      f.Region = new Region(path);
      int step = 0;
      f.Paint += (s, e) => {
        Graphics g = e.Graphics; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        using (Brush bg = new SolidBrush(Ui.Navy)) g.FillRectangle(bg, f.ClientRectangle);
        StringFormat c = new StringFormat { Alignment = StringAlignment.Center };
        Ui.Logo(g, 260, 45, 120, false);
        using (Font mid = new Font("Segoe UI Semibold", 26)) g.DrawString("Ata Asistan", mid, Brushes.White, new RectangleF(0, 182, 640, 55), c);
        g.FillRectangle(Brushes.DimGray, 170, 254, 300, 6); g.FillRectangle(Brushes.MediumSpringGreen, 170, 254, step * 5, 6);
        using (Font small = new Font("Segoe UI", 11)) g.DrawString("Designed by atakajmer, sürüm " + Version, small, Brushes.White, new RectangleF(0, 310, 640, 30), c);
      };
      f.Show();
      for (step = 0; step <= 60; step++) { f.Opacity = Math.Min(1.0, step / 15.0); f.Invalidate(); Application.DoEvents(); Thread.Sleep(35); }
    }
  }

  [STAThread] static void Main() {
    Application.EnableVisualStyles();
    bool first;
    mutex = new Mutex(true, "TurkceAsistan_atakajmer", out first);
    if (!first) { MessageBox.Show("Uygulama zaten çalışıyor. Saatin yanındaki ATA simgesine bakın.", "Ata Asistan"); return; }
    try {
      ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
      Directory.CreateDirectory(dir);
      try { File.Delete(Application.ExecutablePath + ".old"); } catch { }
      LoadPairs(Path.Combine(dir, "ayarlar.txt"), cfg);
      ReloadWords();
      if (On("acilis")) Splash();
      App app = new App();
      try { app.Shortcut(); } catch { }
      app.Say("Hazır. Düzeltmek için Insert tuşuna basın.");
      app.SyncShared();
      app.CheckUpdate(false);
      Application.Run();
    } catch (Exception ex) { MessageBox.Show("Başlatma hatası: " + ex.Message, "Ata Asistan"); }
  }
}
