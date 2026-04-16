using Application.Constants.Messages;
using Application.Interfaces;
using Application.Specifications.Clients;
using Application.Wrappers;
using AutoMapper;
using Domain.Constants.EntityStatusCodes;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clients.Commands.DeleteClientCommand
{
    public class DeleteClientCommand : IRequest<Response<int>>
    {
        public int Id { get; set; }
    }

    public class DeleteClientCommandHandler : IRequestHandler<DeleteClientCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Client> _repositoryAsync;
        private readonly IMapper _mapper;

        public DeleteClientCommandHandler(IRepositoryAsync<Client> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }

        public async Task<Response<int>> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repositoryAsync.FirstOrDefaultAsync(new ClientByIdSpecification(request.Id, trackingEnabled: true));

            if (entity == null)
            {
                throw new KeyNotFoundException(ResponseMessages.NotFoundById(request.Id));
            }
            else
            {
                entity.Status = ClientStatusCodes.Deleted;
                await _repositoryAsync.UpdateAsync(entity);

                return new Response<int>(entity.Id, ResponseMessages.Deleted);
            }
        }
    }
}
