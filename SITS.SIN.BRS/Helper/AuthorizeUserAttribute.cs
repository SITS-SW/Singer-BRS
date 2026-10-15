using SITS.SIN.BRS.BL.Controller;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace SITS.SIN.BRS.Helper
{
    public class AuthorizeUserAttribute : AuthorizeAttribute
    {
        AuthenticationCRTLLogic authenticationCRTLLogic = new AuthenticationCRTLLogic();
        public string AccessLevel { get; set; }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(
                            new
                            {
                                controller = "NotAuthorize",
                                action = "Index"
                            })
                        );
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {

            var isAuthorized = base.AuthorizeCore(httpContext);

            if (!isAuthorized)
            {
                return false;
            }

             //var privilegeLevels = authenticationCRTLLogic.GetAccessLevels(AccessLevel, httpContext.User.EmployeeType());

           var privilegeLevelsNew = authenticationCRTLLogic.GetAccessLevelsNew(AccessLevel, httpContext.User.UserId());

            if (privilegeLevelsNew)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}