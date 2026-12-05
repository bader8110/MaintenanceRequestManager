using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class UserEditor : Form {
 private bool configured;
 public UserEditor(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }
 private User? original;
 private readonly UserRole[] roles=Enum.GetValues<UserRole>();
 internal UserEditor(User user):this(){original=user;}

 private void InitializeRuntime(){

  DataService.RequireAdmin();Text="TAMAM | "+Ui.T(original==null?"Add user":"Edit user",original==null?"إضافة مستخدم":"تعديل المستخدم");
  nameLabel.Text=Ui.T("Full name","الاسم الكامل");usernameLabel.Text=Ui.T("Username","اسم المستخدم");roleLabel.Text=Ui.T("Role","الدور");passwordLabel.Text=Ui.T("Temporary password (10+ characters, letters and numbers)","كلمة مؤقتة (١٠ أحرف على الأقل، حروف وأرقام)");active.Text=Ui.T("Account active","الحساب نشط");
  name.Text=original?.FullName??"";username.Text=original?.Username??"";username.ReadOnly=original!=null;role.Items.AddRange(roles.Select(Ui.Role).Cast<object>().ToArray());role.SelectedIndex=Array.IndexOf(roles,original?.Role??UserRole.User);active.Checked=original?.IsActive??true;active.Visible=original!=null;password.Visible=passwordLabel.Visible=original==null;
  Ui.Bind(saveButton,"Save","حفظ",()=>{if(original==null){string code=DataService.AddUser(name.Text,username.Text,password.Text,roles[role.SelectedIndex]);Ui.Secret(Ui.T("Give the new user this recovery code privately","سلم المستخدم الجديد رمز الاسترداد بشكل خاص"),code);}else DataService.SetUser(original.Id,name.Text,roles[role.SelectedIndex],active.Checked);DialogResult=DialogResult.OK;Close();});

 }
}
