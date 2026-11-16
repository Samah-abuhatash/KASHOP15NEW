using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaSHop.DAL.models
{
    public  class AuditableEntity
    {
        public DateTime CreatedAt { get; set; }
        public string CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedById { get; set; }
        public ApplicationUser? UpdatedBy { get; set; }
    }
}
