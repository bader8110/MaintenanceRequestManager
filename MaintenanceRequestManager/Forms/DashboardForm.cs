using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class DashboardForm : Form {
 private readonly Label[] counters=new Label[4];
 private List<MaintenanceTicket> visible=[];
 private bool ready;
 public DashboardForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){if(!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime)ConfigureWorkspace();base.OnLoad(e);}
 private void ConfigureWorkspace(){
  var u=DataService.RequireUser();
  Text="TAMAM | "+Ui.T("Maintenance Request Manager","نظام إدارة بلاغات الصيانة");
  Shown+=(_,_)=>{var area=Screen.FromControl(this).WorkingArea;MinimumSize=new Size(Math.Min(MinimumSize.Width,area.Width-24),Math.Min(MinimumSize.Height,area.Height-24));Width=Math.Min(Width,area.Width-24);Height=Math.Min(Height,area.Height-24);CenterToScreen();};
  brandName.Text=Ui.T("TAMAM","تمام");brandCaption.Text=Ui.T("MAINTENANCE HUB","إدارة بلاغات الصيانة");profile.Text=u.FullName+"\n"+Ui.Role(u.Role);
  void Navigate(bool overview){pageTitle.Text=overview?Ui.T("Overview","نظرة عامة"):Ui.T("Requests","البلاغات");gridHeading.Text=overview?Ui.T("Recent requests","آخر البلاغات"):Ui.T("Request workspace","مساحة البلاغات");content.RowStyles[1].Height=overview?116*DeviceDpi/96f:0;overviewButton.Active=overview;requestsButton.Active=!overview;overviewButton.Invalidate();requestsButton.Invalidate();if(overview)ResetFilters();else RefreshRows();}
  void Bind(TamamButton b,string en,string ar,Action action){b.Text=Ui.T(en,ar);b.Click+=(_,_)=>Ui.Run(action);}
  Bind(overviewButton,"Overview","نظرة عامة",()=>Navigate(true));Bind(requestsButton,"Requests","البلاغات",()=>Navigate(false));
  teamButton.Visible=u.Role==UserRole.Admin;Bind(teamButton,"Team members","المستخدمون",()=>{using var f=new UsersForm();f.ShowDialog(this);RefreshRows();});
  Bind(reportsButton,"Reports","التقارير",()=>{using var f=new ReportForm();f.ShowDialog(this);});
  activityButton.Visible=u.Role==UserRole.Admin;Bind(activityButton,"Activity log","سجل الحركة",()=>{using var f=new ActivityForm();f.ShowDialog(this);});
  Bind(settingsButton,"Settings","الإعدادات",()=>{using var f=new PreferencesForm();if(f.ShowDialog(this)==DialogResult.OK){DialogResult=DialogResult.Retry;Close();}});
  Bind(logoutButton,"Sign out","تسجيل الخروج",()=>{if(Ui.Confirm("Sign out of TAMAM?","تسجيل الخروج من تمام؟")){AuthService.Logout();Close();}});
  Bind(createButton,"New request","بلاغ جديد",()=>{using var f=new TicketEditor();f.ShowDialog(this);RefreshRows();});
  counters[0]=newCard;counters[1]=progressCard;counters[2]=resolvedCard;counters[3]=overdueCard;
  status.Items.Add(Ui.T("All statuses","كل الحالات"));status.Items.AddRange(Enum.GetValues<TicketStatus>().Select(SettingsService.StatusText).Cast<object>().ToArray());
  priority.Items.Add(Ui.T("All priorities","كل الأولويات"));priority.Items.AddRange(Enum.GetValues<TicketPriority>().Select(SettingsService.PriorityText).Cast<object>().ToArray());
  category.Items.Add(Ui.T("All categories","كل التصنيفات"));category.Items.AddRange(new[]{"Electrical","Plumbing","Air Conditioning","Furniture","Network / IT","Other"}.Select(SettingsService.CategoryText).Cast<object>().ToArray());
  status.SelectedIndex=priority.SelectedIndex=category.SelectedIndex=0;
  search.PlaceholderText=Ui.T("Search requests…","ابحث عن بلاغ…");archive.Text=Ui.T("Archived","الأرشيف");archive.Visible=u.Role==UserRole.Admin;overdue.Text=Ui.T("Overdue","المتأخرة");fromLabel.Text=Ui.T("From","من");toLabel.Text=Ui.T("To","إلى");
  Bind(openButton,"Open request","عرض البلاغ",()=>{using var f=new TicketDetailsForm(Selected().Id);f.ShowDialog(this);RefreshRows();});
  Bind(editButton,"Edit","تعديل",()=>{using var f=new TicketEditor(Selected());f.ShowDialog(this);RefreshRows();});
  Bind(archiveButton,"Archive / restore","أرشفة / استرجاع",()=>{var t=Selected();if(Ui.Confirm(t.IsArchived?"Restore this request?":"Archive this request? An administrator can restore it.",t.IsArchived?"استرجاع البلاغ؟":"أرشفة البلاغ؟ يستطيع المشرف استرجاعه.")){DataService.Archive(t.Id,t.IsArchived);RefreshRows();}});
  Bind(pdfButton,"Save PDF","حفظ PDF",()=>ExportPdf(visible.Select(t=>t.Id)));
  Bind(exportButton,"Export CSV","تصدير CSV",()=>Export(visible));Bind(refreshButton,"Refresh","تحديث",RefreshRows);
  hint.Text=Ui.T("Select a request to view its details and conversation.","اختر بلاغًا لعرض تفاصيله والمحادثة.");
  var headings=new[]{"ID",Ui.T("Title","العنوان"),Ui.T("Location","الموقع"),Ui.T("Priority","الأولوية"),Ui.T("Status","الحالة"),Ui.T("Technician","الفني"),Ui.T("Due","الموعد"),Ui.T("Created","الإنشاء")};
  for(int i=0;i<headings.Length;i++)grid.Columns[i].HeaderText=headings[i];
  grid.CellPainting+=PaintStatus;grid.CellDoubleClick+=(_,e)=>{if(e.RowIndex>=0)Ui.Run(()=>{using var f=new TicketDetailsForm(Selected().Id);f.ShowDialog(this);RefreshRows();});};
  search.TextChanged+=(_,_)=>RefreshRows();foreach(var c in new[]{status,priority,category})c.SelectedIndexChanged+=(_,_)=>RefreshRows();archive.CheckedChanged+=(_,_)=>RefreshRows();overdue.CheckedChanged+=(_,_)=>RefreshRows();from.ValueChanged+=(_,_)=>RefreshRows();to.ValueChanged+=(_,_)=>RefreshRows();
  Ui.Style(this);content.BackColor=stats.BackColor=header.BackColor=Design.Bg;workspace.BackColor=filters.BackColor=line.BackColor=range.BackColor=actions.BackColor=Design.Surface;side.BackColor=brand.BackColor=nav.BackColor=foot.BackColor=Design.Navy;brandName.ForeColor=Color.White;brandCaption.ForeColor=Color.FromArgb(155,182,201);profile.ForeColor=Color.FromArgb(183,203,217);ready=true;Navigate(true);
 }
 internal static void ExportPdf(IEnumerable<int>? ids){
  var selectedIds=ids?.ToArray();
  using var dialog=new SaveFileDialog{Filter="PDF document (*.pdf)|*.pdf",DefaultExt="pdf",AddExtension=true,FileName=$"TAMAM-Report-{DateTime.Now:yyyyMMdd-HHmmss}.pdf"};
  if(dialog.ShowDialog()!=DialogResult.OK)return;
  PdfReportService.Export(dialog.FileName,selectedIds);
  Ui.Info("PDF saved successfully.","تم حفظ تقرير PDF بنجاح.");
 }
 private void PaintStatus(object? sender,DataGridViewCellPaintingEventArgs e){if(e.RowIndex<0||e.ColumnIndex!=4||grid.Rows[e.RowIndex].Tag is not MaintenanceTicket t)return;e.PaintBackground(e.ClipBounds,true);var colors=t.Status switch{TicketStatus.New=>(Color.FromArgb(224,240,254),Color.FromArgb(31,104,161)),TicketStatus.InProgress=>(Color.FromArgb(255,242,210),Color.FromArgb(152,102,20)),TicketStatus.Resolved=>(Color.FromArgb(218,244,233),Color.FromArgb(22,117,83)),_=>(Color.FromArgb(230,236,243),Color.FromArgb(78,100,126))};var bounds=new Rectangle(e.CellBounds.X+9,e.CellBounds.Y+10,Math.Max(12,e.CellBounds.Width-18),Math.Max(18,e.CellBounds.Height-20));using var path=Design.Round(bounds,8);using var brush=new SolidBrush(colors.Item1);e.Graphics!.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;e.Graphics.FillPath(brush,path);TextRenderer.DrawText(e.Graphics,SettingsService.StatusText(t.Status),grid.Font,bounds,colors.Item2,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);e.Handled=true;}
 private void ResetFilters(){archive.Checked=false;overdue.Checked=false;search.Clear();status.SelectedIndex=priority.SelectedIndex=category.SelectedIndex=0;from.Checked=to.Checked=false;RefreshRows();}
 private MaintenanceTicket Selected()=>grid.CurrentRow?.Tag is MaintenanceTicket t?t:throw new InvalidOperationException(Ui.T("Select a request first.","اختر بلاغًا أولًا."));
 private void RefreshRows(){
  if(!ready)return;var all=DataService.VisibleTickets().ToList();var live=all.Where(t=>!t.IsArchived).ToList();var texts=new[]{Ui.T("New","جديد"),Ui.T("In progress","جارٍ العمل"),Ui.T("Resolved","تم الحل"),Ui.T("Overdue","متأخر")};var nums=new[]{live.Count(t=>t.Status==TicketStatus.New),live.Count(t=>t.Status==TicketStatus.InProgress),live.Count(t=>t.Status==TicketStatus.Resolved),live.Count(IsOverdue)};for(int i=0;i<4;i++)counters[i].Text=$"{texts[i]}\n{nums[i]}";
  IEnumerable<MaintenanceTicket> q=all.Where(t=>t.IsArchived==archive.Checked);if(status.SelectedIndex>0)q=q.Where(t=>(int)t.Status==status.SelectedIndex-1);if(priority.SelectedIndex>0)q=q.Where(t=>(int)t.Priority==priority.SelectedIndex-1);if(category.SelectedIndex>0){string cat=new[]{"Electrical","Plumbing","Air Conditioning","Furniture","Network / IT","Other"}[category.SelectedIndex-1];q=q.Where(t=>t.Category==cat);}if(overdue.Checked)q=q.Where(IsOverdue);string term=search.Text.Trim();if(term.Length>0)q=q.Where(t=>t.Title.Contains(term,StringComparison.OrdinalIgnoreCase)||t.Location.Contains(term,StringComparison.OrdinalIgnoreCase)||t.Id.ToString().Contains(term));if(from.Checked)q=q.Where(t=>t.CreatedAt.Date>=from.Value.Date);if(to.Checked)q=q.Where(t=>t.CreatedAt.Date<=to.Value.Date);
  int? selected=grid.CurrentRow?.Tag is MaintenanceTicket old?old.Id:null;visible=q.OrderByDescending(t=>t.UpdatedAt).ToList();grid.Rows.Clear();foreach(var t in visible){int ix=grid.Rows.Add(t.Id,t.Title,t.Location,SettingsService.PriorityText(t.Priority),SettingsService.StatusText(t.Status),t.AssignedTo,t.DueDate?.ToString("yyyy-MM-dd")??"—",t.CreatedAt.ToString("yyyy-MM-dd"));var row=grid.Rows[ix];row.Tag=t;if(IsOverdue(t))row.Cells[6].Style.ForeColor=SettingsService.IsDark?Color.Salmon:Color.Firebrick;if(t.Id==selected){grid.CurrentCell=row.Cells[0];row.Selected=true;}}}
 internal static bool IsOverdue(MaintenanceTicket t)=>t.DueDate?.Date<DateTime.Today&&!t.IsArchived&&t.Status is not (TicketStatus.Resolved or TicketStatus.Closed);
 internal static void Export(IEnumerable<MaintenanceTicket> tickets){var list=tickets.ToList();if(list.Count==0){Ui.Info("No records to export.","لا توجد بيانات للتصدير.");return;}using var d=new SaveFileDialog{Filter="CSV|*.csv",FileName=$"TAMAM-{DateTime.Now:yyyyMMdd-HHmmss}.csv"};if(d.ShowDialog()==DialogResult.OK){DataService.ExportCsv(d.FileName,list.Select(t=>t.Id));Ui.Info("CSV exported successfully.","تم تصدير البيانات بنجاح.");}}
}
