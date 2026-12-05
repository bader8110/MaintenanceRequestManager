using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class LoginForm : Form {
 public LoginForm(){
  InitializeComponent();
  if(System.ComponentModel.LicenseManager.UsageMode==System.ComponentModel.LicenseUsageMode.Designtime)return;
  reveal.CheckedChanged+=RevealPassword;sign.Click+=(_,_)=>Ui.Run(SignIn);
  forgot.Click+=(_,_)=>Ui.Run(()=>{using var f=new PasswordForm(true);f.ShowDialog(this);});
  language.Click+=(_,_)=>{SettingsService.Current.Language=SettingsService.IsArabic?AppLanguage.English:AppLanguage.Arabic;SettingsService.Save();ApplyLanguage();};
  theme.Click+=(_,_)=>{SettingsService.Current.Theme=SettingsService.IsDark?AppTheme.Light:AppTheme.Dark;SettingsService.Save();Ui.Style(this);};
  layout.SizeChanged+=WrapLabels;
  Shown+=(_,_)=>{Height=Math.Min(Height,Screen.FromControl(this).WorkingArea.Height-40);if(!DataService.Data.Users.Any()){using var setup=new SetupForm();setup.ShowDialog(this);if(!DataService.Data.Users.Any())Close();}};
  ApplyLanguage();
 }
 private void ApplyLanguage(){
  brandTitle.Text=Ui.T("TAMAM","تمام");tagline.Text=Ui.T("Maintenance, organized.","بلاغاتك تحت المتابعة.");
  usernameLabel.Text=Ui.T("Username","اسم المستخدم");passwordLabel.Text=Ui.T("Password","كلمة المرور");
  reveal.Text=Ui.T("Show password","إظهار كلمة المرور");sign.Text=Ui.T("Sign in","تسجيل الدخول");forgot.Text=Ui.T("Forgot password?","نسيت كلمة المرور؟");
  language.Text=SettingsService.IsArabic?"English":"العربية";theme.Text=Ui.T("Light / Dark","فاتح / داكن");error.Visible=false;Ui.Style(this);WrapLabels(null,EventArgs.Empty);
 }
 private void RevealPassword(object? sender,EventArgs e)=>password.UseSystemPasswordChar=!reveal.Checked;
 private void WrapLabels(object? sender,EventArgs e){foreach(var label in layout.Controls.OfType<Label>())label.MaximumSize=new Size(Math.Max(180,layout.ClientSize.Width-16),0);}
 private void SignIn(){
  if(string.IsNullOrWhiteSpace(username.Text)||password.Text.Length==0){error.Text=Ui.T("Enter your username and password.","اكتب اسم المستخدم وكلمة المرور.");error.Visible=true;return;}
  if(!AuthService.Login(username.Text,password.Text)){error.Text=AuthService.SignInMessage;error.Visible=true;return;}
  error.Visible=false;
  if(AuthService.CurrentUser!.MustChangePassword){using var change=new PasswordForm();change.ShowDialog(this);if(AuthService.CurrentUser?.MustChangePassword!=false){AuthService.Logout();return;}}
  Hide();try{while(AuthService.CurrentUser is not null){using var d=new DashboardForm();if(d.ShowDialog()!=DialogResult.Retry)break;}}finally{AuthService.Logout();password.Clear();Show();ApplyLanguage();}
 }
}
