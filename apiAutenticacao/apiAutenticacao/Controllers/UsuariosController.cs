using apiAutenticacao.Data;
using apiAutenticacao.Models.DTO;
using ApiAutenticacao.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace apiAutenticacao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {

        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> CadastrarUsuarioAsync([FromBody] CadastroUsuarioDTO dadosUsuario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var usuarioExstente = _context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Email == dadosUsuario.Email);

            if (usuarioExstente == null)
            {
                return BadRequest(new { erro = true, mensagem = "Já existe um usuário cadastrado com o email informado." });
            }

            Usuario usuario = new Usuario
            {
                Nome = dadosUsuario.Nome,
                Email = dadosUsuario.Email,
                Senha = BCrypt.Net.BCrypt.HashPassword(dadosUsuario.Senha),
                ConfirmarSenha = BCrypt.Net.BCrypt.HashPassword(dadosUsuario.ConfirmarSenha)
            };
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return Ok(new
            {

                erro = false,
                mensagem = "Usuário cadastrado com sucesso.",
                usuario = new
                {

                    id = usuario.Id,
                    nome = usuario.Nome,
                    email = usuario.Email
                }

            });

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dadosUsuario)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Usuario? usuarioEncontrado = await _context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Email == dadosUsuario.Email);

            if (usuarioEncontrado != null)
            {
                bool isValidPassword = BCrypt.Net.BCrypt.Verify(dadosUsuario.Senha, usuarioEncontrado.Senha);

                if (isValidPassword)

                {
                    return Ok("Login realizado com sucesso.");

                }

                return Unauthorized("Login não realizado. Email ou senha incorretos");


            }

            return NotFound("Usuario não encontrado!");
        }
    }
}
