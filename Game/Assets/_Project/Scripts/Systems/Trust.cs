using System.Collections.Generic;

// Trust of each NPC, 0 to 10, stored in DialogueVariables as "trust_<npc>" (trust_hanh, trust_bao...).
// Hanh's is called "Thiện cảm" in the game: she starts in the middle so both a gain and a loss show.
// The others start at 0: Bao and Tuan only open up once Chau earns it (HT09 checks trust_tuan < 2).
public static class Trust
{
    public const int Min = 0;
    public const int Max = 10;
    const string Prefix = "trust_";

    class Npc
    {
        public string name;
        public string label;
        public int start;
    }

    static readonly Dictionary<string, Npc> npcs = new Dictionary<string, Npc>
    {
        { "hanh", new Npc { name = "Hạnh", label = "Thiện cảm", start = 5 } },
        { "bao", new Npc { name = "Bảo", label = "Tin tưởng", start = 0 } },
        { "tuan", new Npc { name = "Tuấn", label = "Tin tưởng", start = 0 } },
        { "ngo", new Npc { name = "Bà Ngô", label = "Tin tưởng", start = 0 } },
    };

    public static bool IsTrust(string variable) => variable.StartsWith(Prefix);

    public static int StartValue(string variable) => Find(variable)?.start ?? 0;

    // "Hạnh" -> "trust_hanh"; null for a speaker with no trust (Châu, narration, extras).
    public static string VariableOf(string speaker)
    {
        foreach (KeyValuePair<string, Npc> entry in npcs)
            if (entry.Value.name == speaker)
                return Prefix + entry.Key;
        return null;
    }

    // "trust_hanh" -> "Thiện cảm · Hạnh"
    public static string Title(string variable)
    {
        Npc npc = Find(variable);
        if (npc != null)
            return npc.label + " · " + npc.name;
        return "Tin tưởng · " + variable.Substring(Prefix.Length);
    }

    static Npc Find(string variable)
    {
        if (!IsTrust(variable))
            return null;
        npcs.TryGetValue(variable.Substring(Prefix.Length), out Npc npc);
        return npc;
    }
}
