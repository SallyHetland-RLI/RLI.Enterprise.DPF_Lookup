namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch.Actions
{
    public class RequestSearchSubmitFailureAction
    {
        public string ErrorMessage { get; }
        public RequestSearchSubmitFailureAction(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }
    }
}
