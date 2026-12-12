using Microsoft.AspNetCore.Authorization;

namespace KooliProjekt.WebAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminApiControllerBase : ApiControllerBase
    {
    }
}