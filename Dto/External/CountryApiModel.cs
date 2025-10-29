using CountryExchangeAPI.Dto.External;

namespace CountryExchangeAPI.Dto.External
{
    public class CountryApiModel
    {
        public NameInfo Name { get; set; } = new NameInfo();
        public List<string>? Capital { get; set; }
        public string Region { get; set; } = string.Empty;
        public long Population { get; set; }
        public Dictionary<string, Currency>? Currencies { get; set; }
        public Flags Flags { get; set; } = new Flags();
    }
}
