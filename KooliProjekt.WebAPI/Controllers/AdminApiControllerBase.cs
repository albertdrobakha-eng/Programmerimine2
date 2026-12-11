using Microsoft.AspNetCore.Authorization;
namespace KooliProjekt.WebAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    public abstract class AdminApiBaseController : ApiControllerBase { }

    // Kept as a compatibility alias for existing derived controllers.
    public abstract class AdminApiControllerBase : AdminApiBaseController { }
}
