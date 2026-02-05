using AutoMapper;
using DesafioAPI.Application.ManagerPorts;
using DesafioAPI.Domain.DTO;
using DesafioAPI.Domain.Ports;
using DesafioAPI.Domain.Responses;
using System.ComponentModel.DataAnnotations;

namespace DesafioAPI.Application.Clientes
{
    public class ClienteManager : IClienteManager
    {
        private readonly IClientesRepository _clienteRepository;
        private readonly IMapper _mapper;

        public ClienteManager(IClientesRepository clienteRepository, IMapper mapper)
        {
            _clienteRepository = clienteRepository;
            _mapper = mapper;
        }
        public async Task<ClientesResponse> CreateCliente(ClienteDTO clienteRequest)
        {
            if(string.IsNullOrWhiteSpace(clienteRequest.Email) || string.IsNullOrWhiteSpace(clienteRequest.Nome))
                return new ClientesResponse
                {
                    Sucess = false,
                    Message = "Email e/ou nome são obrigatórios."
                };

            if(!new EmailAddressAttribute().IsValid(clienteRequest.Email))
                return new ClientesResponse
                {
                    Sucess = false,
                    Message = "O formato do email deve ser válido."
                };


            try
            {
                var cliente = await _clienteRepository.GetClienteByEmail(clienteRequest.Email);

                if (cliente != null)
                {
                    return new ClientesResponse
                    {
                        Sucess = false,
                        Message = "Já existe um cliente com esse email"
                    };
                }
                ;

                var clienteCriado = await _clienteRepository.CreateCliente(clienteRequest);

                return new ClientesResponse
                {
                    Sucess = true,
                    Message = "Cliente criado com sucesso",
                    Data = new[] { _mapper.Map<ClienteDTO>(clienteCriado) }
                };

            } catch(Exception ex)
            {
                return new ClientesResponse
                {
                    Sucess = false,
                    Message = "Um erro desconhecido aconteceu! Informe o suporte."
                };
            }
                
        }

        public async Task<ClientesResponse> GetCliente()
        {
            try
            {
                var cliente = await _clienteRepository.GetCliente();

                return new ClientesResponse
                {
                    Sucess = true,
                    Data = _mapper.Map<IEnumerable<ClienteDTO>>(cliente)
                };
            }
            catch(Exception ex)
            {
                return new ClientesResponse
                {
                    Sucess = false,
                    Message = "Um erro desconhecido aconteceu! Informe o suporte."
                };
            }
        }
    }
}
