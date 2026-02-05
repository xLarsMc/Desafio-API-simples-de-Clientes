using DesafioAPI.Domain.DTO;
using DesafioAPI.Domain.Entidades;
using DesafioAPI.Domain.Responses;

namespace DesafioAPI.Application.ManagerPorts
{
    public interface IClienteManager
    {
        Task<ClientesResponse> CreateCliente(ClienteDTO clienteRequest);
        Task<ClientesResponse> GetCliente();
    }
}
