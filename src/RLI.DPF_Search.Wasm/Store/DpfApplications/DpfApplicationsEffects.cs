using System.Net.Http.Json;
using Fluxor;
using RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications.Actions;
using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications
{
    public class DpfApplicationsEffects(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;

        [EffectMethod(typeof(LoadDpfApplicationsAction))]
        public async Task LoadDpfApplicationsAsync(IDispatcher dispatcher)
        {
            try
            {
                var dpfApplications = await _httpClient.GetFromJsonAsync<GetDpfApplications_Response>("api/Dpf/applications");
                dispatcher.Dispatch(new LoadDpfApplicationsSuccessAction(dpfApplications ?? new()));
            }
            catch (Exception ex)
            {
                dispatcher.Dispatch(new LoadDpfApplicationsFailureAction(ex.Message));
            }
        }
    }
}
