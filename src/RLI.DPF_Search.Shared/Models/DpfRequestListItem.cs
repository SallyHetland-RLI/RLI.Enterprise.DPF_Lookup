using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfRequestListItem
    {
        public DpfRequestListItem() { }
        public long? RequestId { get; set; }
        public string? PolicyNumber { get; set; }
        public DateTime DateSubmitted { get; set; }
        public long? ServiceQueueId { get; set; }
    }
}
