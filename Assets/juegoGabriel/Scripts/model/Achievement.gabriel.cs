using System;

public class Achievement {
    public int Achievement_Id {get; set;}
    public int Points {get; set;}
    public string Image_Url { get; set; }
    public string Name {get; set;}
    public string Description {get; set;} 
    public DateTime? UnlockedAt {get; set;}
}