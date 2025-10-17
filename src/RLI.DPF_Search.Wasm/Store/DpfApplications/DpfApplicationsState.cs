using Fluxor;
using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications
{
    [FeatureState(Name = "DpfApplications")]
    public record DpfApplicationsState
    {
        public bool IsLoading { get; init; }
        public GetDpfApplications_Response? DpfApplications { get; init; } = new();
        public string? ErrorMessage { get; init; }  
    }
}
