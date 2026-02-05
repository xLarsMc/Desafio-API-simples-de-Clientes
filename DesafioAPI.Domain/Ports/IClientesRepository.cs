using DesafioAPI.Domain.DTO;
using DesafioAPI.Domain.Entidades;

namespace DesafioAPI.Domain.Ports
{
    public interface IClientesRepository
    {
        Task<IEnumerable<Clientes>> GetCliente();
        Task<Clientes?> GetClienteByEmail(string email);
        Task<Clientes> CreateCliente(ClienteDTO cliente);
    }
}
