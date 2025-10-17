using System.Net.Http.Json;
using Fluxor;
using RLI.Enterprise.DPF_Lookup.Wasm.Store.Login.Actions;
using RLI.Enterprise.DPF_Lookup.Shared.Models;
using static RLI.Enterprise.DPF_Lookup.Wasm.Store.Login.Actions.LoginAuthFailureAction;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.Login
{
    public class LoginAuthEffects(HttpClient http)
    {
        private readonly HttpClient _http = http;

        [EffectMethod(typeof(LoginAuthAction))]
        public async Task LoginAuthenticateAsync(IDispatcher dispatcher)
        {
            try
            {
                var userModel = await _http.GetFromJsonAsync<UserModel>("api/auth/login");
                dispatcher.Dispatch(new LoginAuthenticateSuccessAction(userModel ?? new (null, null, null, false)));
            }
            catch (Exception ex)
            {
                dispatcher.Dispatch(new LoginAuthenticateFailureAction(ex.Message));
            }
        }
    }
}

