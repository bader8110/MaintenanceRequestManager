using MaintenanceRequestManager.Models;
using MaintenanceRequestManager.Services;
namespace MaintenanceRequestManager.Forms;
internal static class Ui {
 internal static void Bind(TamamButton button,string en,string ar,Action action){button.Text=T(en,ar);button.Click+=(_,_)=>Run(action);}
 internal static void FitDialog(Form form,TableLayoutPanel fields){
  void Wrap(){foreach(var label in fields.Controls.OfType<Label>())label.MaximumSize=new Size(Math.Max(180,fields.ClientSize.Width-56),0);}
  fields.SizeChanged+=(_,_)=>Wrap();Wrap();
  var area=Screen.FromControl(form).WorkingArea;form.MinimumSize=new Size(Math.Min(form.MinimumSize.Width,area.Width-24),Math.Min(form.MinimumSize.Height,area.Height-24));form.Size=new Size(Math.Min(form.Width,area.Width-24),Math.Min(form.Height,area.Height-24));
  foreach(var button in All(form).OfType<TamamButton>())button.FitText();
 }
 internal static string T(string en,string ar)=>SettingsService.T(en,ar);
 internal static void Run(Action action){try{action();}catch(Exception ex)when(ex is InvalidOperationException or IOException or UnauthorizedAccessException or ArgumentException){MessageBox.Show(ex.Message,T("TAMAM - Action not completed","تمام - لم يتم الإجراء"),MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
 internal static bool Confirm(string en,string ar)=>MessageBox.Show(T(en,ar),T("Confirm","تأكيد"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
 internal static void Info(string en,string ar)=>MessageBox.Show(T(en,ar),"TAMAM | تمام",MessageBoxButtons.OK,MessageBoxIcon.Information);
 internal static void Style(Form f){f.Icon=Brand.Icon;ThemeService.Apply(f);f.RightToLeftLayout=SettingsService.IsArabic;foreach(var grid in All(f).OfType<DataGridView>()){grid.BackgroundColor=ThemeService.Surface;grid.DefaultCellStyle.BackColor=ThemeService.Surface;grid.DefaultCellStyle.ForeColor=ThemeService.Text;grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(23,138,135);grid.DefaultCellStyle.SelectionForeColor=Color.White;grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(22,58,86);grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;grid.ColumnHeadersHeight=44;grid.GridColor=ThemeService.Border;}Design.Apply(f);}
 private static IEnumerable<Control> All(Control c){foreach(Control child in c.Controls){yield return child;foreach(var x in All(child))yield return x;}}
 internal static string Role(UserRole r)=>r switch{UserRole.Admin=>T("Administrator","مشرف"),UserRole.Technician=>T("Technician","فني"),_=>T("User","مستخدم")};
 internal static void Secret(string title,string secret){using var d=new SecretForm(title,secret);d.ShowDialog();}
}
internal static class Brand {
 internal static readonly Icon Icon=BuildIcon();
 private static Icon BuildIcon(){using var b=new Bitmap(64,64);using(var g=Graphics.FromImage(b)){g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.Clear(Color.FromArgb(22,58,86));using var teal=new SolidBrush(Color.FromArgb(23,138,135));g.FillRectangle(Brushes.White,12,12,40,10);g.FillRectangle(Brushes.White,26,18,11,34);g.FillRectangle(teal,42,12,10,10);g.FillEllipse(teal,36,36,25,25);using var pen=new Pen(Color.White,3);g.DrawLines(pen,new[]{new Point(41,48),new Point(47,54),new Point(56,43)});}var h=b.GetHicon();try{return (Icon)System.Drawing.Icon.FromHandle(h).Clone();}finally{DestroyIcon(h);}}
 [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr hIcon);
}
