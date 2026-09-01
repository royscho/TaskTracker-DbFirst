using System;
using System.Collections.Generic;

namespace TaskTracker.Api.Models;

public partial class Comment
{
    public int Id { get; set; }

    public string Text { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int TaskItemId { get; set; }

    public virtual TaskItem TaskItem { get; set; } = null!;
}
