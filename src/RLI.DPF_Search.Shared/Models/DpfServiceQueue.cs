using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfServiceQueue
    {
        public DpfServiceQueue() { }

        public long? ServiceQueueId { get; set; }

        public string? Data1 { get; set; }

        public string? Data2 { get; set; }

        public string? VbComponent { get; set; }

        public string? ResponseText { get; set; }

        public string? CurrentStatus { get; set; }

        public DateTime DateAdded { get; set; }

        public string? AddedBy { get; set; }

        public DateTime DateProcessed { get; set; }

        public string? MachineName { get; set; }

    }
}
