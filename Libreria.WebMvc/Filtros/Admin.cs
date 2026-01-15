using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace Obligatorio.WebMvc.Filtros
    
{
    public class Admin : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if(context.HttpContext.Session.GetString("rol")!= "admin")
            {
                context.Result = new RedirectResult("/login/login");
            }
        }
    }
}
