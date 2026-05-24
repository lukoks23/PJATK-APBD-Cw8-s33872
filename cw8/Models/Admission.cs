using System;

namespace cw8.Models;

public partial class Admission
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime DischargeDate { get; set; }
    public string PatientPesel { get; set; }
    public int WardId { get; set; }
}