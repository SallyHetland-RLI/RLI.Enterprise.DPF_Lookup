using Fluxor;
using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch
{
    [FeatureState(Name = "RequestSearch")]
    public record RequestSearchState
    {
        public bool Initialized { get; init; }
        public string? RequestId { get; set; }
        public string? PolicyNumber { get; set; }
        public long? ApplicationId { get; set; }
        public string? ServiceQueueId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public GetDpfRequests_Response? DpfRequests { get; init; } = new();
        public string? ErrorMessage { get; init; }
    }
}
