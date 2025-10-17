using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications.Actions
{
    public class LoadDpfApplicationsSuccessAction(GetDpfApplications_Response? dpfApplications)
    {
        public GetDpfApplications_Response? DpfApplications { get; } = dpfApplications;
    }
}
