

using System.ComponentModel.DataAnnotations;

namespace CalorieTracker.DTO
{
    public class RegisterUserDTO
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        [MinLength(6)]
        public required string Password { get; set; }
    }
    public class LoginUserDTO
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        public required string Password { get; set; }
    }
    public class ResponseUserDTO
    {
        public required int Id { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
    }
}