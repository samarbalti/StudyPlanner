namespace SmartStudyManager.API.DTOs.Profile;

public class UpdateProfileDto { public string FirstName { get; set; } = ""; public string LastName { get; set; } = ""; public string Email { get; set; } = ""; public string? NewPassword { get; set; } public string? CurrentPassword { get; set; } }