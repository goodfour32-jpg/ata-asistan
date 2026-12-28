// Ata Asistan - Designed by atakajmer
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
using System.Xml;
using Microsoft.Win32;

class Toast : Form {
  protected override bool ShowWithoutActivation { get { return true; } }
  protected override CreateParams CreateParams { get { CreateParams p = base.CreateParams; p.ExStyle |= 0x08000088; return p; } }
}

static class Ui {
  public static Color Navy = Color.FromArgb(14,22,48), Cobalt = Color.FromArgb(75,107,255), Mint = Color.FromArgb(46,230,166),
    Danger = Color.FromArgb(255,107,129), Side = Color.FromArgb(12,18,24), Card = Color.FromArgb(18,28,38),
    Paper = Color.FromArgb(9,14,19), Ink = Color.FromArgb(238,242,250), Line = Color.FromArgb(40,60,76),
    Field = Color.FromArgb(20,33,44), Mist = Color.FromArgb(136,156,178), Active = Color.FromArgb(24,45,56),
    NavIdle = Color.FromArgb(14,21,28), BtnInk = Color.FromArgb(9,16,20);

  public static readonly string FontName = PickFont();
  static string PickFont() {
    try {
      foreach (FontFamily ff in FontFamily.Families)
        if (string.Equals(ff.Name, "Inter", StringComparison.OrdinalIgnoreCase)) return "Inter";
    } catch { }
    return "Segoe UI";
  }
  public static Font F(float size, FontStyle style) { return new Font(FontName, size, style); }

  public static void ApplyTheme(string name) {
    if (name == "mor") {
      Navy = Color.FromArgb(20,17,40); Cobalt = Color.FromArgb(56,189,248); Mint = Color.FromArgb(167,139,250);
      Danger = Color.FromArgb(251,113,133); Side = Color.FromArgb(13,12,24); Card = Color.FromArgb(22,20,40);
      Paper = Color.FromArgb(10,9,19); Ink = Color.FromArgb(240,238,250); Line = Color.FromArgb(52,47,86);
      Field = Color.FromArgb(27,25,48); Mist = Color.FromArgb(154,148,190); Active = Color.FromArgb(38,34,68);
      NavIdle = Color.FromArgb(16,15,28); BtnInk = Color.FromArgb(14,13,24);
    } else if (name == "zumrut") {
      Navy = Color.FromArgb(10,28,22); Cobalt = Color.FromArgb(251,191,36); Mint = Color.FromArgb(52,211,153);
      Danger = Color.FromArgb(248,113,113); Side = Color.FromArgb(9,18,16); Card = Color.FromArgb(15,31,27);
      Paper = Color.FromArgb(7,14,12); Ink = Color.FromArgb(233,247,243); Line = Color.FromArgb(36,70,60);
      Field = Color.FromArgb(19,40,34); Mist = Color.FromArgb(130,172,160); Active = Color.FromArgb(24,54,46);
      NavIdle = Color.FromArgb(11,22,19); BtnInk = Color.FromArgb(9,19,17);
    } else if (name == "gunduz") {
      Navy = Color.FromArgb(15,23,42); Cobalt = Color.FromArgb(37,99,235); Mint = Color.FromArgb(13,148,136);
      Danger = Color.FromArgb(225,29,72); Side = Color.FromArgb(226,232,240); Card = Color.FromArgb(255,255,255);
      Paper = Color.FromArgb(241,245,249); Ink = Color.FromArgb(15,23,42); Line = Color.FromArgb(203,213,225);
      Field = Color.FromArgb(248,250,252); Mist = Color.FromArgb(100,116,139); Active = Color.FromArgb(204,251,241);
      NavIdle = Color.FromArgb(234,239,245); BtnInk = Color.White;
    } else {
      Navy = Color.FromArgb(14,22,48); Cobalt = Color.FromArgb(75,107,255); Mint = Color.FromArgb(46,230,166);
      Danger = Color.FromArgb(255,107,129); Side = Color.FromArgb(12,18,24); Card = Color.FromArgb(18,28,38);
      Paper = Color.FromArgb(9,14,19); Ink = Color.FromArgb(238,242,250); Line = Color.FromArgb(40,60,76);
      Field = Color.FromArgb(20,33,44); Mist = Color.FromArgb(136,156,178); Active = Color.FromArgb(24,45,56);
      NavIdle = Color.FromArgb(14,21,28); BtnInk = Color.FromArgb(9,16,20);
    }
  }

  [DllImport("user32.dll", CharSet = CharSet.Unicode)]
  static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
  public static void Placeholder(TextBox tb, string text) {
    if (tb.Multiline) return;
    if (tb.IsHandleCreated) SendMessage(tb.Handle, 0x1501, 1, text);
    else tb.HandleCreated += delegate { SendMessage(tb.Handle, 0x1501, 1, text); };
  }
  public static Panel Frame(Control parent, Control child, int x, int y, int w, int h, int pad) {
    Panel box = new Panel { BackColor = Field, Tag = "field" };
    box.SetBounds(x, y, w, h);
    bool active = false;
    box.Paint += (s, e) => {
      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
      using (Pen p = new Pen(active ? Mint : Line, 1.2f))
      using (GraphicsPath gp = Round(new RectangleF(0.5f, 0.5f, box.Width - 2, box.Height - 2), 7))
        e.Graphics.DrawPath(p, gp);
    };
    child.GotFocus += delegate { active = true; box.Invalidate(); };
    child.LostFocus += delegate { active = false; box.Invalidate(); };
    child.SetBounds(pad, pad, w - pad * 2, h - pad * 2);
    box.Controls.Add(child);
    parent.Controls.Add(box);
    return box;
  }

