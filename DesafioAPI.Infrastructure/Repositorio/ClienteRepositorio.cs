using DesafioAPI.Domain.DTO;
using DesafioAPI.Domain.Entidades;
using DesafioAPI.Domain.Ports;
using DesafioAPI.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace DesafioAPI.Infrastructure.Repositorio
{
    public class ClienteRepositorio : IClientesRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepositorio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Clientes?> GetClienteByEmail(string email)
        {
            return await _context.Clientes
                    .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Clientes> CreateCliente(ClienteDTO clienteDto)
        {
            var cliente = new Clientes
            {
                Nome = clienteDto.Nome,
                Email = clienteDto.Email
            };

            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();

            return cliente;
        }

        public async Task<IEnumerable<Clientes>> GetCliente()
        {
            return await _context.Clientes.ToListAsync();
        }
    }
}
