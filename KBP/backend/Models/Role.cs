using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KnowledgeBasePortal.Api.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        public ICollection<User> Users { get; set; }
    }
}
