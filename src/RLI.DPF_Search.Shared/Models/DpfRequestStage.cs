using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfRequestStage
    {
        public DpfRequestStage() { }

        public long? Stage { get; set; }

        public long? Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public long? SQID { get; set; }

        public string? VBComponentName { get; set; }

        public string? ProcessingLogic { get; set; }
    }
}
