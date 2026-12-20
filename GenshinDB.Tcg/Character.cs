using System.Linq;

namespace GenshinDB.Tcg
{
    public class Character: TcgObject
    {
        public bool obtainable;
        public int? shareId;
        public string[] tags;
        public Skill[] skills;
        public int hp;
        public int maxenergy;
    }
}