using System;
using System.Collections.Generic;

namespace CheckProject1.API;

public partial class ToDo
{
    public int ToDoId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int UserId { get; set; }

    public bool? IsCompleted { get; set; }

    public virtual User User { get; set; } = null!;
}
