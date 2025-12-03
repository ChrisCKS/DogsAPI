using AdocaoAPI.Repository;
using DogLibrary.Model;
using System.Text.Json;

namespace DogsAPI.AdocaoAPI.Service
{
    public class AdocaoService
    {
        private readonly HttpClient _client;
        private readonly AdocaoRepository _adocaoRepository;
        //private readonly JsonSerializerOptions _options =
        //new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        public AdocaoService(HttpClient client, AdocaoRepository adocaoRepository)
        {
            _client = client;
            _adocaoRepository = adocaoRepository;
        }

        public async Task<DoacaoResponseDTO> BuscarRacaApi(string id)
        {
            //chamada para a API externa
            var response = await _client.GetAsync($"breeds/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            //Le o conteudo da resposta como string
            var json = await response.Content.ReadAsStringAsync();

            // Desserializa o JSON para o objeto DogApiResponse
            var dadosApi = JsonSerializer.Deserialize<DogApiResponse>(json);

            if (dadosApi?.Data == null)
                return null;

            // Mapeia os dados da Api para o DTO
            var dto = new DoacaoResponseDTO
            {
                Id = dadosApi.Data.Id.ToString(),
                Tipo = dadosApi.Data.Tipo,
                Name = dadosApi.Data.Atributos.Name,

                LifeMin = dadosApi.Data.Atributos.Life.Min,
                LifeMax = dadosApi.Data.Atributos.Life.Max,

                MaleWeightMin = dadosApi.Data.Atributos.maleWeight.Min,
                MaleWeightMax = dadosApi.Data.Atributos.maleWeight.Max,

                FemaleWeightMin = dadosApi.Data.Atributos.femaleWeight.Min,
                FemaleWeightMax = dadosApi.Data.Atributos.femaleWeight.Max
            };

            // Insiro no banco
            await _adocaoRepository.InsertRaca(dto);

            return dto;
        }
    }
}
