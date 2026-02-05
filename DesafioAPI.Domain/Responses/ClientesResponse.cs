using DesafioAPI.Domain.DTO;

namespace DesafioAPI.Domain.Responses
{
    public class ClientesResponse : Response
    {
        public IEnumerable<ClienteDTO> Data { get; set; } = new List<ClienteDTO>();
    }
}