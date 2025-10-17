namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.Login.Actions
{
    public class LoginAuthFailureAction
    {
        public class LoginAuthenticateFailureAction(string? errorMessage)
        {
            public string? ErrorMessage { get; } = errorMessage ?? "An unknown error occurred.";
        }
    }
}
