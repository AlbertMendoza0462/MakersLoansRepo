using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LoanPetition : AuditableBaseEntity
    {
        public int Id { get; set; }
        public Guid IdApprover { get; set; }
        public Guid IdPetitioner { get; set; }
        public DateOnly PetitionDate { get; set; }
        public DateOnly ApprovalDate { get; set; }
        public double Amount { get; set; }
        public int Term { get; set; }
    }
}
