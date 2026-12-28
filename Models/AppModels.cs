using System.ComponentModel.DataAnnotations;

namespace IsbulNet.Models;

public class AppUser
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    [Required] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class CvProfile
{
    public string UserId { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public string About { get; set; } = "";
    public string Education { get; set; } = "";
    public string Skills { get; set; } = "";
    public string Projects { get; set; } = "";
    public string Experience { get; set; } = "";
    public string Certificates { get; set; } = "";
    public string Template { get; set; } = "modern";
    public string PhotoUrl { get; set; } = "";
}

public class InterviewQuestion
{
    public int Id { get; set; }
    public string Category { get; set; } = "";
    public string Question { get; set; } = "";
    public string SampleAnswer { get; set; } = "";
}

public class Internship
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Company { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string City { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

public class InternshipApplication
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string UserId { get; set; } = "";
    public string InternshipId { get; set; } = "";
    public string Status { get; set; } = "Beklemede";
    public string EmployerNote { get; set; } = "";
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}
