namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    public class UserModel(string? name, string? email, string? displayName, bool? isAdministrator)
    {
        public string? Name { get; } = name;
        public string? Email { get; } = email;
        public string? DisplayName { get; } = displayName;
        public bool? IsAdministrator { get; } = isAdministrator;
    }
}