  public static GraphicsPath Round(RectangleF r, float c) {
    GraphicsPath p = new GraphicsPath(); float d = c * 2;
    p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right-d, r.Y, d, d, 270, 90);
    p.AddArc(r.Right-d, r.Bottom-d, d, d, 0, 90); p.AddArc(r.X, r.Bottom-d, d, d, 90, 90); p.CloseFigure(); return p;
  }
  public static void Shape(Control c, float r) { using (GraphicsPath p = Round(new RectangleF(0, 0, c.Width, c.Height), r)) c.Region = new Region(p); }
  public static void Dark(Control root) {
    foreach (Control c in root.Controls) {
      if (c is Panel && "field".Equals(c.Tag)) c.BackColor = Field;
      else if (c is Panel && "card".Equals(c.Tag)) c.BackColor = Card;
      if (c is TextBox || c is ListBox || c is ComboBox) { c.BackColor = Field; c.ForeColor = Ink; }
      if (c is TextBox) ((TextBox)c).BorderStyle = BorderStyle.None;
      if (c is ListBox) ((ListBox)c).BorderStyle = BorderStyle.None;
      if (c is ComboBox) ((ComboBox)c).FlatStyle = FlatStyle.Flat;
      Dark(c);
    }
  }
  static void Word(Graphics g, string t, Color c, RectangleF to) {
    using (GraphicsPath p = new GraphicsPath()) using (FontFamily f = new FontFamily(FontName)) using (Brush b = new SolidBrush(c)) {
      p.AddString(t, f, (int)FontStyle.Bold, 100, new PointF(0, 0), StringFormat.GenericTypographic);
      RectangleF r = p.GetBounds();
      using (Matrix m = new Matrix(r, new PointF[] { new PointF(to.Left, to.Top), new PointF(to.Right, to.Top), new PointF(to.Left, to.Bottom) })) p.Transform(m);
      g.FillPath(b, p);
    }
  }
  // Modern premium squircle logo: "ATA" + mint "TexT" + imleç çizgisi
  public static void Logo(Graphics g, float x, float y, float s, bool off) {
    g.SmoothingMode = SmoothingMode.AntiAlias;
    RectangleF r = new RectangleF(x, y, s, s);
    using (GraphicsPath p = Round(r, s * .25f))
    using (LinearGradientBrush b = new LinearGradientBrush(r, off ? Color.FromArgb(120,126,134) : Cobalt, off ? Color.FromArgb(72,78,86) : Navy, 55f))
      g.FillPath(b, p);
    using (GraphicsPath inner = Round(new RectangleF(x + s*.03f, y + s*.03f, s*.94f, s*.94f), s * .23f))
    using (Pen pen = new Pen(Color.FromArgb(off ? 60 : 75, 255, 255, 255), Math.Max(1f, s * .025f)))
      g.DrawPath(pen, inner);
    if (!off) {
      using (GraphicsPath glow = Round(new RectangleF(x+s*.10f, y+s*.08f, s*.80f, s*.40f), s*.18f))
      using (LinearGradientBrush gb = new LinearGradientBrush(new RectangleF(x, y, s, s*.5f), Color.FromArgb(40,255,255,255), Color.FromArgb(0,255,255,255), 90f))
        g.FillPath(gb, glow);
    }
    Word(g, "ATA", Color.White, new RectangleF(x+s*.14f, y+s*.19f, s*.72f, s*.31f));
    Word(g, "TexT", off ? Color.Gainsboro : Mint, new RectangleF(x+s*.15f, y+s*.60f, s*.55f, s*.21f));
    using (GraphicsPath cur = Round(new RectangleF(x+s*.77f, y+s*.56f, s*.065f, s*.29f), s*.03f))
    using (Brush b = new SolidBrush(off ? Color.Gainsboro : Mint)) g.FillPath(b, cur);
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
  public bool Primary, Danger;
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
    Color accent = Danger ? Ui.Danger : Ui.Mint;
    using (GraphicsPath p = Ui.Round(new RectangleF(1, 1, Width - 3, Height - 3), 9)) {
      using (Brush b = new SolidBrush(Primary ? accent : Parent.BackColor)) g.FillPath(b, p);
      using (Pen n = new Pen(accent, 1.5f)) g.DrawPath(n, p);
    }
    TextRenderer.DrawText(g, Text, Font, ClientRectangle, Primary ? Ui.BtnInk : accent, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
    if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -4, -4));
  }
}

