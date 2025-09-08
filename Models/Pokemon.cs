using System.Collections.Generic;

namespace Taller1.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public Sprites Sprites { get; set; }
        public string Url { get; set; }

        public List<TypeWrapper> Types { get; set; }
        public List<AbilityWrapper> Abilities { get; set; }
    }

    public class TypeWrapper
    {
        public int Slot { get; set; }
        public TypeInfo Type { get; set; }
    }

    public class TypeInfo
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class AbilityWrapper
    {
        public AbilityInfo Ability { get; set; }
        public bool Is_hidden { get; set; }
        public int Slot { get; set; }
    }

    public class AbilityInfo
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }
}
