using AutoMapper;
using DesafioAPI.Domain.DTO;

namespace DesafioAPI.Application.Services.AutoMapper
{
    public class ClienteProfile : Profile
    {
        public ClienteProfile()
        {
            CreateMap<Domain.Entidades.Clientes, ClienteDTO>();
            CreateMap<ClienteDTO, Domain.Entidades.Clientes>();
        }
    }
}
