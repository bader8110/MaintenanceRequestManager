using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class ReportForm : Form {
 private bool configured;
 public ReportForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }

 private void InitializeRuntime(){

  Text=Ui.T("TAMAM | Reports","تمام | التقارير");heading.Text=Ui.T("Request summary","ملخص البلاغات");scope.Text=Ui.T("Only requests visible to your account are included.","يشمل التقرير البلاغات المتاحة لحسابك فقط.");categoryHeading.Text=Ui.T("By category","حسب التصنيف");categoriesLabel.Visible=false;
  var data=DataService.ReportTickets();var labels=new[]{newCount,progressCount,resolvedCount,closedCount};foreach(var status in Enum.GetValues<TicketStatus>())labels[(int)status].Text=SettingsService.StatusText(status)+": "+data.Count(t=>t.Status==status);overdueCount.Text=Ui.T("Overdue: ","المتأخرة: ")+data.Count(DashboardForm.IsOverdue);
  categories.Text=string.Join("\r\n",data.GroupBy(t=>t.Category).Select(g=>SettingsService.CategoryText(g.Key)+": "+g.Count()));
  Ui.Bind(pdfButton,"Save PDF","حفظ PDF",()=>DashboardForm.ExportPdf(null));Ui.Bind(csvButton,"Export CSV","تصدير CSV",()=>DashboardForm.Export(DataService.ReportTickets()));

 }
}
