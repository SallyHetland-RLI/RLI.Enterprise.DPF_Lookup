using RLI.Enterprise.DPF_Lookup.Wasm.Models.RequestSearch;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch.Actions
{
    public class RequestSearchSubmitAction(RequestSearchModel searchModel)
    {
        public RequestSearchModel SearchModel { get; } = searchModel;
    }
}
