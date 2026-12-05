namespace MaintenanceRequestManager.Models;
public enum TicketStatus { New, InProgress, Resolved, Closed }
public enum TicketPriority { Low, Medium, High, Urgent }
public sealed class MaintenanceTicket {
 public int Id { get; set; }
 public string Title { get; set; } = "";
 public string Description { get; set; } = "";
 public string Category { get; set; } = "Other";
 public string Location { get; set; } = "";
 public TicketPriority Priority { get; set; }
 public TicketStatus Status { get; set; } = TicketStatus.New;
 public int CreatedByUserId { get; set; }
 public string CreatedByName { get; set; } = "";
 public string AssignedTo { get; set; } = "Not assigned";
 public int? AssignedToUserId { get; set; }
 public DateTime CreatedAt { get; set; } = DateTime.Now;
 public DateTime UpdatedAt { get; set; } = DateTime.Now;
 public DateTime? DueDate { get; set; }
 public string AdminNotes { get; set; } = "";
 public bool IsArchived { get; set; }
 public List<TicketComment> Comments { get; set; } = [];
}
public sealed class TicketComment {
 public DateTime AtUtc { get; set; } = DateTime.UtcNow;
 public string Author { get; set; } = "";
 public string Text { get; set; } = "";
}
