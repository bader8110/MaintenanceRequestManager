using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class UsersForm : Form {
 private bool configured;
 public UsersForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }
 private User Selected()=>grid.CurrentRow?.Tag is User user?user:throw new InvalidOperationException(Ui.T("Select a user first.","اختر مستخدمًا أولًا."));
 private void RefreshRows(){DataService.RequireAdmin();grid.Rows.Clear();foreach(var user in DataService.Data.Users.Where(u=>!u.IsDeleted))grid.Rows[grid.Rows.Add(user.FullName,user.Username,Ui.Role(user.Role),Ui.T(user.IsActive?"Yes":"No",user.IsActive?"نعم":"لا"),Ui.T(user.MustChangePassword?"Yes":"No",user.MustChangePassword?"نعم":"لا"))].Tag=user;}

 private void InitializeRuntime(){

  DataService.RequireAdmin();Text=Ui.T("TAMAM | Users","تمام | المستخدمون");heading.Text=Ui.T("Team members","المستخدمون");
  var headers=new[]{Ui.T("Name","الاسم"),Ui.T("Username","اسم المستخدم"),Ui.T("Role","الدور"),Ui.T("Active","نشط"),Ui.T("Password change due","يلزم تغيير الرمز")};
  for(int i=0;i<headers.Length;i++)grid.Columns[i].HeaderText=headers[i];
  Ui.Bind(addButton,"Add user","إضافة مستخدم",()=>{using var f=new UserEditor();f.ShowDialog(this);RefreshRows();});
  Ui.Bind(editButton,"Edit / activate","تعديل / تفعيل",()=>{using var f=new UserEditor(Selected());f.ShowDialog(this);RefreshRows();});
  Ui.Bind(resetButton,"Reset password","إعادة تعيين الرمز",()=>{var user=Selected();if(Ui.Confirm("Issue a temporary password? The old password and recovery code will stop working.","إصدار كلمة مرور مؤقتة؟ ستتوقف الكلمة السابقة ورمز الاسترداد."))Ui.Secret(Ui.T("Temporary password - user must change it","كلمة مؤقتة - يجب تغييرها عند الدخول"),DataService.ResetUser(user.Id));});
  Ui.Bind(removeButton,"Remove user","إزالة المستخدم",()=>{var user=Selected();if(Ui.Confirm("Remove this account? Access will stop; request history is retained.","إزالة الحساب؟ يتوقف الوصول وتُحفظ البلاغات السابقة.")){DataService.SetUser(user.Id,user.FullName,user.Role,false,true);RefreshRows();}});
  scroll.SizeChanged+=(_,_)=>grid.Height=Math.Max(200,scroll.ClientSize.Height-heading.Height-80);grid.Height=Math.Max(200,scroll.ClientSize.Height-heading.Height-80);RefreshRows();

 }
}
