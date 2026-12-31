
using System.ComponentModel.DataAnnotations;

namespace LifeLink.Api.Entities;

// Types of notifications supported by LifeLink
public enum NotificationType
{
    General = 1,
    NewBloodRequest = 2,
    UrgentBloodRequest = 3,
    RequestUpdate = 4,
    DonorMatch = 5,
    DonationUpdate = 6,
    AccountUpdate = 7,
    SystemAlert = 8
}

// Notification processing status
public enum NotificationStatus
{
    Pending = 1,
    Processing = 2,
    Sent = 3,
    Failed = 4
}

// Notification priority
public enum NotificationPriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Urgent = 4
}

// Main notification model
public class Notification
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    // ID of the user receiving this notification
    public Guid RecipientUserId { get; set; }

    // Optional ID of the user who triggered it
    public Guid? SenderUserId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; }
        = NotificationType.General;

    public NotificationPriority Priority { get; set; }
        = NotificationPriority.Normal;

    public NotificationStatus Status { get; set; }
        = NotificationStatus.Pending;

    // Optional related blood request ID
    public Guid? RelatedRequestId { get; set; }

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }

    public DateTime? SentAt { get; set; }

    // Used when retrying failed notifications
    public int RetryCount { get; set; } = 0;

    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }
}

// Stores admin actions for the activity log
public class AdminActivity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AdminUserId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;
}
