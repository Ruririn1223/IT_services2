using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Entities
{
    public class Contract_System
    {
        protected Contract_System() { }

        [Key]
        [Column(Order = 0)]
        public int ContractId { get; protected internal set; }

        [Key]
        [Column(Order = 1)]
        public int SystemId { get; protected internal set; }

        [ForeignKey(nameof(ContractId))]
        public virtual Contract Contract { get; protected internal set; }

        [ForeignKey(nameof(SystemId))]
        public virtual ITSystem System { get; protected internal set; }

        private Contract_System(int contractId, int systemId)
        {
            ContractId = contractId;
            SystemId = systemId;
        }

        public static Contract_System Create(int contractId, int systemId)
        {
            if (contractId <= 0)
                throw new ArgumentException("ID договора должен быть положительным.", nameof(contractId));
            if (systemId <= 0)
                throw new ArgumentException("ID системы должен быть положительным.", nameof(systemId));

            return new Contract_System(contractId, systemId);
        }
    }
}
