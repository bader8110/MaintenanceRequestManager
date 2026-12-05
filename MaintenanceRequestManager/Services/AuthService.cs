using System.Security.Cryptography;
using System.Text;
using MaintenanceRequestManager.Models;
namespace MaintenanceRequestManager.Services;
public static class AuthService {
 private static int? _currentId;
 public static string SignInMessage {get; private set;} = "";
 public static User? CurrentUser => DataService.Data.Users.FirstOrDefault(u=>u.Id==_currentId && u.IsActive && !u.IsDeleted);
 public static void Logout()=>_currentId=null;
 public static string Hash(string password) {
  byte[] salt=RandomNumberGenerator.GetBytes(16);
  byte[] hash=Rfc2898DeriveBytes.Pbkdf2(password,salt,600000,HashAlgorithmName.SHA256,32);
  return $"600000.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
 }
 public static bool Verify(string value,string hash) {
  try { var p=hash.Split('.'); if(p.Length!=3 || !int.TryParse(p[0],out int rounds) || rounds<100000 || rounds>2000000)return false;
   return CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(value,Convert.FromBase64String(p[1]),rounds,HashAlgorithmName.SHA256,32),Convert.FromBase64String(p[2]));
  } catch(FormatException){return false;} catch(ArgumentException){return false;}
 }
 internal static void ValidatePassword(string p) { if(p.Length<10 || p.Length>128 || !p.Any(char.IsLetter) || !p.Any(char.IsDigit)) throw new InvalidOperationException("Use 10-128 characters including a letter and a number."); }
 private static string CodeHash(string c)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(c.Replace("-","").Replace(" ","").ToUpperInvariant())));
 internal static string NewRecovery(User u) { string c=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));u.RecoveryHash=CodeHash(c);return string.Join("-",Enumerable.Range(0,4).Select(i=>c.Substring(i*8,8))); }
 private static void Failed(User u) { u.FailedAttempts++; if(u.FailedAttempts>=5){u.LockedUntilUtc=DateTime.UtcNow.AddMinutes(5);u.FailedAttempts=0;} }
 private static bool Locked(User u)=>u.LockedUntilUtc>DateTime.UtcNow;
 public static bool Login(string username,string password) {
  SignInMessage="Incorrect username or password, or account unavailable. Use recovery or ask your administrator.\nاسم المستخدم أو كلمة المرور غير صحيحة، أو الحساب غير متاح. استخدم الاستعادة أو تواصل مع المشرف.";
  Logout();var u=DataService.Data.Users.FirstOrDefault(x=>x.Username.Equals(username.Trim(),StringComparison.OrdinalIgnoreCase));
  if(u is null || !u.IsActive || u.IsDeleted)return false;
  if(Locked(u)){SignInMessage=$"Account temporarily locked. Try again in {Math.Max(1,(int)Math.Ceiling((u.LockedUntilUtc!.Value-DateTime.UtcNow).TotalMinutes))} minute(s).\nالحساب مقفل مؤقتًا بسبب المحاولات السابقة. انتظر حتى انتهاء المدة ثم حاول مجددًا.";return false;}
  bool ok=Verify(password,u.PasswordHash);
  DataService.Mutate(()=>{if(!ok)Failed(u);else{u.FailedAttempts=0;u.LockedUntilUtc=null;}});
  if(ok){_currentId=u.Id;SignInMessage="";}else if(Locked(u))SignInMessage="Too many attempts. Wait 5 minutes before trying again.\nمحاولات كثيرة. انتظر ٥ دقائق قبل المحاولة مجددًا.";return ok;
 }
 public static string Setup(string name,string username,string password) {
  if(DataService.Data.Users.Any())throw new InvalidOperationException("Setup already completed.");
  ValidatePassword(password);DataService.CheckIdentity(name,username);string code="";
  DataService.Mutate(()=>{var u=new User{Id=DataService.Data.NextUserId++,FullName=name.Trim(),Username=username.Trim(),Role=UserRole.Admin,PasswordHash=Hash(password)};code=NewRecovery(u);DataService.Data.Users.Add(u);DataService.Log("Setup",null,"Administrator created",u);});return code;
 }
 public static string ChangePassword(string oldPassword,string newPassword) {
  var u=CurrentUser??throw new InvalidOperationException("Sign in again.");
  if(!Verify(oldPassword,u.PasswordHash))throw new InvalidOperationException("Current password is incorrect.");
  ValidatePassword(newPassword);if(Verify(newPassword,u.PasswordHash))throw new InvalidOperationException("Choose a different password.");
  string code="";DataService.Mutate(()=>{u.PasswordHash=Hash(newPassword);u.MustChangePassword=false;u.FailedAttempts=0;u.LockedUntilUtc=null;code=NewRecovery(u);DataService.Log("Password changed",null,"Recovery code rotated");});return code;
 }
 public static string Recover(string username,string recoveryCode,string newPassword) {
  ValidatePassword(newPassword);var u=DataService.Data.Users.FirstOrDefault(x=>x.Username.Equals(username.Trim(),StringComparison.OrdinalIgnoreCase));
  if(u is null || !u.IsActive || u.IsDeleted || Locked(u))throw new InvalidOperationException("Recovery unavailable. Verify your details or contact the administrator.");
  bool ok=u.RecoveryHash.Length>0 && CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(CodeHash(recoveryCode)),Encoding.ASCII.GetBytes(u.RecoveryHash));
  if(!ok){DataService.Mutate(()=>Failed(u));throw new InvalidOperationException("Recovery unavailable. Verify your details or contact the administrator.");}
  string code="";DataService.Mutate(()=>{u.PasswordHash=Hash(newPassword);u.MustChangePassword=false;u.FailedAttempts=0;u.LockedUntilUtc=null;code=NewRecovery(u);DataService.Log("Account recovered",null,"Recovery code rotated",u);});return code;
 }
}
