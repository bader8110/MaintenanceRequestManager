using System.Drawing.Imaging;
using MaintenanceRequestManager.Models;
namespace MaintenanceRequestManager.Services;
public static class PdfReportService {
 private static readonly Color Navy=Color.FromArgb(17,43,64),Teal=Color.FromArgb(23,138,135),Ink=Color.FromArgb(28,45,64),Muted=Color.FromArgb(95,115,134);
 public static void Export(string path,IEnumerable<int>? ids=null){
  // Re-resolve permissions at export time; never trust grid tags or a stale dialog.
  var tickets=DataService.ReportTickets(ids);
  var user=DataService.RequireUser();var issued=DateTime.Now;bool ar=SettingsService.IsArabic;
  string T(string en,string arabic)=>ar?arabic:en;
  using var regular=new Font("Segoe UI",15,FontStyle.Regular,GraphicsUnit.Pixel);
  using var bold=new Font("Segoe UI",16,FontStyle.Bold,GraphicsUnit.Pixel);
  using var title=new Font("Segoe UI",32,FontStyle.Bold,GraphicsUnit.Pixel);
  using var small=new Font("Segoe UI",13,FontStyle.Regular,GraphicsUnit.Pixel);
  using var format=new StringFormat{Alignment=ar?StringAlignment.Far:StringAlignment.Near,LineAlignment=StringAlignment.Near};
  if(ar)format.FormatFlags|=StringFormatFlags.DirectionRightToLeft;
  using var logoStream=typeof(PdfReportService).Assembly.GetManifestResourceStream("MaintenanceRequestManager.Assets.tamam.png");
  using var logo=logoStream is null?null:Image.FromStream(logoStream);
  using var measureBitmap=new Bitmap(1754,1240);using var measure=Graphics.FromImage(measureBitmap);
  var columns=new[]{70,430,265,120,155,230,170,170};
  string[] Headers()=>new[]{"ID",T("Title","العنوان"),T("Location","الموقع"),T("Priority","الأولوية"),T("Status","الحالة"),T("Technician","الفني"),T("Due","الموعد"),T("Created","الإنشاء")};
  string[] Values(MaintenanceTicket t)=>new[]{t.Id.ToString(),t.Title,t.Location,SettingsService.PriorityText(t.Priority),SettingsService.StatusText(t.Status),t.AssignedTo,t.DueDate?.ToString("yyyy-MM-dd")??"—",t.CreatedAt.ToString("yyyy-MM-dd")};
  // Split wrapped row content into continuation rows if necessary. No clipped titles.
  var rows=new List<(string[] cells,int height)>();
  foreach(var ticket in tickets){
   var values=Values(ticket);var wrapped=new List<string[]>();
   for(int col=0;col<values.Length;col++)wrapped.Add(Wrap(values[col],columns[col]-20,measure,regular,format).ToArray());
   int maxLines=wrapped.Max(x=>x.Length);
   for(int offset=0;offset<maxLines;offset+=14){var cells=wrapped.Select(lines=>string.Join("\n",lines.Skip(offset).Take(14))).ToArray();int h=Math.Max(50,(int)Math.Ceiling(cells.Select((text,index)=>measure.MeasureString(text,regular,columns[index]-20,format).Height).Max())+22);rows.Add((cells,h));}
  }
  var batches=new List<List<(string[] cells,int height)>>();var batch=new List<(string[] cells,int height)>();int y=370;
  foreach(var row in rows){if(y+row.height>1130&&batch.Count>0){batches.Add(batch);batch=[];y=370;}batch.Add(row);y+=row.height;}
  if(batch.Count>0||batches.Count==0)batches.Add(batch);
  var images=new List<byte[]>();
  for(int page=0;page<batches.Count;page++){
   using var bitmap=new Bitmap(1754,1240,PixelFormat.Format24bppRgb);bitmap.SetResolution(150,150);using var g=Graphics.FromImage(bitmap);g.Clear(Color.White);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   void Text(string text,Font font,Color color,RectangleF box){using var brush=new SolidBrush(color);g.DrawString(text,font,brush,box,format);}
   using(var brush=new SolidBrush(Navy))g.FillRectangle(brush,0,0,1754,140);
   if(logo!=null)g.DrawImage(logo,new Rectangle(64,29,76,76));
   using(var left=new StringFormat())using(var white=new SolidBrush(Color.White)){g.DrawString("TAMAM",title,white,new RectangleF(160,33,450,45),left);g.DrawString("MAINTENANCE HUB",small,white,new RectangleF(162,83,450,28),left);}
   Text(T("MAINTENANCE REQUEST REPORT","تقرير بلاغات الصيانة"),bold,Color.White,new RectangleF(820,57,870,45));
   Text(T("Issued by: ","أصدره: ")+user.FullName+" ("+user.Username+")",bold,Ink,new RectangleF(64,166,1100,50));
   Text(T("Issued on: ","تاريخ الإصدار: ")+issued.ToString("yyyy-MM-dd HH:mm zzz"),regular,Muted,new RectangleF(1160,166,530,50));
   Text(T("Scope: ","النطاق: ")+T(ids==null?"Active requests visible to this account":"Current filtered results visible to this account",ids==null?"البلاغات النشطة المتاحة لهذا الحساب":"نتائج التصفية الحالية المتاحة لهذا الحساب"),regular,Muted,new RectangleF(64,218,1626,44));
   var metrics=new[]{T("Requests","البلاغات")+": "+tickets.Count,T("New","جديد")+": "+tickets.Count(t=>t.Status==TicketStatus.New),T("In progress","جارٍ العمل")+": "+tickets.Count(t=>t.Status==TicketStatus.InProgress),T("Resolved / closed","تم الحل / مغلق")+": "+tickets.Count(t=>t.Status is TicketStatus.Resolved or TicketStatus.Closed)};
   for(int i=0;i<4;i++){using var tint=new SolidBrush(Color.FromArgb(237,247,247));g.FillRectangle(tint,64+i*410,270,396,48);Text(metrics[i],bold,Teal,new RectangleF(78+i*410,282,368,30));}
   using(var b=new SolidBrush(Navy))g.FillRectangle(b,64,330,1610,40);int x=64;var headers=Headers();for(int i=0;i<columns.Length;i++){Text(headers[i],small,Color.White,new RectangleF(x+10,341,columns[i]-20,26));x+=columns[i];}
   y=370;int index=0;
   foreach(var row in batches[page]){using(var b=new SolidBrush(index++%2==0?Color.FromArgb(246,249,252):Color.White))g.FillRectangle(b,64,y,1610,row.height);x=64;for(int i=0;i<columns.Length;i++){Text(row.cells[i],regular,Ink,new RectangleF(x+10,y+11,columns[i]-20,row.height-16));x+=columns[i];}using var line=new Pen(Color.FromArgb(225,233,240));g.DrawLine(line,64,y+row.height,1674,y+row.height);y+=row.height;}
   if(tickets.Count==0)Text(T("No requests match this report.","لا توجد بلاغات مطابقة لهذا التقرير."),regular,Muted,new RectangleF(80,405,1550,60));
   using(var pen=new Pen(Teal,2))g.DrawLine(pen,64,1160,1690,1160);
   Text(T("TAMAM • Generated from the current account's authorized records.","تمام • أُنشئ من البلاغات المصرح للحساب بالاطلاع عليها."),small,Muted,new RectangleF(64,1180,1280,30));
   Text(T("Page ","صفحة ")+(page+1)+" / "+batches.Count,small,Muted,new RectangleF(1410,1180,280,30));
   using var jpeg=new MemoryStream();bitmap.Save(jpeg,ImageFormat.Jpeg);images.Add(jpeg.ToArray());
  }
  string full=Path.GetFullPath(path);string temp=Path.Combine(Path.GetDirectoryName(full)!,"."+Path.GetFileName(full)+"."+Guid.NewGuid().ToString("N")+".tmp");
  try{using(var file=new FileStream(temp,FileMode.CreateNew,FileAccess.Write)){PdfDocumentWriter.Write(file,images,user.FullName+" ("+user.Username+")","TAMAM - Maintenance Request Report");file.Flush(true);}File.Move(temp,full,true);}finally{if(File.Exists(temp))File.Delete(temp);}
 }
 private static IEnumerable<string> Wrap(string text,int width,Graphics graphics,Font font,StringFormat format){
  foreach(string paragraph in text.Replace("\r","").Split('\n')){string line="";foreach(char ch in paragraph){string next=line+ch;if(line.Length>0&&graphics.MeasureString(next,font,int.MaxValue,format).Width>width){yield return line;line=ch.ToString();}else line=next;}yield return line;}
 }
}
