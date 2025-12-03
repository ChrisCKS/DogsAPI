using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DogLibrary.Model
{
    public class DogApiResponse
    {
        [JsonPropertyName("data")]
        public DadosApi Data { get; set; }
    }
}
