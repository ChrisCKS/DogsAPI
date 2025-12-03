using System.Text.Json.Serialization;

namespace DogLibrary.Model
{
    public class AlcanceApi
    {
        [JsonPropertyName("min")]
        public int Min { get; set; }

        [JsonPropertyName("max")]
        public int Max { get; set; }
    }
}
