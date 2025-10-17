using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    public class DpfDocumentArchive
    {
        public DpfDocumentArchive() { }
        public decimal Status { get; set; }
        public decimal? DocumentId { get; set; }
        public string? DocumentLocation { get; set; }
    }
}
