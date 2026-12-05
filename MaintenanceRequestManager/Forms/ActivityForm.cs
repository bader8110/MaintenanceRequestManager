using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class ActivityForm : Form {
 private bool configured;
 public ActivityForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }

 private void InitializeRuntime(){

  DataService.RequireAdmin();Text=Ui.T("TAMAM | Activity log","تمام | سجل الحركة");heading.Text=Ui.T("Activity log","سجل الحركة");
  var headers=new[]{Ui.T("Time","الوقت"),Ui.T("Actor","المستخدم"),Ui.T("Action","الإجراء"),Ui.T("Request","البلاغ"),Ui.T("Details","التفاصيل")};for(int i=0;i<headers.Length;i++)grid.Columns[i].HeaderText=headers[i];
  foreach(var item in DataService.History(null))grid.Rows.Add(item.AtUtc.ToLocalTime().ToString("g"),item.Actor,item.Action,item.TicketId,item.Details);
  scroll.SizeChanged+=(_,_)=>grid.Height=Math.Max(220,scroll.ClientSize.Height-heading.Height-80);grid.Height=Math.Max(220,scroll.ClientSize.Height-heading.Height-80);

 }
}
