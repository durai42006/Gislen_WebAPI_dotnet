using System;
using System.Collections.Generic;

namespace Practice.API;

public partial class ToDoSet
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }
}
