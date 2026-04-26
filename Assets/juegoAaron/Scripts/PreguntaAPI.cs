using System.Collections.Generic;

[System.Serializable]
public class PreguntaAPI
{
    public int question_id;
    public int game_id;
    public string text;
    public string informative_text;
    public string type;
    public string difficulty;
    public List<OpcionAPI> options;
}

[System.Serializable]
public class OpcionAPI
{
    public int option_id;
    public string text;
    public bool is_correct;
}
