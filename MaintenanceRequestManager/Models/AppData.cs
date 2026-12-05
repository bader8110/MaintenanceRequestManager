namespace MaintenanceRequestManager.Models;
public sealed class AppData {
 public int Version { get; set; } = 4;
 public int NextUserId { get; set; } = 1;
 public int NextTicketId { get; set; } = 1001;
 public List<User> Users { get; set; } = [];
 public List<MaintenanceTicket> Tickets { get; set; } = [];
 public List<Activity> Activities { get; set; } = [];
}
public sealed class Activity {
 public DateTime AtUtc { get; set; } = DateTime.UtcNow;
 public int ActorId { get; set; }
 public string Actor { get; set; } = "";
 public int? TicketId { get; set; }
 public string Action { get; set; } = "";
 public string Details { get; set; } = "";
}
