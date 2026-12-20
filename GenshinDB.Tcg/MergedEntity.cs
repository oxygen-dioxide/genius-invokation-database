namespace GenshinDB.Tcg
{
    public class MergedEntity : TcgObject
    {
        public string type;
        public List<Skill> skills = new();
        public string category;
        public bool hidden;
        public int? shareId;
        public int? relatedCharacterId;
        public string[] tags = Array.Empty<string>();
        public List<Cost> playCost = new();
    }
}
