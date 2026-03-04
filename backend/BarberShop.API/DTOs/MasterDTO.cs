namespace BarberShop.API.DTOs;

public class MasterDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public bool IsActive { get; set; }
    public List<int> ServiceIds { get; set; } = new();
}

public class CreateMasterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Skills { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public List<int>? ServiceIds { get; set; }
}

public class UpdateMasterDto
{
    public string? Specialization { get; set; }
    public string? Bio { get; set; }
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Skills { get; set; }
    public int? ExperienceYears { get; set; }
    public bool? IsActive { get; set; }
    public List<int>? ServiceIds { get; set; }
}



