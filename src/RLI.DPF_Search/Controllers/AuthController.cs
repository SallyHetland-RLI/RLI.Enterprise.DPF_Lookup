using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RLI.Enterprise.DPF_Lookup.Shared.Models;
using System.DirectoryServices.AccountManagement;

namespace RLI.Enterprise.DPF_Lookup.Controllers
{
    [Authorize(Roles = "app-ent-dpflookup-read-only")]
    [Route("api/auth/login")]
    public class AuthController(IClaimsTransformation dpfCurrentContextUserService, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private IClaimsTransformation _claimsTransformation = dpfCurrentContextUserService;

        [HttpGet]
        public UserModel Get()
        {
            using var ctx = new PrincipalContext(ContextType.Domain, "NTHODOMAIN");
            var user = UserPrincipal.FindByIdentity(ctx, _httpContextAccessor.HttpContext.User.Identity.Name);
            var groups = user.GetGroups().ToList();
            var t = groups.Where(t => t.Name == "app-ent-dpflookup-read-only").ToList();

            return new UserModel(user.Name, user.EmailAddress, user.DisplayName, false);
        }
    }
}
