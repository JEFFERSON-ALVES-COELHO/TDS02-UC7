using ClienteAPI.Data;
using ClienteAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClienteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClintesController : ControllerBase
    {
        private readonly AppDbContext _context;

       
        public ClintesController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetUsuarios() { 
        
        List<Cliente> listaClientes = await _context.Clientes.ToListAsync();

            return Ok(listaClientes);

        }

        [HttpPost]
        public async Task<IActionResult> CreateCliente([FromBody] Cliente cliente) {

            _context.Clientes.Add(cliente);
          int result =  await _context.SaveChangesAsync();

            if (result == 1)
            {
                return Ok("Usuario criado com sucesso");
            } 
            return BadRequest("Cliente não cadastrado");
        
        }
    }
}
