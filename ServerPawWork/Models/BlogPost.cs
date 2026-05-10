using System;
using System.Collections.Generic;

namespace ServerPawWork.Models;

public partial class BlogPost
{
    public int PostId { get; set; }

    public string Title { get; set; } = null!;

    public string? Summary { get; set; }

    public string? Category { get; set; }

    public DateOnly PublishedAt { get; set; }

    public bool IsPublished { get; set; }
}
