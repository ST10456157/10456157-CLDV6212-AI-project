using System.ComponentModel.DataAnnotations;

namespace _10456157_CLDV6212_AI_project.Models
{
    public class Profile
    {
        // Optional client-side generated Id
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; }

        [Range(0, 120)]
        public int Age { get; set; }

    }
}
