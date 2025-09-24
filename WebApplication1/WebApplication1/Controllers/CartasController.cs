using Microsoft.AspNetCore.Mvc;
using CartasPapaiNoelAPI.Models;
using CartasPapaiNoelAPI.Repositories;

namespace CartasPapaiNoelAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartasController : ControllerBase
    {
        private readonly ICartaRepository _cartaRepository;

        public CartasController(ICartaRepository cartaRepository)
        {
            _cartaRepository = cartaRepository;
        }

        [HttpPost]
        public IActionResult EnviarCarta([FromBody] CartaModel carta)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _cartaRepository.AdicionarCarta(carta);
            return Ok(new { mensagem = "Carta enviada com sucesso!" });
        }

        [HttpGet]
        public IActionResult ListarCartas()
        {
            var cartas = _cartaRepository.ObterTodasCartas();
            return Ok(cartas);
        }
    }
}
