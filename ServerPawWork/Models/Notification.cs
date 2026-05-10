using System;
using System.Collections.Generic;

namespace ServerPawWork.Models;

public partial class Notification
{
    public int NotifId { get; set; }

    public int UserId { get; set; }

    public string Icon { get; set; } = null!;

    public string Title { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
