using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Taleem.Domain.Entities.Common;

namespace Taleem.Domain.Entities;

public class Student : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public required string PhoneNumber { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required StudentStatusEnum Status {  get; set; }
    public required Payment Payment { get; set; }

    public required DateTime FinishedTime { get; set; }
    public required DateTime StartedTime { get; set; }

}
