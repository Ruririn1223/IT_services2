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
    public class Contract
    {
        protected Contract() { }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected internal set; }

        [Required]
        [MaxLength(50)]
        public string Number { get; protected internal set; }

        [Required]
        public DateTime Date { get; protected internal set; }

        [Required]
        public DateTime EndDate { get; protected internal set; }

        [Required]
        [Column(TypeName = "numeric(15,2)")]
        public decimal Amount { get; protected internal set; }

        [Required]
        public int OrganizationId { get; protected internal set; }

        [Required]
        public int EmployeeId { get; protected internal set; }

        public Status Status { get; protected internal set; }

        public Flags Flags { get; protected internal set; }

        // Навигационные свойства
        [ForeignKey(nameof(OrganizationId))]
        public virtual Organization Organization { get; protected internal set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee Employee { get; protected internal set; }

        public virtual ICollection<Contract_System> ContractSystems { get; protected internal set; } = new List<Contract_System>();

        private Contract(int id, string number, DateTime date, DateTime endDate,
            decimal amount, int organizationId, int employeeId,
            Status status, Flags flags)
        {
            Id = id;
            Number = number;
            Date = date;
            EndDate = endDate;
            Amount = amount;
            OrganizationId = organizationId;
            EmployeeId = employeeId;
            Status = status;
            Flags = flags;
        }

        public static Contract Create(int id, string number, DateTime date, DateTime endDate,
            decimal amount, int organizationId, int employeeId,
            Status status, Flags flags)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentNullException(nameof(number));
            if (endDate <= date)
                throw new ArgumentException("Дата окончания должна быть позже даты начала.", nameof(endDate));
            if (amount < 0)
                throw new ArgumentException("Сумма договора не может быть отрицательной.", nameof(amount));
            if (organizationId <= 0)
                throw new ArgumentException("ID организации должен быть положительным.", nameof(organizationId));
            if (employeeId <= 0)
                throw new ArgumentException("ID сотрудника должен быть положительным.", nameof(employeeId));

            return new Contract(id, number, date, endDate, amount,
                organizationId, employeeId, status, flags);
        }
    }
}
