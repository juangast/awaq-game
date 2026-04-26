using System.Collections.Generic;

public class APIQuestionsJuan
{
    public int question_id { get; set; }
    public int game_id { get; set; }
    public string informative_text { get; set; }
    public string question_text { get; set; }
    public string difficulty { get; set; }
    public string type { get; set; }
    public List<APIOptionsJuan> options { get; set; }
}
