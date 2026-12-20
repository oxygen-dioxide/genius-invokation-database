using System.Collections.Generic;
namespace GenshinDB.Tcg
{
    public class ActionCard : TcgObject
    {
        public bool obtainable;
        public string type;
        public string[] tags;
        public int? relatedCharacterId;
        public List<Cost> playCost;
        public List<Skill> skills = new();
    }
}