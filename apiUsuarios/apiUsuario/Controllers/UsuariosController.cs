using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace apiUsuario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        [HttpGet]
       public IActionResult helloWorld() { return Ok("Hello World"); }

        [HttpPost]
        public IActionResult helloWorldPost([FromBody] String? login)
        {
            if (login == null) 
            {
                return BadRequest("O login não pode ser nulo");
            }

            return Ok($"O login enviado foi {login}");


    //      return Ok(
    //      new {
    //       nome = "Diego",
    //       sobrenome = "Aquila",
    //       email = "diego@diegoaquila.com.br"
    //}); 
}

    }
}
