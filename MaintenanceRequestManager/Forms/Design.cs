using System.Drawing.Drawing2D;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
internal static class Design {
 internal static Color Bg=>SettingsService.IsDark?Color.FromArgb(15,23,35):Color.FromArgb(244,247,251);
 internal static Color Surface=>SettingsService.IsDark?Color.FromArgb(24,35,49):Color.White;
 internal static Color Ink=>SettingsService.IsDark?Color.FromArgb(233,240,247):Color.FromArgb(24,45,66);
 internal static Color Muted=>SettingsService.IsDark?Color.FromArgb(153,173,193):Color.FromArgb(106,125,144);
 internal static Color Border=>SettingsService.IsDark?Color.FromArgb(43,60,79):Color.FromArgb(226,233,241);
 internal static Color Teal=>Color.FromArgb(23,138,135);
 internal static Color Navy=>Color.FromArgb(17,43,64);
 internal static GraphicsPath Round(Rectangle r,int radius=12){var p=new GraphicsPath();int d=Math.Max(2,Math.Min(radius*2,Math.Min(r.Width,r.Height)));p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}
 internal static void Icon(Graphics g,string kind,Rectangle box,Color color){
  var state=g.Save();g.TranslateTransform(box.X,box.Y);g.ScaleTransform(box.Width/24f,box.Height/24f);g.SmoothingMode=SmoothingMode.AntiAlias;using var p=new Pen(color,1.7f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
  switch(kind){
   case "home":foreach(var r in new[]{new Rectangle(3,3,7,7),new Rectangle(14,3,7,7),new Rectangle(3,14,7,7),new Rectangle(14,14,7,7)})g.DrawRectangle(p,r);break;
   case "users":g.DrawEllipse(p,6,3,7,7);g.DrawArc(p,2,12,16,12,180,180);g.DrawArc(p,14,4,7,7,270,180);g.DrawArc(p,14,12,8,12,270,90);break;
   case "plus":g.DrawLine(p,12,4,12,20);g.DrawLine(p,4,12,20,12);break;
   case "report":g.DrawRectangle(p,3,3,18,18);g.DrawLine(p,7,16,7,12);g.DrawLine(p,12,16,12,7);g.DrawLine(p,17,16,17,10);break;
   case "clock":g.DrawEllipse(p,3,3,18,18);g.DrawLines(p,new[]{new Point(12,7),new Point(12,12),new Point(16,14)});break;
   case "check":g.DrawEllipse(p,3,3,18,18);g.DrawLines(p,new[]{new Point(7,12),new Point(11,16),new Point(18,8)});break;
   case "alert":g.DrawPolygon(p,new[]{new Point(12,3),new Point(22,21),new Point(2,21)});g.DrawLine(p,12,9,12,14);g.DrawEllipse(p,11,17,1,1);break;
   case "key":g.DrawEllipse(p,3,3,9,9);g.DrawLine(p,10,11,20,21);g.DrawLine(p,16,17,20,13);g.DrawLine(p,19,20,22,17);break;
   case "logout":g.DrawLines(p,new[]{new Point(10,3),new Point(4,3),new Point(4,21),new Point(10,21)});g.DrawLine(p,10,12,21,12);g.DrawLines(p,new[]{new Point(17,8),new Point(21,12),new Point(17,16)});break;
   case "backup":g.DrawRectangle(p,3,4,18,16);g.DrawLine(p,3,15,21,15);g.DrawEllipse(p,16,17,1,1);g.DrawLines(p,new[]{new Point(8,10),new Point(12,6),new Point(16,10)});g.DrawLine(p,12,6,12,13);break;
   case "search":g.DrawEllipse(p,3,3,12,12);g.DrawLine(p,14,14,21,21);break;
   case "refresh":g.DrawArc(p,4,4,16,16,35,290);g.DrawLines(p,new[]{new Point(20,3),new Point(20,9),new Point(14,9)});break;
   case "edit":g.DrawPolygon(p,new[]{new Point(4,15),new Point(15,4),new Point(20,9),new Point(9,20),new Point(3,21)});break;
   case "archive":g.DrawRectangle(p,3,4,18,5);g.DrawRectangle(p,5,9,14,12);g.DrawLine(p,10,13,14,13);break;
   case "export":g.DrawLines(p,new[]{new Point(4,13),new Point(4,21),new Point(20,21),new Point(20,13)});g.DrawLine(p,12,3,12,15);g.DrawLines(p,new[]{new Point(7,10),new Point(12,15),new Point(17,10)});break;
   case "language":g.DrawEllipse(p,3,3,18,18);g.DrawEllipse(p,8,3,8,18);g.DrawLine(p,3,12,21,12);break;
   case "settings":var teeth=Enumerable.Range(0,32).Select(i=>{double angle=i*Math.PI/16;double radius=i%4 is 0 or 3?10:8;return new PointF(12+(float)(Math.Cos(angle)*radius),12+(float)(Math.Sin(angle)*radius));}).ToArray();g.DrawPolygon(p,teeth);g.DrawEllipse(p,8,8,8,8);break;
   case "sun":g.DrawEllipse(p,8,8,8,8);for(int i=0;i<8;i++){double a=i*Math.PI/4;g.DrawLine(p,12+(float)Math.Cos(a)*8,12+(float)Math.Sin(a)*8,12+(float)Math.Cos(a)*10,12+(float)Math.Sin(a)*10);}break;
   default:g.DrawRectangle(p,5,4,14,18);g.DrawRectangle(p,9,2,6,4);g.DrawLine(p,9,11,15,11);g.DrawLine(p,9,16,15,16);break;
  }g.Restore(state);
 }
 internal static TamamButton Action(string en,string ar,string icon,Action click,string kind="secondary"){var b=new TamamButton{Text=Ui.T(en,ar),IconName=icon,Kind=kind,Size=new Size(145,38),Margin=new Padding(4),AutoSize=true};b.FitText();b.Click+=(_,_)=>Ui.Run(click);return b;}
 internal static void Apply(Form f){f.BackColor=Bg;foreach(var c in Walk(f)){
  if(c is Button b && b is not TamamButton){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=b.Tag?.ToString()=="danger"?Color.FromArgb(174,62,73):b.Tag?.ToString()=="primary"?Teal:Surface;b.ForeColor=b.Tag?.ToString() is "danger" or "primary"?Color.White:Ink;b.Padding=new Padding(12,3,12,3);}
  if(c is TamamButton custom)custom.FitText();
  if(c is TextBox t){t.BackColor=Surface;t.ForeColor=Ink;}
  if(c is Label l&&l is not StatCard){l.ForeColor=l.Tag?.ToString()=="muted"?Muted:Ink;l.BackColor=Color.Transparent;}
  if(c is ComboBox cb){cb.BackColor=Surface;cb.ForeColor=Ink;cb.FlatStyle=FlatStyle.Flat;cb.DropDownWidth=Math.Max(cb.Width,cb.Items.Cast<object>().Select(x=>TextRenderer.MeasureText(x.ToString(),cb.Font).Width+40).DefaultIfEmpty(150).Max());}
  if(c is DataGridView g){g.BackgroundColor=Surface;g.BorderStyle=BorderStyle.None;g.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;g.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None;g.GridColor=Border;g.DefaultCellStyle.BackColor=Surface;g.DefaultCellStyle.ForeColor=Ink;g.DefaultCellStyle.SelectionBackColor=SettingsService.IsDark?Color.FromArgb(28,65,75):Color.FromArgb(224,244,242);g.DefaultCellStyle.SelectionForeColor=Ink;g.DefaultCellStyle.Padding=new Padding(10,0,8,0);g.AlternatingRowsDefaultCellStyle.BackColor=Surface;g.ColumnHeadersDefaultCellStyle.BackColor=SettingsService.IsDark?Color.FromArgb(28,42,57):Color.FromArgb(247,249,252);g.ColumnHeadersDefaultCellStyle.ForeColor=Muted;g.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",9,FontStyle.Bold);g.ColumnHeadersDefaultCellStyle.Padding=new Padding(10,0,8,0);g.ColumnHeadersHeight=(int)(44*g.DeviceDpi/96f);g.RowTemplate.Height=(int)(44*g.DeviceDpi/96f);g.EnableHeadersVisualStyles=false;}
 }f.Invalidate(true);}
 private static IEnumerable<Control> Walk(Control p){foreach(Control c in p.Controls){yield return c;foreach(var d in Walk(c))yield return d;}}
}
public class SurfacePanel:Panel {
 public bool Sidebar {get;set;}
 public SurfacePanel(){DoubleBuffered=true;Padding=new Padding(16);}
 protected override void OnPaintBackground(PaintEventArgs e){e.Graphics.Clear(Sidebar?Design.Navy:Design.Bg);if(!Sidebar){using var path=Design.Round(new Rectangle(0,0,Width-1,Height-1));using var b=new SolidBrush(Design.Surface);using var p=new Pen(Design.Border);e.Graphics.FillPath(b,path);e.Graphics.DrawPath(p,path);}}
}
public class TamamButton:Button {
 public string IconName{get;set;}="requests";public string Kind{get;set;}="secondary";public bool Active{get;set;}
 private bool hover;public TamamButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;AutoSize=true;AutoSizeMode=AutoSizeMode.GrowAndShrink;Font=new Font("Segoe UI",9.5f);SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);}
 private int ScalePixels(int value)=>(int)Math.Ceiling(value*DeviceDpi/96f);
 private int RequiredWidth(){
  const TextFormatFlags flags=TextFormatFlags.NoPadding|TextFormatFlags.SingleLine;
  int textWidth;
  if(IsHandleCreated){using var graphics=CreateGraphics();textWidth=TextRenderer.MeasureText(graphics,Text,Font,Size.Empty,flags).Width;}
  else textWidth=TextRenderer.MeasureText(Text,Font,Size.Empty,flags).Width;
  return Math.Max(ScalePixels(100),textWidth+ScalePixels(76));
 }
 public override Size GetPreferredSize(Size proposedSize)=>new(Math.Max(RequiredWidth(),Kind=="nav"?ScalePixels(192):0),Math.Max(ScalePixels(40),Font.Height+ScalePixels(18)));
 public void FitText(){var preferred=GetPreferredSize(Size.Empty);MinimumSize=preferred;Size=new Size(Math.Max(Width,preferred.Width),Math.Max(Height,preferred.Height));}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);FitText();}
 protected override void OnFontChanged(EventArgs e){base.OnFontChanged(e);if(IsHandleCreated)FitText();}
 protected override void OnDpiChangedAfterParent(EventArgs e){base.OnDpiChangedAfterParent(e);FitText();}
 protected override void OnTextChanged(EventArgs e){base.OnTextChanged(e);if(IsHandleCreated)FitText();}
 internal bool HasRoomForText(){using var graphics=CreateGraphics();int available=ClientSize.Width-ScalePixels(58);return TextRenderer.MeasureText(graphics,Text,Font,Size.Empty,TextFormatFlags.NoPadding|TextFormatFlags.SingleLine).Width<=available;}
 protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;bool nav=Kind=="nav";Color bg=nav?(Active?Color.FromArgb(26,78,91):hover?Color.FromArgb(26,59,80):Design.Navy):Kind=="primary"?Design.Teal:Kind=="danger"?(SettingsService.IsDark?Color.FromArgb(66,36,46):Color.FromArgb(254,237,238)):hover?(SettingsService.IsDark?Color.FromArgb(37,55,72):Color.FromArgb(233,240,247)):Design.Surface;Color ink=nav?(Active||hover?Color.White:Color.FromArgb(173,195,211)):Kind=="primary"?Color.White:Kind=="danger"?Color.FromArgb(208,80,92):Design.Ink;
  g.Clear(nav?Design.Navy:Parent?.BackColor??Design.Bg);using var shape=Design.Round(new Rectangle(0,0,Width-1,Height-1),8);using var b=new SolidBrush(bg);g.FillPath(b,shape);if(!nav&&Kind=="secondary"){using var p=new Pen(Design.Border);g.DrawPath(p,shape);}if(Active&&nav){using var p=new Pen(Design.Teal,3);g.DrawLine(p,3,11,3,Height-11);}bool rtl=RightToLeft==RightToLeft.Yes;int S(int v)=>(int)Math.Ceiling(v*DeviceDpi/96f);int sz=S(19);Design.Icon(g,IconName,new Rectangle(rtl?Width-sz-S(14):S(14),(Height-sz)/2,sz,sz),ink);var rect=new Rectangle(rtl?S(14):sz+S(25),0,Math.Max(1,Width-sz-S(39)),Height);TextRenderer.DrawText(g,Text,Font,rect,ink,TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|(rtl?TextFormatFlags.Right|TextFormatFlags.RightToLeft:TextFormatFlags.Left));}
}
public class StatCard:Label {
 public string IconName{get;set;}="requests";public Color Accent{get;set;}=Design.Teal;
 public StatCard(){AutoSize=false;DoubleBuffered=true;Margin=new Padding(0,0,12,0);}
 protected override void OnTextChanged(EventArgs e){base.OnTextChanged(e);Invalidate();}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;float scale=DeviceDpi/96f;int S(int v)=>(int)(v*scale);g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Design.Bg);using var path=Design.Round(new Rectangle(0,0,Width-1,Height-1));using var bg=new SolidBrush(Design.Surface);using var border=new Pen(Design.Border);g.FillPath(bg,path);g.DrawPath(border,path);var parts=Text.Split('\n');using var small=new Font("Segoe UI",9.5f);using var big=new Font("Segoe UI",23,FontStyle.Bold);bool rtl=RightToLeft==RightToLeft.Yes;var flags=TextFormatFlags.EndEllipsis|(rtl?TextFormatFlags.Right|TextFormatFlags.RightToLeft:TextFormatFlags.Left);var title=new Rectangle(rtl?S(54):S(18),S(14),Math.Max(20,Width-S(72)),S(25));var value=new Rectangle(S(16),S(40),Width-S(32),S(48));TextRenderer.DrawText(g,parts[0],small,title,Design.Muted,flags);TextRenderer.DrawText(g,parts.Length>1?parts[1]:"0",big,value,Design.Ink,flags);Design.Icon(g,IconName,new Rectangle(rtl?S(16):Width-S(45),S(17),S(23),S(23)),Accent);}
}

