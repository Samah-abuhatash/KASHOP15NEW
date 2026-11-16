using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaSHop.DAL.models
{
    public class Brands: AuditableEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }
        public bool Status { get; set; }
    }
}
