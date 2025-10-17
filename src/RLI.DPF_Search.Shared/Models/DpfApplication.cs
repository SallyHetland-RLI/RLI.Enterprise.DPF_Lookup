using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfApplication
    {
        public long? ApplicationId { get; set; }
        public string? ApplicationName { get; set; }
        public string DisplayDescription => $"{ApplicationName}({ApplicationId})".Trim();
    }
}
