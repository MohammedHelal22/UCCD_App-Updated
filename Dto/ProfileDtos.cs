using System.ComponentModel.DataAnnotations;

namespace UCCD_App.Dto;

public class StudentProfileDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

public class UpdateStudentProfileDto
{
    [Required]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";
}

public class StudentProfileDetailsDto
{
    public string Education { get; set; } = "";
    public string Skills { get; set; } = "";
    public string Interests { get; set; } = "";
    public string CareerGoal { get; set; } = "";
}

public class CompletedCourseDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public DateOnly? CompletedAt { get; set; }
}
