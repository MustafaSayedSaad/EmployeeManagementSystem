using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public abstract class AuditableEntity
{
    public Guid Id { get; set; }
    public DateTime? CreatedAtUtc { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? ModifiedAtUtc { get; set; }
    public Guid? ModifiedBy { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public Guid? DeleteBy { get; set; }
    public bool IsDeleted { get; set; }
}
