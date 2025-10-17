namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.DpfApplications.Actions
{
    public class LoadDpfApplicationsFailureAction(string? errorMessage)
    {
        public string? ErrorMessage { get; } = errorMessage ?? "An unknown error occurred.";
    }
}
