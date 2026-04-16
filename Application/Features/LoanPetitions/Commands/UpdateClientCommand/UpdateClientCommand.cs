using Application.Constants.Messages;
using Application.Interfaces;
using Application.Specifications.Clients;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Features.Clients.Commands.UpdateClientCommand
{
    public class UpdateClientCommand : IRequest<Response<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string RNC { get; set; }
        public DateOnly BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string? City { get; set; }
        [Required]
        public bool? IsProvider { get; set; }
    }

    public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Client> _repositoryAsync;
        private readonly IMapper _mapper;

        public UpdateClientCommandHandler(IRepositoryAsync<Client> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }

        public async Task<Response<int>> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repositoryAsync.FirstOrDefaultAsync(new ClientByIdSpecification(request.Id, trackingEnabled: true));

            if (entity == null)
            {
                throw new KeyNotFoundException(ResponseMessages.NotFoundById(request.Id));
            }
            else
            {
                entity.Name = request.Name;
                entity.LastName = request.LastName;
                entity.RNC = request.RNC;
                entity.BirthDate = request.BirthDate;
                entity.Phone = request.Phone;
                entity.Email = request.Email;
                entity.Address = request.Address;
                entity.City = request.City;
                entity.IsProvider = request.IsProvider ?? false;

                await _repositoryAsync.UpdateAsync(entity);

                return new Response<int>(entity.Id, ResponseMessages.Updated);
            }
        }
    }
}
