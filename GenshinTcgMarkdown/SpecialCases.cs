namespace GenshinTcgMarkdown
{
    public class SpecialCases
    {
        public List<int> KeywordIdMappingIgnores { get; set; }
        public List<DerivativeOverride> DerivativeOverrides { get; set; } = new();
    }

    public class DerivativeOverride
    {
        public int Object { get; set; }
        public List<int> Derivatives { get; set; } = new();
    }
}
