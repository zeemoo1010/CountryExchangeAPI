using System.ComponentModel.DataAnnotations;

namespace CountryExchangeAPI.Dto
{
    public class CreateCountryDto
    {
        [Required]
        public string Name { get; set; } = default!;
        public string? Capital { get; set; }
        public string? Region { get; set; }

        [Required]
        public long Population { get; set; }

        [Required]
        public string CurrencyCode { get; set; } = default!;

        [Required]
        public decimal ExchangeRate { get; set; }

        public string? FlagUrl { get; set; }
    }
}
