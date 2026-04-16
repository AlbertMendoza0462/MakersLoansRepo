using Application.Constants.Messages;
using Application.Interfaces;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Features.LoanPetitions.Commands.CreateLoanPetitionCommand
{
    public class CreateLoanPetitionCommand : IRequest<Response<int>>
    {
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
    public class CreateLoanPetitionCommandHandler : IRequestHandler<CreateLoanPetitionCommand, Response<int>>
    {
        private readonly IRepositoryAsync<LoanPetition> _repositoryAsync;
        private readonly IMapper _mapper;

        public CreateLoanPetitionCommandHandler(IRepositoryAsync<LoanPetition> repositoryAsync, IMapper mapper)
        {
            _repositoryAsync = repositoryAsync;
            _mapper = mapper;
        }

        public async Task<Response<int>> Handle(CreateLoanPetitionCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<LoanPetition>(request);
            var data = await _repositoryAsync.AddAsync(entity);

            return new Response<int>(data.Id, ResponseMessages.Created);
        }
    }
}
