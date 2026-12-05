using System.Text.Json.Serialization;
namespace MaintenanceRequestManager.Models;
public enum UserRole { User, Admin, Technician }
public sealed class User {
 public int Id { get; set; }
 public string FullName { get; set; } = "";
 public string Username { get; set; } = "";
 [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? Password { get; set; }
 public string PasswordHash { get; set; } = "";
 public string RecoveryHash { get; set; } = "";
 public UserRole Role { get; set; }
 public bool IsActive { get; set; } = true;
 public bool IsDeleted { get; set; }
 public bool MustChangePassword { get; set; }
 public int FailedAttempts { get; set; }
 public DateTime? LockedUntilUtc { get; set; }
}
