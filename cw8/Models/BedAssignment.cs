using System;

namespace cw8.Models;

public partial class BedAssignment
{
    public int Id { get; set; }
    public string PatientPesel { get; set; }
    public int BedId { get; set; }
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}