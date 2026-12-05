using System.Text;
using System.Text.Json;
using MaintenanceRequestManager.Models;
namespace MaintenanceRequestManager.Services;
public static class DataService {
 public static string DataDirectory => Environment.GetEnvironmentVariable("TAMAM_DATA_DIR") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MaintenanceRequestManager");
 public static string DataFile=>Path.Combine(DataDirectory,"data.json");
 private static readonly JsonSerializerOptions JsonOptions=new(){WriteIndented=true};
 public static AppData Data {get;private set;}=new();
 public static void Initialize() {
  AuthService.Logout();Directory.CreateDirectory(DataDirectory);
  if(!File.Exists(DataFile)){Data=new();return;}
  Data=JsonSerializer.Deserialize<AppData>(File.ReadAllText(DataFile))??throw new InvalidDataException("Data file is empty. Original file preserved.");
  if(Data.Users is null || Data.Tickets is null || Data.Activities is null || Data.Users.Select(u=>u.Id).Distinct().Count()!=Data.Users.Count || Data.Users.Select(u=>u.Username.ToLowerInvariant()).Distinct().Count()!=Data.Users.Count || Data.Tickets.Select(t=>t.Id).Distinct().Count()!=Data.Tickets.Count)throw new InvalidDataException("Invalid data structure. Original file preserved.");
  if(Data.Version>4)throw new InvalidDataException("This data requires a newer TAMAM version.");
  bool legacy=Data.Users.Any(u=>!string.IsNullOrEmpty(u.Password));
  if(legacy)File.Copy(DataFile,DataFile+".legacy-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".bak");
  foreach(var u in Data.Users)if(!string.IsNullOrEmpty(u.Password)){u.PasswordHash=AuthService.Hash(u.Password);u.Password=null;u.MustChangePassword=true;}
  Data.NextUserId=Math.Max(Data.NextUserId,Data.Users.Select(u=>u.Id).DefaultIfEmpty(0).Max()+1);
  Data.NextTicketId=Math.Max(Data.NextTicketId,Data.Tickets.Select(t=>t.Id).DefaultIfEmpty(1000).Max()+1);
  if(legacy)Save();
 }
 public static void Mutate(Action action) {
  var previous=JsonSerializer.Serialize(Data,JsonOptions);
  try{action();Save();}catch{Data=JsonSerializer.Deserialize<AppData>(previous)!;throw;}
 }
 private static void Save() {
  Directory.CreateDirectory(DataDirectory);string temp=DataFile+".tmp";
  try{using(var fs=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None)){JsonSerializer.Serialize(fs,Data,JsonOptions);fs.Flush(true);}
   if(File.Exists(DataFile))File.Replace(temp,DataFile,DataFile+".bak",true);else File.Move(temp,DataFile);
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 public static User RequireUser()=>AuthService.CurrentUser??throw new InvalidOperationException("Sign in again.");
 public static User RequireAdmin(){var u=RequireUser();if(u.Role!=UserRole.Admin || u.MustChangePassword)throw new InvalidOperationException("Administrator access required.");return u;}
 public static void RequireReady(){if(RequireUser().MustChangePassword)throw new InvalidOperationException("Change your temporary password first.");}
 public static void Log(string action,int? ticket=null,string details="",User? actor=null){actor??=AuthService.CurrentUser;Data.Activities.Add(new Activity{ActorId=actor?.Id??0,Actor=actor?.FullName??"System",Action=action,TicketId=ticket,Details=details});}
 public static void CheckIdentity(string name,string username){if(string.IsNullOrWhiteSpace(name)||name.Length>100||username.Length<3||username.Length>40||!username.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '.' or '-'))throw new InvalidOperationException("Enter a name and a 3-40 character username (letters, digits, dot, dash or underscore).");}
 public static string AddUser(string name,string username,string password,UserRole role){RequireAdmin();CheckIdentity(name,username);AuthService.ValidatePassword(password);if(!Enum.IsDefined(role))throw new InvalidOperationException("Invalid role.");if(Data.Users.Any(x=>x.Username.Equals(username.Trim(),StringComparison.OrdinalIgnoreCase)))throw new InvalidOperationException("Username already exists (including removed accounts).");string code="";
  Mutate(()=>{var u=new User{Id=Data.NextUserId++,FullName=name.Trim(),Username=username.Trim(),PasswordHash=AuthService.Hash(password),Role=role,MustChangePassword=true};code=AuthService.NewRecovery(u);Data.Users.Add(u);Log("User created",null,u.Username);});return code;
 }
 public static void SetUser(int id,string name,UserRole role,bool active,bool remove=false){var admin=RequireAdmin();var u=Data.Users.Single(x=>x.Id==id&&!x.IsDeleted);CheckIdentity(name,u.Username);
  if(!Enum.IsDefined(role))throw new InvalidOperationException("Invalid role.");
  if(id==admin.Id && (remove||!active||role!=UserRole.Admin))throw new InvalidOperationException("You cannot disable, remove or demote your own administrator account.");
  if(u.Role==UserRole.Admin && u.IsActive && (remove||!active||role!=UserRole.Admin) && Data.Users.Count(x=>x.Role==UserRole.Admin&&x.IsActive&&!x.IsDeleted)<=1)throw new InvalidOperationException("Keep at least one active administrator.");
  Mutate(()=>{u.FullName=name.Trim();u.Role=role;u.IsActive=active&&!remove;u.IsDeleted=remove;Log(remove?"User removed":"User updated",null,u.Username);});
 }
 public static string ResetUser(int id){RequireAdmin();var u=Data.Users.Single(x=>x.Id==id&&!x.IsDeleted);if(u.Id==RequireUser().Id)throw new InvalidOperationException("Use Change Password for your own account.");string temp="Tmp"+Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8));
  Mutate(()=>{u.PasswordHash=AuthService.Hash(temp);u.RecoveryHash="";u.MustChangePassword=true;u.FailedAttempts=0;u.LockedUntilUtc=null;Log("Administrator password reset",null,u.Username);});return temp;
 }
 public static IEnumerable<MaintenanceTicket> VisibleTickets(){RequireReady();var u=RequireUser();return Data.Tickets.Where(t=>u.Role==UserRole.Admin||t.CreatedByUserId==u.Id||(u.Role==UserRole.Technician&&t.AssignedToUserId==u.Id));}
 public static List<MaintenanceTicket> ReportTickets(IEnumerable<int>? ids=null){
  var allowed=VisibleTickets().ToDictionary(t=>t.Id);
  if(ids is null)return allowed.Values.Where(t=>!t.IsArchived).OrderByDescending(t=>t.UpdatedAt).ToList();
  return ids.Distinct().Select(id=>allowed.TryGetValue(id,out var ticket)?ticket:throw new InvalidOperationException("Access denied.")).ToList();
 }
 public static bool CanEdit(MaintenanceTicket t){var u=RequireUser();return !t.IsArchived&&(u.Role==UserRole.Admin||(t.CreatedByUserId==u.Id&&t.Status==TicketStatus.New));}
 public static void CheckVisible(MaintenanceTicket t){if(!VisibleTickets().Any(x=>x.Id==t.Id))throw new InvalidOperationException("Access denied.");}
 public static void SaveTicket(int? id,string title,string category,string location,string description,TicketPriority priority,DateTime? due){RequireReady();if(string.IsNullOrWhiteSpace(title)||title.Trim().Length>120||string.IsNullOrWhiteSpace(location)||location.Trim().Length>120||string.IsNullOrWhiteSpace(description)||description.Length>5000||category.Length>80||!Enum.IsDefined(priority))throw new InvalidOperationException("Complete title, location and description. Limits: title/location 120, description 5000.");
  var u=RequireUser();var t=id.HasValue?Data.Tickets.Single(x=>x.Id==id):new MaintenanceTicket();if(id.HasValue){CheckVisible(t);if(!CanEdit(t))throw new InvalidOperationException("Only your own new requests can be edited.");}
  Mutate(()=>{if(!id.HasValue){t.Id=Data.NextTicketId++;t.CreatedByUserId=u.Id;t.CreatedByName=u.FullName;Data.Tickets.Add(t);}t.Title=title.Trim();t.Description=description.Trim();t.Category=category;t.Location=location.Trim();t.Priority=priority;if(u.Role==UserRole.Admin || !id.HasValue)t.DueDate=due;t.UpdatedAt=DateTime.Now;Log(id.HasValue?"Request edited":"Request created",t.Id,t.Title);});
 }
 public static void UpdateStatus(int id,TicketStatus status,int? technician,string notes){RequireReady();var u=RequireUser();var t=Data.Tickets.Single(x=>x.Id==id);CheckVisible(t);
  if(t.IsArchived||!Enum.IsDefined(status))throw new InvalidOperationException("Invalid request status.");
  bool admin=u.Role==UserRole.Admin;if(!admin&&(u.Role!=UserRole.Technician||t.AssignedToUserId!=u.Id))throw new InvalidOperationException("Only the administrator or assigned technician can update status.");
  if(!admin && !((t.Status==TicketStatus.New&&status==TicketStatus.InProgress)||(t.Status==TicketStatus.InProgress&&status==TicketStatus.Resolved)||status==t.Status))throw new InvalidOperationException("Technicians can start work or resolve an in-progress request.");
  User? assigned=null;if(admin&&technician.HasValue)assigned=Data.Users.SingleOrDefault(x=>x.Id==technician&&x.IsActive&&!x.IsDeleted&&x.Role==UserRole.Technician)??throw new InvalidOperationException("Select an active technician.");
  if(notes.Length>3000)throw new InvalidOperationException("Notes limit: 3000 characters.");
  Mutate(()=>{string prev=t.Status.ToString();t.Status=status;if(admin){t.AssignedToUserId=assigned?.Id;t.AssignedTo=assigned?.FullName??"Not assigned";t.AdminNotes=notes.Trim();}t.UpdatedAt=DateTime.Now;Log("Request updated",id,$"{prev} -> {status}; {t.AssignedTo}");});
 }
 public static void Archive(int id,bool restore=false){RequireReady();var t=Data.Tickets.Single(x=>x.Id==id);CheckVisible(t);if(restore)RequireAdmin();else if(!CanEdit(t))throw new InvalidOperationException("Only your own new requests can be removed.");Mutate(()=>{t.IsArchived=!restore;t.UpdatedAt=DateTime.Now;Log(restore?"Request restored":"Request archived",id,t.Title);});}
 public static void Comment(int id,string message){RequireReady();var t=Data.Tickets.Single(x=>x.Id==id);CheckVisible(t);if(t.IsArchived||string.IsNullOrWhiteSpace(message)||message.Length>2000)throw new InvalidOperationException("Enter a comment (maximum 2000 characters).");Mutate(()=>{t.Comments.Add(new TicketComment{Author=RequireUser().FullName,Text=message.Trim()});t.UpdatedAt=DateTime.Now;Log("Comment added",id);});}
 public static IEnumerable<Activity> History(int? id){RequireReady();if(id.HasValue)CheckVisible(Data.Tickets.Single(t=>t.Id==id));else RequireAdmin();return Data.Activities.Where(a=>!id.HasValue||a.TicketId==id).OrderByDescending(a=>a.AtUtc);}
 public static void ExportCsv(string path,IEnumerable<int> ids){var allowed=VisibleTickets().ToDictionary(t=>t.Id);var tickets=ids.Distinct().Select(i=>allowed.TryGetValue(i,out var t)?t:throw new InvalidOperationException("Access denied.")).ToList();
  static string Csv(string value){if(value.Length>0 && ("=+-@\t\r\n".Contains(value[0])||"=+-@".Contains(value.TrimStart().FirstOrDefault())))value="'"+value;return "\""+value.Replace("\"","\"\"")+"\"";}
  var rows=new List<string>{"ID,Title,Category,Location,Priority,Status,CreatedBy,AssignedTo,CreatedAt,DueDate,Archived"};rows.AddRange(tickets.Select(t=>string.Join(",",new[]{t.Id.ToString(),Csv(t.Title),Csv(t.Category),Csv(t.Location),t.Priority.ToString(),t.Status.ToString(),Csv(t.CreatedByName),Csv(t.AssignedTo),t.CreatedAt.ToString("s"),t.DueDate?.ToString("yyyy-MM-dd")??"",t.IsArchived.ToString()})));File.WriteAllLines(path,rows,new UTF8Encoding(true));
 }
 public static void Backup(string path){RequireAdmin();if(Path.GetFullPath(path)==Path.GetFullPath(DataFile))throw new InvalidOperationException("Choose another file.");File.Copy(DataFile,path,true);}
}
