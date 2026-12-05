using MaintenanceRequestManager.Forms;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager;
internal static class Program {
 [STAThread] private static void Main(){
  ApplicationConfiguration.Initialize();
  if(Environment.GetCommandLineArgs().Contains("--check-layout")){try{LayoutChecks.Run();}catch(Exception ex){Environment.ExitCode=1;MessageBox.Show(ex.ToString(),"TAMAM layout check failed");}return;}
  string guardName="Local\\TAMAM-"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(DataService.DataDirectory)))[..24];
  using var guard=new Mutex(true,guardName,out bool owns);
  if(!owns){MessageBox.Show("TAMAM is already running for this workspace.\nتمام يعمل بالفعل لهذه المساحة.");return;}
  try{SettingsService.Initialize();DataService.Initialize();Application.Run(new LoginForm());}
  catch(Exception ex){MessageBox.Show("TAMAM could not open the workspace. Original files were preserved.\nتعذر فتح مساحة العمل. تم الحفاظ على الملفات الأصلية.\n\n"+ex.Message+"\n\n"+DataService.DataDirectory,"TAMAM",MessageBoxButtons.OK,MessageBoxIcon.Error);}
 }
}
