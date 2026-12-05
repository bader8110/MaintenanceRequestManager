using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class SetupForm : Form {
 private bool configured;
 public SetupForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }

 private void InitializeRuntime(){

  Text=Ui.T("TAMAM | Create the first administrator","تمام | إنشاء المشرف الأول");heading.Text=Ui.T("Welcome to TAMAM","مرحبًا بك في تمام");nameLabel.Text=Ui.T("Full name","الاسم الكامل");usernameLabel.Text=Ui.T("Username (English letters/digits)","اسم المستخدم (حروف إنجليزية وأرقام)");passwordLabel.Text=Ui.T("Password (10+ characters, letters and numbers)","كلمة المرور (١٠ أحرف على الأقل، حروف وأرقام)");confirmLabel.Text=Ui.T("Confirm password","تأكيد كلمة المرور");
  Ui.Bind(createButton,"Create administrator","إنشاء المشرف",()=>{if(password.Text!=confirm.Text)throw new InvalidOperationException(Ui.T("Passwords do not match.","كلمتا المرور غير متطابقتين."));string code=AuthService.Setup(name.Text,username.Text,password.Text);Ui.Secret(Ui.T("Your recovery code","رمز الاسترداد الخاص بك"),code);DialogResult=DialogResult.OK;Close();});

 }
}
