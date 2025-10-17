using Fluxor;
using RLI.DPF_Search.Wasm.Store.Counter;
using RLI.Experience.Components;

namespace RLI.DPF_Search.Wasm.Shared
{
    public partial class Navigation : FluxComponentBase<CounterState, Dictionary<string, string>>
    {
        public override Task<Dictionary<string, string>> ConvertStateToModelAsync(IState<CounterState> state, BindReason
            bindReason)
        {
            return Task.FromResult(new Dictionary<string, string>
            {
                {"Home", "/"},
                {"Search", "/search"},
            });
        }
    }
}
