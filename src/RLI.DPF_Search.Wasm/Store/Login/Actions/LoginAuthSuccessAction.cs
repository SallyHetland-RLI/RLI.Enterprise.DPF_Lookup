using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.Login.Actions
{
    public class LoginAuthenticateSuccessAction(UserModel? userModel)
    {
        public UserModel? UserModel { get; } = userModel;
    }
}
