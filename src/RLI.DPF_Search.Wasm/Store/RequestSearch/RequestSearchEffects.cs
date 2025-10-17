using System.Net.Http.Json;
using Fluxor;
using RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch.Actions;
using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch
{
    public class RequestSearchEffects(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;

        [EffectMethod]
        public async Task SearchSubmitAsync(RequestSearchSubmitAction action, IDispatcher dispatcher)  //rename to LoadDpfRequestsAsync
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Dpf/requests", action.SearchModel);
                response.EnsureSuccessStatusCode();

                var dpfRequests = await response.Content.ReadFromJsonAsync<GetDpfRequests_Response>();
                dispatcher.Dispatch(new SetRequestSearchAction(dpfRequests));
            }
            catch (Exception ex)
            {
                dispatcher.Dispatch(new RequestSearchSubmitFailureAction(ex.Message));
            }
        }
    }
}
