using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Entities
{
    public class Organization
    {
        protected Organization() { }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected internal set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; protected internal set; }

        [Required]
        [MaxLength(12)]
        public string INN { get; protected internal set; }

        [MaxLength(500)]
        public string Address { get; protected internal set; }

        [MaxLength(20)]
        public string ContactPhone { get; protected internal set; }

        // Навигационные свойства
        public virtual ICollection<ITSystem> Systems { get; protected internal set; } = new List<ITSystem>();
        public virtual ICollection<Contract> Contracts { get; protected internal set; } = new List<Contract>();

        private Organization(int id, string name, string inn, string address, string contactPhone)
        {
            Id = id;
            Name = name;
            INN = inn;
            Address = address ?? string.Empty;
            ContactPhone = contactPhone ?? string.Empty;
        }

        public static Organization Create(int id, string name, string inn, string address, string contactPhone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name), "Название организации не может быть пустым.");
            if (string.IsNullOrWhiteSpace(inn))
                throw new ArgumentNullException(nameof(inn), "ИНН не может быть пустым.");

            return new Organization(id, name, inn, address, contactPhone);
        }
    }
}
