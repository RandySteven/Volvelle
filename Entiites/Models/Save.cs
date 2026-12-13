using System;
using System.Collections.Generic;

public class Save
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Dictionary<string, object> Data { get; set; }
}