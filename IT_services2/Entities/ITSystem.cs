using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Entities
{
    public class ITSystem
    {
        protected ITSystem() { }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected internal set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; protected internal set; }

        public string Description { get; protected internal set; }

        [Required]
        public int OrganizationId { get; protected internal set; }

        [ForeignKey(nameof(OrganizationId))]
        public virtual Organization Organization { get; protected internal set; }
        public virtual ICollection<Contract_System> ContractSystems { get; protected internal set; } = new List<Contract_System>();

        private ITSystem(int id, string name, string description, int organizationId)
        {
            Id = id;
            Name = name;
            Description = description ?? string.Empty;
            OrganizationId = organizationId;
        }

        public static ITSystem Create(int id, string name, string description, int organizationId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));
            if (organizationId <= 0)
                throw new ArgumentException("ID организации должен быть положительным.", nameof(organizationId));

            return new ITSystem(id, name, description, organizationId);
        }
    }
}
