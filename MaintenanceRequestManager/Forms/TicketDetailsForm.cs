using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class TicketDetailsForm : Form {
 private bool configured;
 public TicketDetailsForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }
 private int ticketId;
 private MaintenanceTicket ticket=null!;
 private List<User> technicians=[];
 private readonly TicketStatus[] statuses=Enum.GetValues<TicketStatus>();
 internal TicketDetailsForm(int id):this(){ticketId=id;}
 private void RefreshHistory(){timeline.Text=string.Join("\r\n",ticket.Comments.Select(c=>$"{c.AtUtc.ToLocalTime():g} | {c.Author}: {c.Text}"))+"\r\n--- "+Ui.T("Activity","الحركة")+" ---\r\n"+string.Join("\r\n",DataService.History(ticketId).Select(h=>$"{h.AtUtc.ToLocalTime():g} | {h.Actor} | {h.Action} {h.Details}"));}

 private void InitializeRuntime(){

  ticket=DataService.Data.Tickets.Single(t=>t.Id==ticketId);DataService.CheckVisible(ticket);var user=DataService.RequireUser();bool admin=user.Role==UserRole.Admin;bool manager=admin||user.Role==UserRole.Technician&&ticket.AssignedToUserId==user.Id;
  Text="TAMAM | "+Ui.T("Request #","بلاغ رقم ")+ticketId;
  bodyLabel.Text=Ui.T("Request information","معلومات البلاغ");statusLabel.Text=Ui.T("Status","الحالة");assignmentLabel.Text=Ui.T("Assigned technician","الفني المسؤول");notesLabel.Text=Ui.T("Administrative notes","ملاحظات المشرف");timelineLabel.Text=Ui.T("Discussion and history","المحادثة وسجل الحركة");commentLabel.Text=Ui.T("Add comment","إضافة تعليق");
  body.Text=$"{ticket.Title}\r\n{ticket.Location} | {SettingsService.CategoryText(ticket.Category)} | {SettingsService.PriorityText(ticket.Priority)}\r\n{ticket.CreatedByName} | {ticket.CreatedAt:g}\r\n\r\n{ticket.Description}";
  status.Items.AddRange(statuses.Select(SettingsService.StatusText).Cast<object>().ToArray());status.SelectedIndex=(int)ticket.Status;status.Enabled=manager&&!ticket.IsArchived;
  technicians=DataService.Data.Users.Where(u=>u.Role==UserRole.Technician&&u.IsActive&&!u.IsDeleted).ToList();assignment.Items.Add(Ui.T("Not assigned","غير مسند"));assignment.Items.AddRange(technicians.Select(u=>u.FullName+" ("+u.Username+")").Cast<object>().ToArray());assignment.SelectedIndex=ticket.AssignedToUserId.HasValue?Math.Max(0,technicians.FindIndex(u=>u.Id==ticket.AssignedToUserId)+1):0;assignment.Enabled=admin&&!ticket.IsArchived;
  notes.Text=ticket.AdminNotes;notes.ReadOnly=!admin||ticket.IsArchived;postButton.Visible=comment.Visible=commentLabel.Visible=!ticket.IsArchived;saveButton.Visible=manager&&!ticket.IsArchived;
  Ui.Bind(postButton,"Post comment","نشر التعليق",()=>{DataService.Comment(ticketId,comment.Text);comment.Clear();RefreshHistory();});
  Ui.Bind(saveButton,"Save update","حفظ التحديث",()=>{DataService.UpdateStatus(ticketId,statuses[status.SelectedIndex],assignment.SelectedIndex>0?technicians[assignment.SelectedIndex-1].Id:null,notes.Text);DialogResult=DialogResult.OK;Close();});RefreshHistory();

 }
}
