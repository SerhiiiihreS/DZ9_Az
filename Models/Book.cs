using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Newtonsoft.Json;

namespace DZ9_Az.Models
{
    namespace DZ9_Az.Models
    {
        public class Book
        {
            [JsonProperty("id")]
            public string Id { get; set; } = default!;

            public string Name { get; set; } = default!;

            public string Author { get; set; } = default!;

            public string Publisher { get; set; } = default!;

            public int Year { get; set; }

            public int Pages { get; set; }

            override public string ToString()
            {
                JsonSerializerOptions options = new JsonSerializerOptions()
                {
                    WriteIndented = true,
                };
                return System.Text.Json.JsonSerializer.Serialize(this, options);
            }
        }
    }
}
