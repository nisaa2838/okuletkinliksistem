using System.ComponentModel.DataAnnotations;

namespace okuletkinliksistem.Models
{
    public class Participant
    {
        public int Id { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        public string Grade { get; set; }

        [Required]
        [EmailAddress]
        public string ParentEmail { get; set; }

        public bool PermissionSigned { get; set; }
    }
}
