using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class PasswordForm : Form {
 private bool configured;
 public PasswordForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }
 private bool recovery;
 internal PasswordForm(bool recover):this(){recovery=recover;}

 private void InitializeRuntime(){

  Text="TAMAM | "+Ui.T(recovery?"Recover account":"Change password",recovery?"استعادة الحساب":"تغيير كلمة المرور");username.Visible=usernameLabel.Visible=recovery;usernameLabel.Text=Ui.T("Username","اسم المستخدم");oldLabel.Text=Ui.T(recovery?"Recovery code":"Current password",recovery?"رمز الاسترداد":"كلمة المرور الحالية");passwordLabel.Text=Ui.T("New password (10+ characters, letters and numbers)","كلمة جديدة (١٠ أحرف على الأقل، حروف وأرقام)");confirmLabel.Text=Ui.T("Confirm new password","تأكيد كلمة المرور");
  Ui.Bind(saveButton,"Save password","حفظ كلمة المرور",()=>{if(password.Text!=confirm.Text)throw new InvalidOperationException(Ui.T("Passwords do not match.","كلمتا المرور غير متطابقتين."));string code=recovery?AuthService.Recover(username.Text,old.Text,password.Text):AuthService.ChangePassword(old.Text,password.Text);Ui.Secret(Ui.T("Account recovery","استرداد الحساب"),code);DialogResult=DialogResult.OK;Close();});

 }
}
