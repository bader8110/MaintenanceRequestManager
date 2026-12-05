using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
public partial class PreferencesForm : Form {
 private bool configured;
 public PreferencesForm(){InitializeComponent();}
 protected override void OnLoad(EventArgs e){
  if(!configured&&!DesignMode&&System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime){configured=true;Ui.Bind(closeButton,"Close","إغلاق",Close);InitializeRuntime();Ui.Style(this);Ui.FitDialog(this,Fields);}
  base.OnLoad(e);
 }

 private void InitializeRuntime(){

  Text=Ui.T("TAMAM | Settings","تمام | الإعدادات");heading.Text=Ui.T("Make TAMAM yours","إعدادات تمام");languageLabel.Text=Ui.T("Language","اللغة");themeLabel.Text=Ui.T("Appearance","المظهر");language.Items.AddRange(new object[]{"English","العربية"});language.SelectedIndex=SettingsService.IsArabic?1:0;theme.Items.AddRange(new object[]{Ui.T("Light","فاتح"),Ui.T("Dark","داكن")});theme.SelectedIndex=SettingsService.IsDark?1:0;
  Ui.Bind(passwordButton,"Change password","تغيير كلمة المرور",()=>{using var f=new PasswordForm();f.ShowDialog(this);});backupButton.Visible=DataService.RequireUser().Role==UserRole.Admin;
  Ui.Bind(backupButton,"Save backup","حفظ نسخة احتياطية",()=>{using var file=new SaveFileDialog{Filter="JSON backup|*.json",FileName=$"TAMAM-backup-{DateTime.Now:yyyyMMdd-HHmmss}.json"};if(file.ShowDialog(this)==DialogResult.OK){DataService.Backup(file.FileName);Ui.Info("Backup saved.","تم حفظ النسخة الاحتياطية.");}});
  Ui.Bind(applyButton,"Apply settings","تطبيق الإعدادات",()=>{SettingsService.Current.Language=language.SelectedIndex==1?AppLanguage.Arabic:AppLanguage.English;SettingsService.Current.Theme=theme.SelectedIndex==1?AppTheme.Dark:AppTheme.Light;SettingsService.Save();DialogResult=DialogResult.OK;Close();});

 }
}