public class BrandPictureBox : PictureBox {
 public BrandPictureBox(){using var stream=typeof(BrandPictureBox).Assembly.GetManifestResourceStream("MaintenanceRequestManager.Assets.tamam.png");if(stream is not null){using var original=System.Drawing.Image.FromStream(stream);Image=new Bitmap(original);}}
 protected override void Dispose(bool disposing){if(disposing){var old=Image;Image=null;old?.Dispose();}base.Dispose(disposing);}
}

// The same globe is used for login switching and language choices in settings.
public class LanguageComboBox : ComboBox {
 public LanguageComboBox(){DrawMode=DrawMode.OwnerDrawFixed;DropDownStyle=ComboBoxStyle.DropDownList;ItemHeight=26;}
 protected override void OnDpiChangedAfterParent(EventArgs e){base.OnDpiChangedAfterParent(e);ItemHeight=(int)Math.Ceiling(26*DeviceDpi/96f);}
 protected override void OnDrawItem(DrawItemEventArgs e){
  e.DrawBackground();if(e.Index<0||e.Index>=Items.Count)return;
  int S(int value)=>(int)Math.Ceiling(value*DeviceDpi/96f);bool rtl=RightToLeft==RightToLeft.Yes;int icon=S(18),padding=S(8),gap=S(8);
  Design.Icon(e.Graphics,"language",new Rectangle(rtl?e.Bounds.Right-icon-padding:e.Bounds.Left+padding,e.Bounds.Top+(e.Bounds.Height-icon)/2,icon,icon),e.ForeColor);
  var textBounds=new Rectangle(e.Bounds.Left+(rtl?padding:padding+icon+gap),e.Bounds.Top,Math.Max(1,e.Bounds.Width-icon-gap-padding*2),e.Bounds.Height);
  TextRenderer.DrawText(e.Graphics,GetItemText(Items[e.Index]),e.Font??Font,textBounds,e.ForeColor,TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|(rtl?TextFormatFlags.Right|TextFormatFlags.RightToLeft:TextFormatFlags.Left));e.DrawFocusRectangle();
 }
}
