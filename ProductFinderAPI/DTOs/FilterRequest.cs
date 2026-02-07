using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductFinderAPI.DTOs
{
    public class FilterRequest
    {
        public string? Brand { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public Dictionary<string, string>? Attributes { get; set; }
    }
}
