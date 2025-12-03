using AdocaoAPI.Repository;
using DogsAPI.AdocaoAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DogsAPI.AdocaoAPI.Controller
{
    [ApiController]
    [Route("/api/[controller]")]

    public class AdocaoController : ControllerBase
    {
        private AdocaoService _adocaoService;
        private readonly AdocaoRepository _adocaoRepository;

        public AdocaoController(AdocaoService adocaoService, AdocaoRepository adocaoRepository) 
        {
            _adocaoService = adocaoService;
            _adocaoRepository = adocaoRepository;
        }

        //Buscar da API externa e salvar no banco
        [HttpGet("sincronizar/{id}")]
        public async Task<IActionResult> Sincronizar(string id)
        {
            var raca = await _adocaoService.BuscarRacaApi(id);

            if (raca == null)
                return NotFound("Raça não encontrada na API externa.");

            return Ok(raca);
        }

        //Listar raças salvas no banco
        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var lista = await _adocaoRepository.ListarRacas();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Buscar(string id)
        {
            var idRaca = await _adocaoRepository.BuscaRacaId(id);

            if (idRaca is null)
                return NotFound("Raça não encontrada");

            return Ok(idRaca);
        }
    }
}
