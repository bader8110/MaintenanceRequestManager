using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class TicketEditor : Form {
 private bool configured;
 public TicketEditor(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }
 private MaintenanceTicket? original;
 private readonly string[] categories=["Electrical","Plumbing","Air Conditioning","Furniture","Network / IT","Other"];
 private readonly TicketPriority[] priorities=Enum.GetValues<TicketPriority>();
 internal TicketEditor(MaintenanceTicket ticket):this(){original=ticket;}

 private void InitializeRuntime(){

  DataService.RequireReady();Text="TAMAM | "+Ui.T(original==null?"New request":"Edit request",original==null?"بلاغ جديد":"تعديل البلاغ");
  titleLabel.Text=Ui.T("Title","العنوان");categoryLabel.Text=Ui.T("Category","التصنيف");locationLabel.Text=Ui.T("Location","الموقع");priorityLabel.Text=Ui.T("Priority","الأولوية");dueLabel.Text=Ui.T("Target date (optional)","التاريخ المستهدف (اختياري)");descriptionLabel.Text=Ui.T("Description","وصف المشكلة");
  title.Text=original?.Title??"";location.Text=original?.Location??"";description.Text=original?.Description??"";
  category.Items.AddRange(categories.Select(SettingsService.CategoryText).Cast<object>().ToArray());category.SelectedIndex=Math.Max(0,Array.IndexOf(categories,original?.Category??"Other"));
  priority.Items.AddRange(priorities.Select(SettingsService.PriorityText).Cast<object>().ToArray());priority.SelectedIndex=(int)(original?.Priority??TicketPriority.Medium);due.Value=original?.DueDate??DateTime.Today.AddDays(3);due.Checked=original?.DueDate.HasValue??false;due.Enabled=original==null||DataService.RequireUser().Role==UserRole.Admin;
  Ui.Bind(saveButton,"Save request","حفظ البلاغ",()=>{DataService.SaveTicket(original?.Id,title.Text,categories[category.SelectedIndex],location.Text,description.Text,priorities[priority.SelectedIndex],due.Checked?due.Value.Date:null);DialogResult=DialogResult.OK;Close();});

 }
}
