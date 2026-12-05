namespace MaintenanceRequestManager.Forms;
internal static class LayoutChecks {
 // Run on Windows via Check_Layout.bat. Uses a new isolated test folder only.
 internal static void Run(){
  var lines=new List<string>();
  foreach(float scale in new[]{1f,1.25f,1.5f,2f})foreach(bool arabic in new[]{false,true}){
   Services.SettingsService.Current.Language=arabic?Models.AppLanguage.Arabic:Models.AppLanguage.English;
   using var form=new LoginForm();var handle=form.Handle;form.Scale(new SizeF(scale,scale));form.ClientSize=new Size((int)(530*scale),(int)(500*scale));
   void Layout(Control c){c.PerformLayout();foreach(Control child in c.Controls)Layout(child);}
   Layout(form);Layout(form);
   IEnumerable<Control> All(Control c){foreach(Control x in c.Controls){yield return x;foreach(var y in All(x))yield return y;}}
   var controls=All(form).ToList();var sign=(Button)form.AcceptButton!;
   if(sign.Height<30*scale||sign.Height>65*scale||sign.Width>form.ClientSize.Width)throw new InvalidOperationException("Sign-in button geometry failed.");
   if(!controls.OfType<PictureBox>().Any(p=>p.Image!=null))throw new InvalidOperationException("Login logo missing.");
   var table=controls.OfType<TableLayoutPanel>().Single();
   if(table.RowStyles.Cast<RowStyle>().Any(r=>r.SizeType!=SizeType.AutoSize))throw new InvalidOperationException("Non-content-sized login row.");
   foreach(var row in table.Controls.Cast<Control>())if(row.Right>table.ClientSize.Width+2)throw new InvalidOperationException("Login control exceeds its column.");
   lines.Add($"PASS scale={scale} Arabic={arabic} button={sign.Width}x{sign.Height}");
  }
  // Exercise the actual GDI report renderer on Windows without using account data.
  string testDirectory=Path.Combine(Path.GetTempPath(),"TAMAM-acceptance-"+Guid.NewGuid().ToString("N"));
  Environment.SetEnvironmentVariable("TAMAM_DATA_DIR",Path.Combine(testDirectory,"isolated-data"));
  Services.DataService.Initialize();Services.AuthService.Setup("Report Test User","report-tester","Report-Test-1234");Services.AuthService.Login("report-tester","Report-Test-1234");
  // Inspect all actual form trees without invoking actions or opening user data.
  foreach(bool arabic in new[]{false,true})foreach(float scale in new[]{1f,1.25f,1.5f,2f}){
   Services.SettingsService.Current.Language=arabic?Models.AppLanguage.Arabic:Models.AppLanguage.English;
   foreach(Form dialog in new Form[]{new UsersForm(),new UserEditor(),new TicketEditor(),new TicketDetailsForm(),new ReportForm(),new ActivityForm(),new PreferencesForm(),new PasswordForm(),new SetupForm(),new SecretForm(),new DashboardForm()}){
    using(dialog){var handle=dialog.Handle;dialog.Scale(new SizeF(scale,scale));dialog.PerformLayout();
     IEnumerable<Control> Descendants(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(var item in Descendants(child))yield return item;}}
     var controls=Descendants(dialog).ToArray();
     foreach(var button in controls.OfType<TamamButton>()){
      // Verify both real translations after handle creation and a font change.
      foreach(string caption in arabic?new[]{"حفظ التحديث","إعادة تعيين الرمز","أرشفة / استرجاع","تصدير CSV","إضافة مستخدم"}:new[]{"Save update","Reset password","Archive / restore","Export CSV","Add user"}){button.Text=caption;button.Font=new Font("Segoe UI",12F);button.FitText();if(!button.HasRoomForText())throw new InvalidOperationException(dialog.Name+" caption clipped: "+caption);}
     }
     lines.Add($"PASS form={dialog.Name} scale={scale} Arabic={arabic} action captions fit");
    }
   }
  }
  foreach(bool arabic in new[]{false,true}){
   Services.SettingsService.Current.Language=arabic?Models.AppLanguage.Arabic:Models.AppLanguage.English;
   Services.PdfReportService.Export(Path.Combine(testDirectory,arabic?"empty-ar.pdf":"empty-en.pdf"));
  }
  for(int i=0;i<50;i++)Services.DataService.Data.Tickets.Add(new Models.MaintenanceTicket{Id=1000+i,CreatedByUserId=Services.DataService.RequireUser().Id,Title=i==0?string.Concat(Enumerable.Repeat("Long title عنوان طويل ",80)):"Air conditioner inspection فحص المكيف",Location="Building A - Room 104 المبنى أ",Priority=Models.TicketPriority.High,Status=(Models.TicketStatus)(i%4)});
  foreach(bool arabic in new[]{false,true}){
   Services.SettingsService.Current.Language=arabic?Models.AppLanguage.Arabic:Models.AppLanguage.English;
   string file=Path.Combine(testDirectory,arabic?"report-ar.pdf":"report-en.pdf");Services.PdfReportService.Export(file);
   if(new FileInfo(file).Length<10000)throw new InvalidOperationException("PDF report appears empty.");
   lines.Add("PASS native PDF rendering: "+Path.GetFileName(file));
  }
  Services.AuthService.Logout();Directory.Delete(Path.Combine(testDirectory,"isolated-data"),true);
  string path=Path.Combine(testDirectory,"checks.txt");File.WriteAllLines(path,lines);MessageBox.Show("Layout and PDF checks passed.\n"+testDirectory,"TAMAM");
 }
}
