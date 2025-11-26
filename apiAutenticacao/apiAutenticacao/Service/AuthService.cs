using apiAutenticacao.Data;
using apiAutenticacao.Models.DTO;
using ApiAutenticacao.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apiAutenticacao.Service
{
    public class AuthService
    {
        private readonly AppDbContext _context;


        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        


        public async Task<String> Login( LoginDTO dadosUsuario)
        {                     

            Usuario? usuarioEncontrado = await _context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Email == dadosUsuario.Email);

            if (usuarioEncontrado != null)
            {
                bool isValidPassword = BCrypt.Net.BCrypt.Verify(dadosUsuario.Senha, usuarioEncontrado.Senha);

                if (isValidPassword)

                {
                    return "Login realizado com sucesso.";

                }

                return "Login não realizado. Email ou senha incorretos";


            }

            return "Usuario não encontrado!";
        }

    }
}
