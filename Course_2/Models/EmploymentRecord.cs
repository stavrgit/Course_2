using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class EmploymentRecord
{
    public int Id { get; set; }

    public int? IdProfession { get; set; }

    public int? IdSpecialization { get; set; }

    public int? IdPost { get; set; }

    public int? IdQualification { get; set; }

    public int? IdWorkplace { get; set; }

    public DateOnly HireDate { get; set; }

    public DateOnly? TerminationDate { get; set; }

    public DateOnly? TransferDate { get; set; }

    public int? IdWorker { get; set; }

    public virtual Post? IdPostNavigation { get; set; }

    public virtual Profession? IdProfessionNavigation { get; set; }

    public virtual Qualification? IdQualificationNavigation { get; set; }

    public virtual Specialization? IdSpecializationNavigation { get; set; }

    public virtual Worker? IdWorkerNavigation { get; set; }

    public virtual Workplace? IdWorkplaceNavigation { get; set; }
}
