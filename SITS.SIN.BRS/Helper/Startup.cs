using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Builder;
using Microsoft.Owin.Security.Cookies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Owin;

[assembly: OwinStartup(typeof(SITS.SIN.BRS.Helper.Startup))]
namespace SITS.SIN.BRS.Helper
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // For more information on how to configure your application, visit http://go.microsoft.com/fwlink/?LinkID=316888
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Authentication/Index"),
                CookieName = Guid.NewGuid().ToString(),
                CookieSecure = CookieSecureOption.SameAsRequest
            });


        }

    }
}