/*using DogsAPI.Dog.Service;
using Microsoft.AspNetCore.Mvc;

namespace DogsAPI.Dog.Controller
{
    [ApiController]
    [Route("/api/[controller]")]

    public class DogController : ControllerBase
    {
        private readonly DogService _dogService;

        public DogController(DogService dogService) 
        {
            _dogService = dogService;
        }

        [HttpGet]
        public async Task<ActionResult<Cachorro>> GetAllDog() 
        {
            return Ok();
        }
    }
}*/
