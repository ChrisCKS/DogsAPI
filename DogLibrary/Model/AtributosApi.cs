using System.Text.Json.Serialization;

namespace DogLibrary.Model
{
    public class AtributosApi
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("life")]
        public AlcanceApi Life { get; set; }

        [JsonPropertyName("male_weight")]
        public AlcanceApi maleWeight { get; set; }

        [JsonPropertyName("female_weight")]
        public AlcanceApi femaleWeight { get; set; }


        [JsonPropertyName("hypoallergenic")]
        public bool Hypoallergenic { get; set; }
    }
}
