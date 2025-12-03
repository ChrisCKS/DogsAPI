using System.Text.Json.Serialization;

namespace DogLibrary.Model
{
    public class DadosApi
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("type")]
        public string Tipo { get; set; }

        [JsonPropertyName("attributes")]
        public AtributosApi Atributos { get; set; }

    }
}
