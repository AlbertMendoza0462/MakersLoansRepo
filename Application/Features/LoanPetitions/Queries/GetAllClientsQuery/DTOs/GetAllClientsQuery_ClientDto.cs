namespace Application.Features.Clients.Queries.GetAllClientsQuery.DTOs
{
    public class GetAllClientsQuery_ClientDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string RNC { get; set; }
        public DateOnly BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string? City { get; set; }
        public bool IsProvider { get; set; }
    }
}
