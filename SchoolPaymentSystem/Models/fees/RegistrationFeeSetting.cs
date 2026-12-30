using SchoolPaymentSystem.Models.term;

namespace SchoolPaymentSystem.Models.fees;

/// <summary>
/// Admin-configured registration fee amount for an academic year.
/// Charged once for Grade 7 students.
/// </summary>
public class RegistrationFeeSetting
{
    public int     Id             { get; set; }
    public int     AcademicYearId { get; set; }
    public decimal Amount         { get; set; }

    // ── Navigation ──────────────────────────────────────────────────────────
    public AcademicYear AcademicYear { get; set; } = null!;
}
