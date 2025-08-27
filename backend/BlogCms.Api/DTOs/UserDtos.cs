using System.ComponentModel.DataAnnotations;

namespace BlogCms.Api.DTOs
{
	public class UserSummary
	{
		public int Id { get; set; }
		public string Email { get; set; } = string.Empty;
		public string Username { get; set; } = string.Empty;
		public bool IsActive { get; set; }
		public string Role { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
	}

	public class SetActiveRequest
	{
		public bool IsActive { get; set; }
	}
}
