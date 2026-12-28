using SchoolPaymentSystem.Models.term;

namespace SchoolPaymentSystem.Models.fees;

public class GraduationFeeSetting
{
    public int Id { get; set; }
    public int AcademicYearId { get; set; }
    public string Name { get; set; } = "Graduation Fee";
    public decimal Amount { get; set; }
    public string ApplicableGradeIds { get; set; } = string.Empty;

    public AcademicYear AcademicYear { get; set; } = null!;

    public IReadOnlyList<int> GetApplicableGradeIds() =>
        string.IsNullOrWhiteSpace(ApplicableGradeIds)
            ? []
            : ApplicableGradeIds
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(int.Parse)
                .ToList();

    public void SetApplicableGradeIds(IEnumerable<int> gradeIds) =>
        ApplicableGradeIds = string.Join(',', gradeIds.Distinct().Order());
}