// Sol menü düğmesi (Wide = false) ve ana sayfa satırı (Wide = true)
class Tile : Button {
  public bool Selected, Wide, Divider; public string Note;
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
    if (Wide) {
      using (Font f = Ui.F(12, FontStyle.Bold)) TextRenderer.DrawText(g, Text, f, new Point(4, 24), Ui.Ink);
      TextRenderer.DrawText(g, Note, Font, new Point(5, 58), Ui.Mist);
      if (Divider) using (Pen n = new Pen(Ui.Line)) g.DrawLine(n, 8, Height - 2, Width, Height - 2);
    } else {
      using (GraphicsPath p = Ui.Round(new RectangleF(0, 0, Width - 1, Height - 1), 10))
      using (Brush b = new SolidBrush(Selected ? Ui.Active : Ui.NavIdle)) g.FillPath(b, p);
      if (Selected) {
        using (GraphicsPath bar = Ui.Round(new RectangleF(0, 10, 3.5f, Height - 20), 2))
        using (Brush b = new SolidBrush(Ui.Mint)) g.FillPath(b, bar);
      }
      TextRenderer.DrawText(g, Text, Font, new Rectangle(9, 0, Width - 11, Height), Selected ? Ui.Ink : Ui.Mist,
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
  const string Version = "2.0.0";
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
  const string Extra = "farketmez=fark etmez\nfarkettim=fark ettim\nherbir=her bir\nbirsürü=bir sürü\nartarda=art arda\nbikaç=birkaç\nayrıyetten=ayrıca\ninşaallah=inşallah\ndeyil=değil\ndegil=değil\nicin=için\ncok=çok\nsey=şey\nguncel=güncel\nhesabiniza=hesabınıza\nuyeliginiz=üyeliğiniz\nyatirdiginiz=yatırdığınız\ncekim=çekim\nyapildi=yapıldı\nodeme=ödeme\nislem=işlem";
  static void ReloadWords() {
    words.Clear();
    Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("kelimeler.txt");
    if (s != null) using (StreamReader r = new StreamReader(s, Encoding.UTF8)) LoadWords(r.ReadToEnd());
    LoadWords(Extra);
    string shared = Path.Combine(dir, "ortak-kelimeler.txt");
    if (On("ortak") && File.Exists(shared)) LoadWords(File.ReadAllText(shared, Encoding.UTF8));
    string own = Path.Combine(dir, "kelimeler.txt");
    if (File.Exists(own)) LoadWords(File.ReadAllText(own, Encoding.UTF8));
  }
  static string Cap(string s) { return string.IsNullOrEmpty(s) ? s : s.Substring(0,1).ToUpper(tr) + s.Substring(1); }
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
  static bool On(string k) { return Get(k, k == "onizle" || k == "tikbuyuk" ? "0" : "1") == "1"; }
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
    int n = 0;
    if (Get("gun", "") == day) int.TryParse(Get("sayac", "0"), out n);
    cfg["gun"] = day; cfg["sayac"] = (n + 1).ToString();
  }
  // Hazır mesaj kısayolları: işaretsiz yazılınca da açılır
  static readonly Dictionary<string,string> quick = new Dictionary<string,string>();
  static void LoadCuts() {
    quick.Clear();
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
    foreach (string[] m in LoadMsgs())
      foreach (string k in m[3].Split(','))
        if (k.Trim() != "") cuts[k.Trim().ToLower(tr)] = quick[k.Trim().ToLower(tr)] = m[2].Replace("\r\n", " ");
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
    for (int i = 0; i < map.Length; i += 2) t = Regex.Replace(t, "(?<!lütfen )(?<!\\p{L})" + map[i] + "(?!\\p{L})", map[i+1], RegexOptions.IgnoreCase);
    return Fix(t);
  }

  // ---- Anlık düzeltme ----
  Hook keyHook, mouseHook;
  StringBuilder word = new StringBuilder();
  bool start, ended, skip;
  StringBuilder raw = new StringBuilder();
  // {imlec} varsa imleç oraya götürülür, yoksa sona boşluk eklenir
  static string Tokens(string val) {
    return val.Replace("{selam}", Greeting()).Replace("{tarih}", DateTime.Now.ToString("dd.MM.yyyy")).Replace("{saat}", DateTime.Now.ToString("HH:mm"));
  }
  void Expand(int back, string val) {
    val = Tokens(val);
    int at = val.IndexOf("{imlec}"), left = 0;
    if (at >= 0) { val = val.Remove(at, 7); left = val.Length - at; } else val += " ";
    SendText(back, val);
    if (left > 0) {
      List<INPUT> keys = new List<INPUT>();
      for (int i = 0; i < left * 2; i++) {
        INPUT k = new INPUT(); k.type = 1; k.u.k.vk = 0x25; k.u.k.flags = (uint)(i % 2 == 0 ? 1 : 3); keys.Add(k);
      }
      SendInput((uint)keys.Count, keys.ToArray(), Marshal.SizeOf(typeof(INPUT)));
    }
    Count(); Reset();
  }
  StringBuilder line = new StringBuilder();
  CheckBox caps, punct;
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  StringBuilder cmd;
  string undoOld, undoNew;
  bool excluded, allSelected;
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
  void Reset() { raw.Length = 0; skip = false; cmd = null; undoOld = null; word.Length = 0; line.Length = 0; start = false; ended = false; allSelected = false; }
  static bool Down(int k) { return (GetAsyncKeyState(k) & 0x8000) != 0; }
  static void Add(List<INPUT> list, ushort vk, ushort ch) {
    for (int up = 0; up < 2; up++) {
      INPUT i = new INPUT(); i.type = 1; i.u.k.vk = vk; i.u.k.scan = ch;
      i.u.k.flags = (uint)((vk == 0 ? 4 : 0) | (up == 1 ? 2 : 0));
      list.Add(i);
    }
  }
  static string Trigger(string typed, IDictionary<string,string> keys) {
    if (keys.ContainsKey(typed)) return typed;
    Match m = Regex.Match(typed, "[\\p{L}\\d]+$");
    return m.Success && keys.ContainsKey(m.Value) ? m.Value : null;
  }
  void Preview() {
    string full = line.ToString().TrimEnd();
    string mark = full == "" ? "" : EndMark(full);
    if (mark != "") Say("Enter ile: " + (full.Length > 70 ? "…" + full.Substring(full.Length - 70) : full) + mark);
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
    if (n >= 0 && (msg == 0x201 || msg == 0x204 || msg == 0x207)) { Reset(); start = On("tikbuyuk"); }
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
    if (now != window) { Reset(); start = On("tikbuyuk"); window = now; excluded = Excluded(now); UpdateIcon(); }
    if (excluded) return false;
    if (ContainsFocus) return false;
    bool altGr = Down(0xA5);
    if (Down(0x11) && vk == 0x41) { Reset(); allSelected = true; return false; }
    if (Down(0x5B) || (!altGr && (Down(0x11) || Down(0x12)))) { Reset(); return false; }
    string uo = undoOld, un = undoNew; undoOld = null;
    if (allSelected && (vk == 8 || vk == 0x2E)) { Reset(); start = true; return false; }
    if (vk == 0x2E) { Reset(); start = true; return false; }
    if (skip && vk == 8) return false;
    if (skip && vk == 13) { Reset(); start = true; return false; }
    if (vk == 8 && uo != null) { SendText(un.Length, uo); line.Length = 0; word.Length = 0; raw.Length = 0; return true; }
    if (vk == 8 && raw.Length > 0) raw.Length--;
    if (vk == 8 && cmd != null) { if (cmd.Length > 0) cmd.Length--; else cmd = null; return false; }
    if (vk == 8) {
      if (line.Length == 0) { Reset(); start = true; return false; }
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
    if (allSelected) { Reset(); start = true; }
    if (c == '#') { Reset(); skip = true; return false; }
    if (skip) { if (c == ' ') Reset(); return false; }
    if (cmd != null) {
      if (char.IsLetterOrDigit(c)) { cmd.Append(c); return false; }
      string key = cmd.ToString().ToLower(tr), val; int back = cmd.Length + 1; cmd = null;
      if (c == ' ' && (cuts.TryGetValue(key, out val) || (key == "s" && (val = Greeting()) != null))) {
        Expand(back, val); return true;
      }
      if (c == ' ') { Reset(); return false; }
    }
    if (On("kisa")) {
      string msg;
      if (c != ' ') {
        raw.Append(c);
        string key = Trigger(raw.ToString().ToLower(tr), quick);
        if (key != null) { msg = quick[key]; Expand(key.Length - 1, msg); return true; }
        if (char.IsDigit(c)) { line.Append(c); word.Length = 0; return false; }
      } else {
        string key = raw.Length > 0 ? Trigger(raw.ToString().ToLower(tr), quick) : null;
        if (key != null) { Expand(key.Length, quick[key]); return true; }
        raw.Length = 0;
      }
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
    if (" .,!?;:".IndexOf(c) < 0) {
      string keep = c == ' ' || char.IsDigit(c) ? "" : raw.ToString();
      Reset(); raw.Append(keep); return false;
    }
    bool had = word.Length > 0, done = Replace(c.ToString(), false);
    bool shortened = c == '.' && Regex.IsMatch(word.ToString().ToLower(tr), "^(vb|vs|örn|bkz|dr|sn|no)$");
    line.Append(c);
    word.Length = 0;
    if (had) start = false;
    if (".!?".IndexOf(c) >= 0) ended = !shortened;
    else if (c == ' ') { if (ended) start = true; }
    else ended = false;
    if (c == ' ' && punct.Checked && On("onizle")) BeginInvoke((Action)Preview);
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
    string old = null; Image pic = null; StringCollection files = null;
    try {
      while (Down(0x2D)) Thread.Sleep(30);
      if (Clipboard.ContainsFileDropList()) files = Clipboard.GetFileDropList();
      else if (Clipboard.ContainsImage()) pic = Clipboard.GetImage();
      else if (Clipboard.ContainsText()) old = Clipboard.GetText();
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
    finally {
      try {
        if (files != null) Clipboard.SetFileDropList(files);
        else if (pic != null) Clipboard.SetImage(pic);
        else if (!string.IsNullOrEmpty(old)) Clipboard.SetText(old);
      } catch { }
      Reset();
    }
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
    foreach (string[] m in LoadMsgs()) { string one = m[2].Replace("\r\n", " ¶ "); if (!all.Contains(one)) all.Add(one); }
    Action fill = () => { l.Items.Clear(); foreach (string x in all) if (x != "" && x.ToLower(tr).Contains(q.Text.ToLower(tr))) l.Items.Add(x); if (l.Items.Count > 0) l.SelectedIndex = 0; };
    Action pick = () => {
      if (l.SelectedItem == null) return;
      string text = Tokens(l.SelectedItem.ToString().Replace(" ¶ ", "\r\n").Replace("{imlec}", ""));
      f.Close(); SetForegroundWindow(target); Thread.Sleep(150);
      try { Clipboard.SetText(text); SendKeys.SendWait("^v"); } catch (Exception ex) { Say(ex.Message); }
      Reset();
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
    TextBox t = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 0 };
    Ui.Frame(p, t, 10, y, 590, h, 8); return t;
  }
  static Flat Button_(Control p, string text, int x, Action click) {
    Flat b = Put<Flat>(p, text, x, 328, 110, 34); b.Primary = x == 10;
    b.Click += delegate { try { click(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Ata Asistan"); } };
    return b;
  }
  void CopyText(string s) { if (s != "") { Clipboard.SetText(s); Say("Kopyalandı."); } }

  static Icon MakeIcon(Color color) {
    using (Bitmap b = new Bitmap(32, 32)) {
      using (Graphics g = Graphics.FromImage(b)) Balloon(g, 32, color == Color.Gray);
      return Icon.FromHandle(b.GetHicon());
    }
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

  // ---- Hazır mesajlar: ad, kategori, mesaj, kısayollar ----
  static string MsgFile { get { return Path.Combine(dir, "yanitlar.txt"); } }
  static string Mine { get { return Get("kullanici", Environment.UserName).ToLower(tr) + ".canned mesajları"; } }
  static List<string[]> LoadMsgs() {
    List<string[]> all = new List<string[]>();
    if (File.Exists(MsgFile)) foreach (string x in File.ReadAllLines(MsgFile, Encoding.UTF8)) {
      if (x.Trim() == "") continue;
      string[] p = x.Split('\t');
      if (p.Length < 4) p = new string[] { x.Length > 30 ? x.Substring(0, 30) : x, Mine, x, "" };
      p[2] = p[2].Replace(" ¶ ", "\r\n"); all.Add(p);
    }
    return all;
  }
  static void SaveMsgs(List<string[]> all) {
    List<string> l = new List<string>();
    foreach (string[] m in all) l.Add(Clean(m[0]) + "\t" + Clean(m[1]) + "\t" + Clean(m[2]) + "\t" + Clean(m[3]));
    File.WriteAllLines(MsgFile, l.ToArray(), Encoding.UTF8);
    LoadCuts();
  }
  static string Clean(string s) { return s.Replace("\r\n", "\n").Replace("\n", " ¶ ").Replace("\t", " "); }

  // Excel'in açtığı "XML Elektronik Tablosu 2003" biçimi (.xls)
  const string Ns = "urn:schemas-microsoft-com:office:spreadsheet";
  static readonly string[] Heads = { "Ad", "Kategori", "Mesaj", "Kısayollar" };
  static void Export(string path, List<string[]> all) {
    XmlWriterSettings set = new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 };
    using (XmlWriter w = XmlWriter.Create(path, set)) {
      w.WriteStartDocument();
      w.WriteProcessingInstruction("mso-application", "progid=\"Excel.Sheet\"");
      w.WriteStartElement("Workbook", Ns); w.WriteAttributeString("xmlns", "ss", null, Ns);
      w.WriteStartElement("Worksheet", Ns); w.WriteAttributeString("ss", "Name", Ns, "Hazir mesajlar");
      w.WriteStartElement("Table", Ns);
      List<string[]> rows = new List<string[]>(); rows.Add(Heads); rows.AddRange(all);
      foreach (string[] r in rows) {
        w.WriteStartElement("Row", Ns);
        foreach (string v in r) {
          w.WriteStartElement("Cell", Ns); w.WriteStartElement("Data", Ns);
          w.WriteAttributeString("ss", "Type", Ns, "String"); w.WriteString(v);
          w.WriteEndElement(); w.WriteEndElement();
        }
        w.WriteEndElement();
      }
      w.WriteEndElement(); w.WriteEndElement(); w.WriteEndElement();
    }
  }
  static int Import(string path, List<string[]> all) {
    XmlDocument doc = new XmlDocument(); doc.XmlResolver = null;
    try { doc.Load(path); }
    catch (XmlException) { throw new Exception("Bu dosya okunamadı. Excel'de 'Farklı kaydet' ile 'XML Elektronik Tablosu 2003' seçip yeniden deneyin."); }
    XmlNodeList sheets = doc.GetElementsByTagName("Worksheet", Ns);
    if (sheets.Count == 0) throw new Exception("Dosyada Excel sayfası bulunamadı.");
    int count = 0;
    foreach (XmlElement row in ((XmlElement)sheets[0]).GetElementsByTagName("Row", Ns)) {
      string[] m = { "", "", "", "" }; int i = 0;
      foreach (XmlElement cell in row.GetElementsByTagName("Cell", Ns)) {
        string at = cell.GetAttribute("Index", Ns); if (at != "") i = int.Parse(at) - 1;
        if (i >= 0 && i < 4) m[i] = cell.InnerText.Trim().Replace("\r\n", "\n").Replace("\n", "\r\n");
        i++;
      }
      if (m[2] == "" || (m[0] == Heads[0] && m[2] == Heads[2])) continue;
      if (m[0] == "") m[0] = m[2].Length > 30 ? m[2].Substring(0, 30) : m[2];
      if (m[1] == "") m[1] = Mine;
      int old = all.FindIndex(x => x[0] == m[0] && x[1] == m[1]);
      if (old >= 0) all[old] = m; else all.Add(m);
      count++;
    }
    return count;
  }

  static Label Caption(Control p, string text, int y) {
    Label l = Put<Label>(p, text, 204, y, 390, 18); l.ForeColor = Ui.Mist; return l;
  }
  Flat newsButton;
  const string News = "2.0.0\n• Kullanıcı girişi ve Hesabım sayfası\n• Yeni balon simge\n• Yenilikler sayfası\n• Kategori adı kullanıcıya özel\n• Ön izleme ve tıklayınca büyük harf varsayılan kapalı\n• Çıkışta klavye ve fare takibi hemen bırakılır\n\n1.6.0\n• -+ gibi simgeli kısayollar, yeni yazım kuralları, ön izleme\n\n1.5.0\n• Yeni tasarım, temalar, hazır mesajlar, Excel aktarımı\n\n1.2.0\n• Ortak kelime ve kısaltmalar\n\n1.1.0\n• Kısaltmalar, uçan yanıt kutusu, hızlı menü, geri alma\n\n1.0\n• İlk EXE sürümü ve otomatik güncelleme";
  static string AccountFile { get { return Path.Combine(dir, "hesap.dat"); } }
  static string Hash(string pass, byte[] salt) { using (var k = new Rfc2898DeriveBytes(pass, salt, 100000)) return Convert.ToBase64String(k.GetBytes(32)); }
  static void SaveAccount(string user, string pass) {
    byte[] salt = new byte[16]; using (var r = RandomNumberGenerator.Create()) r.GetBytes(salt);
    File.WriteAllLines(AccountFile, new string[] { user, Convert.ToBase64String(salt), Hash(pass, salt) }, Encoding.UTF8);
  }
  static bool Check(string user, string pass) {
    string[] a = File.ReadAllLines(AccountFile, Encoding.UTF8);
    return a.Length >= 3 && a[0] == user && a[2] == Hash(pass, Convert.FromBase64String(a[1]));
  }
  static TextBox Secret(Control p, string label, int x, int y, bool hide) {
    Label l = Put<Label>(p, label, x, y, 280, 20); l.ForeColor = Ui.Mist;
    TextBox t = new TextBox { UseSystemPasswordChar = hide, BackColor = Ui.Field, ForeColor = Ui.Ink };
    t.SetBounds(x, y + 22, 280, 28); p.Controls.Add(t); return t;
  }
  static bool Login() {
    if (File.Exists(AccountFile) && Get("giris", "0") == "1") return true;
    bool isNew = !File.Exists(AccountFile);
    using (Form f = new Form { Text = "Ata Asistan", ClientSize = new Size(340, 340), StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, BackColor = Ui.Paper, ForeColor = Ui.Ink, Font = Ui.F(10, FontStyle.Regular) }) {
      Label h = Put<Label>(f, isNew ? "Hesabını oluştur" : "Giriş yap", 30, 16, 280, 34); h.Font = Ui.F(18, FontStyle.Bold);
      TextBox u = Secret(f, "Kullanıcı adı", 30, 60, false), p = Secret(f, "Şifre", 30, 120, true), p2 = Secret(f, "Şifre tekrar", 30, 180, true);
      p2.Parent.Controls[p2.Parent.Controls.IndexOf(p2) - 1].Visible = isNew; p2.Visible = isNew;
      Button ok = Put<Button>(f, isNew ? "Kayıt ol" : "Giriş", 30, 246, 280, 38); ok.BackColor = Ui.Mint; ok.ForeColor = Ui.BtnInk; f.AcceptButton = ok;
      LinkLabel reset = Put<LinkLabel>(f, "Şifremi unuttum (hesabı sıfırla)", 30, 296, 280, 24); reset.LinkColor = Ui.Mint; reset.Visible = !isNew;
      reset.Click += delegate {
        if (MessageBox.Show("Yerel hesap silinsin mi? Mesajların silinmez.", "Ata Asistan", MessageBoxButtons.YesNo) == DialogResult.Yes) { File.Delete(AccountFile); f.DialogResult = DialogResult.Retry; }
      };
      ok.Click += delegate {
        string name = u.Text.Trim();
        if (isNew) {
          if (name == "" || name.Contains("=") || p.Text.Length < 4 || p.Text != p2.Text) { MessageBox.Show("Kullanıcı adı yaz; şifre en az 4 karakter olmalı ve iki alan aynı olmalı.", "Ata Asistan"); return; }
          SaveAccount(name, p.Text);
        } else if (!Check(name, p.Text)) { MessageBox.Show("Kullanıcı adı veya şifre yanlış.", "Ata Asistan"); return; }
        Set("kullanici", name); Set("giris", "1"); f.DialogResult = DialogResult.OK;
      };
      DialogResult d = f.ShowDialog();
      return d == DialogResult.Retry ? Login() : d == DialogResult.OK;
    }
  }
  void AccountPage(Panel p) {
    Put<Label>(p, "Kullanıcı: " + Get("kullanici", ""), 14, 4, 400, 24);
    TextBox o = Secret(p, "Mevcut şifre", 14, 40, true), n = Secret(p, "Yeni şifre", 14, 100, true), n2 = Secret(p, "Yeni şifre tekrar", 14, 160, true);
    Button_(p, "Şifreyi değiştir", 10, () => {
      if (!Check(Get("kullanici", ""), o.Text)) Say("Mevcut şifre yanlış.");
      else if (n.Text.Length < 4 || n.Text != n2.Text) Say("Yeni şifreler aynı ve en az 4 karakter olmalı.");
      else { SaveAccount(Get("kullanici", ""), n.Text); o.Clear(); n.Clear(); n2.Clear(); Say("Şifren değiştirildi."); }
    }).SetBounds(14, 228, 180, 38);
    Button_(p, "Çıkış yap", 200, () => { Set("giris", "0"); mutex.Dispose(); Process.Start(Application.ExecutablePath); Quit(); }).SetBounds(204, 228, 120, 38);
  }
  void MessagePage(Panel p) {
    List<string[]> all = LoadMsgs(), shown = new List<string[]>();
    string[] cur = null;
    TextBox q = new TextBox(); Ui.Placeholder(q, "Mesaj veya kısayol ara...");
    Ui.Frame(p, q, 14, 4, 176, 28, 6);
    Label countLbl = Put<Label>(p, "", 14, 34, 176, 16); countLbl.ForeColor = Ui.Mist; countLbl.Font = new Font("Segoe UI", 8.5f);
    ListBox list = new ListBox { IntegralHeight = false };
    Panel listBox = Ui.Frame(p, list, 14, 52, 176, 276, 4);
    Label emptyLbl = Put<Label>(listBox, "", 8, 90, 160, 80); emptyLbl.ForeColor = Ui.Mist; emptyLbl.BackColor = Ui.Field;
    emptyLbl.TextAlign = ContentAlignment.MiddleCenter; emptyLbl.Font = new Font("Segoe UI", 9);

    Caption(p, "Ad", 0); TextBox name = new TextBox(); Ui.Placeholder(name, "Örn: Karşılama mesajı");
    Ui.Frame(p, name, 204, 20, 396, 28, 6);
    Caption(p, "Kategori", 52); ComboBox cat = Put<ComboBox>(p, "", 204, 72, 396, 28);
    Caption(p, "Mesaj", 108); TextBox text = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 0 };
    Ui.Frame(p, text, 204, 128, 396, 170, 8);
    Label textHint = Put<Label>(text, "Hazır metni yazın... ({imlec}, {selam}, {tarih})", 2, 2, 360, 22);
    textHint.ForeColor = Ui.Mist; textHint.BackColor = Ui.Field; textHint.Click += delegate { text.Focus(); };
    text.TextChanged += delegate { textHint.Visible = text.Text == ""; };

    Caption(p, "Kısayollar (aText: yazınca anında açılır, virgülle ayır)", 308);
    TextBox keys = new TextBox(); Ui.Placeholder(keys, "Örn: çekimişlemde, slm");
    Ui.Frame(p, keys, 204, 328, 396, 28, 6);

    Action<string[]> show = m => {
      cur = m;
      cat.Items.Clear(); cat.Items.Add(Mine);
      foreach (string[] x in all) if (!cat.Items.Contains(x[1])) cat.Items.Add(x[1]);
      name.Text = m == null ? "" : m[0]; cat.Text = m == null ? Mine : m[1];
      text.Text = m == null ? "" : m[2]; keys.Text = m == null ? "" : m[3];
    };
    Action fill = () => {
      list.Items.Clear(); shown.Clear();
      foreach (string[] m in all) if (string.Join(" ", m).ToLower(tr).Contains(q.Text.ToLower(tr))) { shown.Add(m); list.Items.Add(m[0] + "  (" + m[1] + ")"); }
      countLbl.Text = shown.Count + " mesaj";
      emptyLbl.Visible = shown.Count == 0;
      emptyLbl.Text = all.Count == 0 ? "Henüz hazır mesaj yok.\n'Yeni mesaj' ile ekleyebilirsin." : "Eşleşen mesaj bulunamadı.";
      if (emptyLbl.Visible) emptyLbl.BringToFront();
    };
    q.TextChanged += delegate { fill(); };
    list.SelectedIndexChanged += delegate { if (list.SelectedIndex >= 0) show(shown[list.SelectedIndex]); };
    Button_(p, "Yeni mesaj", 10, () => { list.ClearSelected(); show(null); name.Focus(); }).SetBounds(14, 336, 176, 32);
    Button_(p, "Excel'den al", 14, () => {
      using (OpenFileDialog d = new OpenFileDialog { Filter = "Excel (*.xls;*.xml)|*.xls;*.xml" }) {
        if (d.ShowDialog(this) != DialogResult.OK) return;
        List<string[]> next = new List<string[]>(all);
        int n = Import(d.FileName, next);
        all.Clear(); all.AddRange(next); SaveMsgs(all); show(null); fill(); Say(n + " mesaj alındı.");
      }
    }).SetBounds(14, 374, 86, 32);
    Button_(p, "Aktar", 104, () => {
      using (SaveFileDialog d = new SaveFileDialog { Filter = "Excel (*.xls)|*.xls", FileName = "hazir-mesajlar.xls" }) {
        if (d.ShowDialog(this) != DialogResult.OK) return;
        Export(d.FileName, all); Say("Dışa aktarıldı.");
      }
    }).SetBounds(104, 374, 86, 32);
    Button_(p, "Kaydet", 10, () => {
      if (name.Text.Trim() == "" || text.Text.Trim() == "") { Say("Ad ve mesaj boş olamaz."); return; }
      string[] m = { name.Text.Trim(), cat.Text.Trim() == "" ? Mine : cat.Text.Trim(), text.Text.Trim(), keys.Text.Replace(">", "").Replace("#", "").Trim() };
      int i = all.IndexOf(cur); if (i >= 0) all[i] = m; else all.Add(m);
      cur = m; SaveMsgs(all); fill();
      int si = shown.IndexOf(cur); if (si >= 0) list.SelectedIndex = si;
      Say("Kaydedildi.");
    }).SetBounds(204, 374, 160, 32);
    Flat del = Button_(p, "Sil", 370, () => { if (cur != null) { all.Remove(cur); SaveMsgs(all); show(null); fill(); } });
    del.Danger = true; del.SetBounds(372, 374, 108, 32);
    Button_(p, "Kopyala", 488, () => CopyText(text.Text)).SetBounds(488, 374, 112, 32);
    show(null); fill();
  }

  void WordPage(Panel p) {
    string wordFile = Path.Combine(dir, "kelimeler.txt");
    List<string[]> items = new List<string[]>();
    List<string[]> shown = new List<string[]>();
    string[] cur = null;
    if (File.Exists(wordFile)) {
      foreach (string rawLine in File.ReadAllLines(wordFile, Encoding.UTF8)) {
        string[] kv = rawLine.Trim().Split(new char[] {'='}, 2);
        if (kv.Length == 2 && kv[0].Trim() != "" && kv[1].Trim() != "") items.Add(new string[] { kv[0].Trim(), kv[1].Trim() });
      }
    }
    Action save = () => {
      List<string> lines = new List<string>();
      foreach (string[] kv in items) lines.Add(kv[0] + "=" + kv[1]);
      File.WriteAllLines(wordFile, lines.ToArray(), Encoding.UTF8);
      ReloadWords();
    };
    TextBox q = new TextBox(); Ui.Placeholder(q, "Kelime ara...");
    Ui.Frame(p, q, 14, 4, 240, 28, 6);
    Label countLbl = Put<Label>(p, "", 14, 34, 240, 16); countLbl.ForeColor = Ui.Mist; countLbl.Font = Ui.F(8.5f, FontStyle.Regular);
    ListBox list = new ListBox { IntegralHeight = false };
    Panel listBox = Ui.Frame(p, list, 14, 52, 240, 314, 4);
    Label emptyLbl = Put<Label>(listBox, "", 10, 110, 220, 70); emptyLbl.ForeColor = Ui.Mist; emptyLbl.BackColor = Ui.Field;
    emptyLbl.TextAlign = ContentAlignment.MiddleCenter; emptyLbl.Font = Ui.F(9, FontStyle.Regular);

    Label l1 = Put<Label>(p, "Yanlış yazım", 272, 20, 340, 18); l1.ForeColor = Ui.Mist;
    TextBox wrong = new TextBox(); Ui.Placeholder(wrong, "Örn: herkez, yalnış");
    Ui.Frame(p, wrong, 272, 42, 340, 30, 6);

    Label l2 = Put<Label>(p, "Doğru yazım", 272, 90, 340, 18); l2.ForeColor = Ui.Mist;
    TextBox right = new TextBox(); Ui.Placeholder(right, "Örn: herkes, yanlış");
    Ui.Frame(p, right, 272, 112, 340, 30, 6);

    Label info = Put<Label>(p, "Buraya eklediğin kelimeler yazarken anında düzeltilir.", 272, 156, 340, 36);
    info.ForeColor = Ui.Mist; info.Font = Ui.F(9, FontStyle.Regular);

    Action<string[]> show = kv => {
      cur = kv;
      wrong.Text = kv == null ? "" : kv[0];
      right.Text = kv == null ? "" : kv[1];
    };
    Action fill = () => {
      list.Items.Clear(); shown.Clear();
      string term = q.Text.ToLower(tr);
      foreach (string[] kv in items) {
        if (kv[0].ToLower(tr).Contains(term) || kv[1].ToLower(tr).Contains(term)) {
          shown.Add(kv);
          list.Items.Add(kv[0] + "  →  " + kv[1]);
        }
      }
      countLbl.Text = shown.Count + " kelime";
      emptyLbl.Visible = shown.Count == 0;
      emptyLbl.Text = items.Count == 0 ? "Henüz özel kelime yok.\nSağdan ekleyebilirsin." : "Eşleşen kelime bulunamadı.";
      if (emptyLbl.Visible) emptyLbl.BringToFront();
    };
    q.TextChanged += delegate { fill(); };
    list.SelectedIndexChanged += delegate { if (list.SelectedIndex >= 0) show(shown[list.SelectedIndex]); };
    Button_(p, "Yeni", 14, () => { list.ClearSelected(); show(null); wrong.Focus(); }).SetBounds(14, 374, 240, 34);
    Button_(p, "Ekle / Güncelle", 10, () => {
      string w = wrong.Text.Trim(), r = right.Text.Trim();
      if (w == "" || r == "") { Say("Yanlış ve doğru kelimeyi yazın."); return; }
      string[] kv = { w, r };
      int idx = items.IndexOf(cur);
      if (idx >= 0) items[idx] = kv;
      else {
        int dup = items.FindIndex(x => x[0].ToLower(tr) == w.ToLower(tr));
        if (dup >= 0) items[dup] = kv; else items.Add(kv);
      }
      cur = kv; save(); fill();
      int si = shown.IndexOf(cur); if (si >= 0) list.SelectedIndex = si;
      Say("Kaydedildi.");
    }).SetBounds(272, 204, 172, 36);
    Flat del = Button_(p, "Sil", 456, () => {
      if (cur == null) return;
      items.Remove(cur); save(); show(null); fill(); Say("Silindi.");
    });
    del.Danger = true; del.SetBounds(456, 204, 156, 36);
    show(null); fill();
  }

  App() {
    Text = "Ata Asistan " + Version; ClientSize = new Size(780, 550); Icon = MakeIcon(Color.RoyalBlue); Font = Ui.F(10, FontStyle.Regular);
    StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; BackColor = Ui.Paper; ForeColor = Ui.Ink;
    Panel host = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Paper }, side = new Panel { Dock = DockStyle.Left, Width = 112, BackColor = Ui.Side };
    Label title = new Label { Dock = DockStyle.Top, Height = 90, Padding = new Padding(14, 8, 0, 0), Font = Ui.F(21, FontStyle.Bold) };
    Controls.Add(host); Controls.Add(title); Controls.Add(side);
    string[] names = { "Ana sayfa", "Hazır mesajlar", "Kısaltmalarım", "Kendi kelimelerim", "Hesabım", "Ayarlar", "Yenilikler" };
    string[] shorts = { "Ana sayfa", "Hazır\nmesajlar", "Kısaltma", "Kelimeler", "Hesabım", "Ayarlar", "" };
    Panel[] pages = new Panel[names.Length]; Tile[] nav = new Tile[names.Length];
    title.Paint += (s, e) => {
      if (pages[0] != null && pages[0].Visible) TextRenderer.DrawText(e.Graphics, "Bugün " + Today() + " düzeltme yaptın", Font, new Point(16, 58), Ui.Mist);
    };
    side.Paint += (s, e) => Ui.Logo(e.Graphics, 22, 10, 68, false);
    Action<int> go = n => {
      for (int i = 0; i < pages.Length; i++) { pages[i].Visible = i == n; nav[i].Selected = i == n; nav[i].Invalidate(); }
      title.Text = n == 0 ? Greeting() + ", " + Get("kullanici", "") : names[n]; newsButton.Visible = n == 0; title.Invalidate();
    };
    for (int i = 0; i < names.Length; i++) {
      int n = i;
      pages[i] = new Panel { Dock = DockStyle.Fill }; host.Controls.Add(pages[i]);
      nav[i] = Put<Tile>(side, shorts[i], 6, 94 + i * 62, 100, 54); nav[i].Visible = shorts[i] != ""; nav[i].AccessibleName = names[i];
      nav[i].Click += delegate { go(n); };
    }
    newsButton = Put<Flat>(title, "Yenilikler", 520, 14, 130, 34); newsButton.Click += delegate { go(6); };
    go(Get("gorulen", "") == Version ? 0 : 6);
    VisibleChanged += delegate { title.Invalidate(); };
    Panel p1 = pages[0], p2 = pages[1], p5 = pages[2], p3 = pages[3], p4 = pages[5];
    AccountPage(pages[4]);
    TextBox news = Put<TextBox>(pages[6], "", 14, 4, 636, 430); news.Multiline = true; news.ReadOnly = true; news.Height = 430;
    news.Text = News.Replace("\n", "\r\n"); news.Select(0, 0);

    Panel card = Put<Panel>(p1, "", 14, 0, 396, 434); card.BackColor = Ui.Card; card.Tag = "card"; Ui.Shape(card, 16);
    Panel field = Put<Panel>(card, "", 16, 16, 364, 336); field.BackColor = Ui.Field; field.Tag = "field"; Ui.Shape(field, 12);
    input = Put<TextBox>(field, "", 14, 14, 336, 260); input.Multiline = true; input.Height = 260; input.MaxLength = 0;
    Label hint = Put<Label>(field, "Metnini yaz veya yapıştır", 16, 14, 260, 24); hint.ForeColor = Ui.Mist; hint.BackColor = Ui.Field; hint.BringToFront();
    hint.Click += delegate { input.Focus(); };
    input.TextChanged += delegate { hint.Visible = input.Text == ""; };
    Mic mic = Put<Mic>(field, "", 308, 282, 44, 44); mic.AccessibleName = "Sesle yaz";
    mic.Click += delegate { Dictate(); };
    Button_(card, "Düzelt", 10, () => input.Text = Fix(input.Text)).SetBounds(16, 368, 248, 48);
    Button_(card, "Kopyala", 128, () => CopyText(input.Text)).SetBounds(274, 368, 106, 48);
    string[] notes = { "Sık kullandıkların", ">selam, >bekle", "Sözlüğünü büyüt" };
    for (int i = 1; i <= 3; i++) {
      int n = i;
      Tile t = Put<Tile>(p1, names[i], 428, (i - 1) * 144, 224, 130); t.Wide = true; t.Divider = i < 3; t.Note = notes[i - 1];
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

    MessagePage(p2);
    WordPage(p3);

    p4.AutoScroll = true;
    List<Label> heads = new List<Label>();
    Action<string, int> head = (t, y) => { Label h2 = Put<Label>(p4, t, 16, y, 300, 26); h2.Font = Ui.F(12, FontStyle.Bold); h2.ForeColor = Ui.Mint; heads.Add(h2); };
    head("Yazım", 4); head("Kısayollar", 184); head("Genel", 300);
    live = Option(p4, "Yazarken anlık düzeltme", "anlik", 32);
    caps = Option(p4, "Cümle başı büyük harf", "buyuk", 60);
    punct = Option(p4, "Enter'da cümle sonu noktalaması", "nokta", 88);
    Option(p4, "Geri alma (hemen Backspace)", "geri", 116);
    Put<Label>(p4, "Kapalı kalacak programlar:", 16, 148, 176, 24);
    TextBox ex = new TextBox { Text = Get("haric", DefaultExcluded) };
    Ui.Frame(p4, ex, 196, 144, 280, 28, 6);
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
    Option(p4, "Yazarken ön izleme", "onizle", 446);
    Option(p4, "Ortak kelime ve kısaltmaları al (açılışta)", "ortak", 412).CheckedChanged += delegate { ReloadWords(); LoadCuts(); SyncShared(); };
    Put<Label>(p4, "Renk teması:", 16, 478, 140, 24);
    ComboBox themeBox = Put<ComboBox>(p4, "", 196, 475, 180, 28); themeBox.DropDownStyle = ComboBoxStyle.DropDownList;
    string[] themeKeys = { "okyanus", "mor", "zumrut", "gunduz" };
    themeBox.Items.AddRange(new object[] { "Okyanus (Varsayılan)", "Mor Gece", "Zümrüt", "Gündüz (Açık)" });
    int ti = Array.IndexOf(themeKeys, Get("tema", "okyanus"));
    themeBox.SelectedIndex = ti >= 0 ? ti : 0;
    themeBox.SelectedIndexChanged += delegate {
      string tk = themeKeys[themeBox.SelectedIndex];
      Set("tema", tk); Ui.ApplyTheme(tk);
      BackColor = Ui.Paper; ForeColor = Ui.Ink; host.BackColor = Ui.Paper; side.BackColor = Ui.Side;
      hint.ForeColor = Ui.Mist; hint.BackColor = Ui.Field;
      foreach (Label h2 in heads) h2.ForeColor = Ui.Mint;
      Ui.Dark(host); Refresh();
    };
    Put<Flat>(p4, "Güncellemeleri denetle", 16, 516, 220, 34).Click += delegate { CheckUpdate(true); };
    Option(p4, "Tıklayınca ilk harfi büyüt (şifreye dikkat)", "tikbuyuk", 630);
    Label stats = Put<Label>(p4, "", 16, 558, 460, 66);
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
    FormClosing += (s, e) => { SaveCfg(); if (!quitting && e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } };
    toastTimer.Interval = 2500; toastTimer.Tick += delegate { toastTimer.Stop(); if (toast != null) toast.Hide(); };

    IntPtr h = Handle;
    if (!RegisterHotKey(h, 1, 0x4000, 0x2D)) MessageBox.Show("Insert tuşu başka bir program tarafından kullanılıyor.", "Ata Asistan");
    RegisterHotKey(h, 2, 0x4006, 0x20); RegisterHotKey(h, 3, 0x4006, 0x2D);
    UpdateIcon();
    keyHook = OnKey; mouseHook = OnMouse;
    IntPtr mod = GetModuleHandle(null);
    if ((keyId = SetWindowsHookEx(13, keyHook, mod, 0)) == IntPtr.Zero) MessageBox.Show("Anlık düzeltme başlatılamadı.", "Ata Asistan");
    mouseId = SetWindowsHookEx(14, mouseHook, mod, 0);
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
  [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
  IntPtr keyId, mouseId;
  void Quit() { UnhookWindowsHookEx(keyId); UnhookWindowsHookEx(mouseId); SaveCfg(); quitting = true; tray.Visible = false; Application.Exit(); }

  static void Balloon(Graphics g, float s, bool off) {
    g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
    Color ring = off ? Color.Silver : Color.FromArgb(250, 204, 21), dark = off ? Color.DimGray : Color.FromArgb(11, 17, 32);
    using (Brush r = new SolidBrush(ring)) using (Brush d = new SolidBrush(dark)) {
      g.FillPolygon(r, new PointF[] { new PointF(s*.14f, s*.66f), new PointF(s*.08f, s*.99f), new PointF(s*.46f, s*.84f) });
      g.FillEllipse(r, 0, s*.02f, s - 1, s*.88f);
      g.FillEllipse(d, s*.05f, s*.07f, s*.90f, s*.78f);
      StringFormat c = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center };
      using (Font big = new Font("Segoe UI", s*.33f, FontStyle.Bold, GraphicsUnit.Pixel)) g.DrawString("ATA", big, Brushes.White, new RectangleF(0, s*.18f, s, s*.45f), c);
      using (Font small = new Font("Segoe UI", s*.16f, FontStyle.Bold, GraphicsUnit.Pixel)) g.DrawString("asistan", small, r, new RectangleF(0, s*.57f, s, s*.25f), c);
    }
  }
  void Shortcut() {
    string ico = Path.Combine(dir, "ata5.ico");
    MemoryStream ms = new MemoryStream();
    using (Bitmap big = new Bitmap(256, 256)) { using (Graphics g = Graphics.FromImage(big)) Balloon(g, 256, false); big.Save(ms, System.Drawing.Imaging.ImageFormat.Png); }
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
          SaveCfg();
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

  class SplashForm : Form {
    public SplashForm() {
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
  }
  static void Splash() {
    using (SplashForm f = new SplashForm { FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.CenterScreen, Size = new Size(640, 360), TopMost = true, Opacity = 0, ShowInTaskbar = false })
    using (Bitmap bgCache = new Bitmap(640, 360))
    using (System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 16 }) {
      Ui.Shape(f, 20);
      using (Graphics g = Graphics.FromImage(bgCache)) {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        using (Brush bg = new SolidBrush(Ui.Navy)) g.FillRectangle(bg, 0, 0, 640, 360);
        StringFormat c = new StringFormat { Alignment = StringAlignment.Center };
        Ui.Logo(g, 260, 44, 120, false);
        using (Font mid = new Font("Segoe UI Semibold", 26)) g.DrawString("Ata Asistan", mid, Brushes.White, new RectangleF(0, 180, 640, 55), c);
        using (GraphicsPath track = Ui.Round(new RectangleF(170, 252, 300, 7), 3.5f))
        using (Brush tb = new SolidBrush(Color.FromArgb(40, 56, 94))) g.FillPath(tb, track);
        using (Font small = new Font("Segoe UI", 11)) using (Brush mb = new SolidBrush(Color.FromArgb(180, 195, 225)))
          g.DrawString("Designed by atakajmer, sürüm " + Version, small, mb, new RectangleF(0, 310, 640, 30), c);
      }
      Stopwatch sw = Stopwatch.StartNew();
      float progress = 0f;
      f.Paint += (s, e) => {
        e.Graphics.DrawImageUnscaled(bgCache, 0, 0);
        float w = Math.Max(0f, Math.Min(300f, 300f * progress));
        if (w > 2f) {
          e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
          using (GraphicsPath bar = Ui.Round(new RectangleF(170, 252, w, 7), 3.5f))
          using (LinearGradientBrush lb = new LinearGradientBrush(new RectangleF(170, 252, 300, 7), Ui.Mint, Ui.Cobalt, 0f))
            e.Graphics.FillPath(lb, bar);
        }
      };
      t.Tick += delegate {
        double ms = sw.Elapsed.TotalMilliseconds;
        double u = Math.Min(1.0, ms / 1200.0);
        progress = (float)(1.0 - Math.Pow(1.0 - u, 3.0));
        if (f.Opacity < 1.0) f.Opacity = Math.Min(1.0, ms / 220.0);
        f.Invalidate();
        if (u >= 1.0 && ms >= 1300.0) { t.Stop(); f.Close(); }
      };
      t.Start();
      Application.Run(f);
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
      Ui.ApplyTheme(Get("tema", "okyanus"));
      ReloadWords();
      if (On("acilis")) Splash();
      if (!Login()) return;
      App app = new App();
      if (Get("kisayol", "") != "5") try { app.Shortcut(); Set("kisayol", "5"); } catch { }
      app.Say("Hazır. Düzeltmek için Insert tuşuna basın.");
      app.SyncShared();
      if (Get("gorulen", "") != Version) { app.Show(); app.Activate(); Set("gorulen", Version); }
      app.CheckUpdate(false);
      Application.Run();
    } catch (Exception ex) { MessageBox.Show("Başlatma hatası: " + ex.Message, "Ata Asistan"); }
  }
}
