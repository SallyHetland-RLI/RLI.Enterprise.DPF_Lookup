using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    public class GetDpfApplications_Response
    {
        // returns json in a string 
        public List<DpfApplication>? DpfApplications { get; set; }
    }
}
