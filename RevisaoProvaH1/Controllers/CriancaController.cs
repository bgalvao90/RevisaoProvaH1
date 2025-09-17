using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RevisaoProvaH1.Models;
using RevisaoProvaH1.Services;

namespace RevisaoProvaH1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CriancaController : ControllerBase
    {
        private readonly ICriancaService _criancaService;
        public CriancaController(ICriancaService criancaService)
        {
            _criancaService = criancaService;
        }

        [HttpGet("Buscar")]
        public ActionResult ObterTodos()
        {
            try
            {
                var criancas = _criancaService.ObterTodos();
                return Ok(criancas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Adicionar")]
        public ActionResult Adicionar([FromBody] Crianca crianca)
        {
            try
            {
                _criancaService.Adicionar(crianca);
                
                return Created(string.Empty, $"{crianca.Nome} enviou sua carta para o bom velhinho!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
