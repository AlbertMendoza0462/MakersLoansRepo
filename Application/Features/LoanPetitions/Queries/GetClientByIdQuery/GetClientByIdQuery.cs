using Application.Constants.Messages;
using Application.Features.Clients.Queries.GetClientByIdQuery.DTOs;
using Application.Interfaces;
using Application.Specifications.Clients;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clients.Queries.GetClientByIdQuery
{
    public class GetClientByIdQuery : IRequest<Response<GetClientByIdQuery_ClientDto>>
    {
        public int Id { get; set; }

        public class GetClientByIdQueryHandler : IRequestHandler<GetClientByIdQuery, Response<GetClientByIdQuery_ClientDto>>
        {
            private readonly IRepositoryAsync<Client> _repositoryAsync;
            private readonly IMapper _mapper;

            public GetClientByIdQueryHandler(IRepositoryAsync<Client> repositoryAsync, IMapper mapper)
            {
                _repositoryAsync = repositoryAsync;
                _mapper = mapper;
            }

            public async Task<Response<GetClientByIdQuery_ClientDto>> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
            {
                var entity = await _repositoryAsync.FirstOrDefaultAsync(new ClientByIdSpecification(request.Id, trackingEnabled: false));

                if (entity == null)
                {
                    throw new KeyNotFoundException(ResponseMessages.NotFoundById(request.Id));
                }
                else
                {
                    var Dto = _mapper.Map<GetClientByIdQuery_ClientDto>(entity);

                    return new Response<GetClientByIdQuery_ClientDto>(Dto);
                }
            }
        }

    }
}
