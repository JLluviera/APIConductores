using APIConductores.DTOs;
using Microsoft.AspNetCore.Mvc;
using APIConductores.Models;
using APIConductores.Data;
using APIConductores.Services;

namespace APIConductores.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class capturaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public capturaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Post([FromBody] CapturaDTO captura)
        {
            if (captura == null)
            {
                return BadRequest("Captura nula");
            }

            if (captura.matricula == null)
            {
                return BadRequest("Matricula nula");
            }

            int velocidad;

            if (!int.TryParse(captura.velocidad, out velocidad)) 
            {
                return BadRequest("Velocidad invalida");
            }

            int puntosCorrespondientes = ServicioCalculos.CalcularPuntos(velocidad, captura.zona);

            if(puntosCorrespondientes == -1)
            {
                return BadRequest("Zona incorrecta");
            }

            Registro? reg = _context.Registros.FirstOrDefault(p => p.Matricula == captura.matricula);

            if (reg == null)
            {
                Registro regNuevo = new Registro();

                regNuevo.Matricula = captura.matricula;
                regNuevo.Puntos = puntosCorrespondientes;

                _context.Registros.Add(regNuevo);
                _context.SaveChanges();

                return Ok(regNuevo);
            };

            reg.Puntos += puntosCorrespondientes;
            _context.SaveChanges();

            return Ok(reg);
        }

        [Route("/matriculas")]
        [HttpGet]
        public IActionResult Get (string matricula)
        {
            Registro? reg = _context.Registros.FirstOrDefault(r => r.Matricula == matricula);

            if (reg == null)
            { return NotFound(); }

            RespuestaMatDTO resp = new RespuestaMatDTO();

            resp.matricula = matricula;
            resp.puntos = reg.Puntos;

            return Ok(resp);
        }
    }
}
