using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class SecretForm : Form {
 private bool configured;
 public SecretForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }
 private string caption="Account recovery",value="";
 internal SecretForm(string title,string secretValue):this(){caption=title;value=secretValue;}

 private void InitializeRuntime(){

  Text="TAMAM | "+caption;bool recovery=value.Contains('-')&&value.Length>=32;
  heading.Text=recovery?Ui.T("Your account recovery key","مفتاح استرداد حسابك"):Ui.T("Temporary password","كلمة مرور مؤقتة");explanation.Text=recovery?Ui.T("Use this key only if you forget your password. It is not a second login password. Keep it private; a new key replaces the old one.","هذا المفتاح يساعدك تستعيد حسابك إذا نسيت كلمة المرور. لا تحتاجه عند الدخول العادي. احفظه بمكان خاص؛ المفتاح الجديد يلغي السابق."):Ui.T("Give this temporary password to the account owner privately. They will choose a new password when signing in.","سلم الكلمة المؤقتة لصاحب الحساب بشكل خاص. سيختار كلمة جديدة عند دخوله.");secretLabel.Text=recovery?Ui.T("Recovery key","مفتاح الاسترداد"):Ui.T("Password","كلمة المرور");secret.Text=value;
  Ui.Bind(copyButton,recovery?"Copy key":"Copy password",recovery?"نسخ المفتاح":"نسخ كلمة المرور",()=>{Clipboard.SetText(value);Ui.Info("Copied. Store it privately.","تم النسخ. احفظه بمكان خاص.");});closeButton.Text=Ui.T("Done","تم");MaximizeBox=false;

 }
}
