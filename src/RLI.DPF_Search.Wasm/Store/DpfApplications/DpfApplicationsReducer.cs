using Fluxor;
using RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications.Actions;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications
{
    public static class DpfApplicationsReducers
    {
        [ReducerMethod]
        public static DpfApplicationsState ReduceLoadAction(DpfApplicationsState state, LoadDpfApplicationsAction action) =>
            state with { IsLoading = true, ErrorMessage = null };

        [ReducerMethod]
        public static DpfApplicationsState ReduceSuccessAction(DpfApplicationsState state, LoadDpfApplicationsSuccessAction action) =>
            state with { IsLoading = false, DpfApplications = action.DpfApplications };

        [ReducerMethod]
        public static DpfApplicationsState ReduceFailureAction(DpfApplicationsState state, LoadDpfApplicationsFailureAction action) =>
            state with { IsLoading = false, ErrorMessage = action.ErrorMessage };
    }
}
