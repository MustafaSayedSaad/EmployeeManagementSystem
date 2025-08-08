using Domain.Dtos;
using Domain.SD.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.EmployeeManagement.Dtos
{
    public class EmployeeByIdDomainDto
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = default!;
        public EmployeeStatus Status { get; set; }
        public DateOnly HireDate { get; set; }
    }
}
