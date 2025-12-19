using System;
using System.Collections.Generic;

namespace WebAPI.DataAccess
{
    public partial class ProduceInError
    {
        public Guid Id { get; set; }
        public Guid? ProduceInId { get; set; }
        public Guid? ProduceInstructionId { get; set; }
        public Guid? ErrorId { get; set; }
        public Guid? ProductErrorId { get; set; }
        public Guid? ProductNgId { get; set; }
        public decimal? Quantity { get; set; }

        public virtual MasterError Error { get; set; }
        public virtual ProduceIn ProduceIn { get; set; }
        public virtual ProduceInstruction ProduceInstruction { get; set; }
        public virtual MasterItem ProductError { get; set; }
        public virtual MasterItem ProductNg { get; set; }
    }
}
