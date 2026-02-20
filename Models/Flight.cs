using System;
using System.ComponentModel.DataAnnotations;

namespace FlightApp.Models
{
    public class Flight
    {
        [Key]
        [Required]
        public string FlightNumber { get; set; } = string.Empty;
        [Required]
        public string From { get; set; } = string.Empty;

        [Required]
        public string To { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Required]
        public DateTime Date { get; set; }

        [Range(1, 10000)]
        [DataType(DataType.Currency)]
        [Required]
        public decimal Price { get; set; }

        public string Slug =>
    (FlightNumber + "-" + From + "-" + To)
        .ToLower()
        .Replace(" ", "-");
           
    }
}

