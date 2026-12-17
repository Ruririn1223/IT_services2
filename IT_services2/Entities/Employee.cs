using IT_services2.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Entities
{
    public class Employee
    {
        protected Employee() { }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected internal set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; protected internal set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; protected internal set; }

        public Position Position { get; protected internal set; }

        [MaxLength(255)]
        public string Email { get; protected internal set; }

        public virtual ICollection<Contract> Contracts { get; protected internal set; } = new List<Contract>();

        private Employee(int id, string firstName, string lastName, Position position, string email)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Position = position;
            Email = email;
        }

        public static Employee Create(int id, string firstName, string lastName, Position position, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentNullException(nameof(firstName));
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentNullException(nameof(lastName));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(nameof(email));

            return new Employee(id, firstName, lastName, position, email);
        }
    }
}
