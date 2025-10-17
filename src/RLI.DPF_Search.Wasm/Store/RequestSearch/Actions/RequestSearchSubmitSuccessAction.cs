using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch.Actions
{
    public class RequestSearchSubmitSuccessAction(GetDpfRequests_Response dpfRequests)
    {
        public GetDpfRequests_Response DpfRequests { get; } = dpfRequests;
    }
}
