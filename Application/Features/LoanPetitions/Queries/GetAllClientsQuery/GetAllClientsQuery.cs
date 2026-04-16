using Application.Features.Clients.Queries.GetAllClientsQuery.DTOs;
using Application.Interfaces;
using Application.Specifications.Clients;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clients.Queries.GetAllClientsQuery
{
    public class GetAllClientsQuery : IRequest<PagedResponse<List<GetAllClientsQuery_ClientDto>>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string RNC { get; set; }
    }

    public class GetAllClientsQueryHandler : IRequestHandler<GetAllClientsQuery, PagedResponse<List<GetAllClientsQuery_ClientDto>>>
    {
        private readonly IRepositoryAsync<Client> _repositoryAsync;
        private readonly IMapper _mapper;

        public GetAllClientsQueryHandler(IRepositoryAsync<Client> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }

        public async Task<PagedResponse<List<GetAllClientsQuery_ClientDto>>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            var list = await _repositoryAsync.ListAsync(new PagedClientsSpecification(request.PageSize, request.PageNumber, request.Name, request.LastName, request.RNC, trackingEnabled: false));
            var data = _mapper.Map<List<GetAllClientsQuery_ClientDto>>(list);

            return new PagedResponse<List<GetAllClientsQuery_ClientDto>>(data, request.PageNumber, request.PageSize);
        }
    }
}
