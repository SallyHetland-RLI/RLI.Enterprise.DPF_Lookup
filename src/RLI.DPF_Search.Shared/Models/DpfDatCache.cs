using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfDatCache
    {
        public DpfDatCache() { }

        public string? Application { get; set; }

        public string? PolicyNumber { get; set; }

        public long EndorsementNumber { get; set; }

        public long RequestID { get; set; }

        public DateTime DateAdded { get; set; }

        public string? AddedBy { get; set; }

        public string? Dat { get; set; }

        public string? PartialDat { get; set; }

        public DateTime EffectiveDate { get; set; }

    }
}
