using Application.Parameters;

namespace Application.Features.Clients.Queries.GetAllClientsQuery
{
    public class GetAllClientsParameters : RequestParameters
    {
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? RNC { get; set; }
    }
}
