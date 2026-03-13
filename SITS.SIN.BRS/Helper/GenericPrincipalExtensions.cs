using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;

namespace SITS.SIN.BRS.Helper
{
    public static class GenericPrincipalExtensions
    {
        public static string EmployeeType(this IPrincipal user)
        {
            return GetClaimValue(user, "EmployeeType");
        }
        public static string FirstName(this IPrincipal user)
        {
            return GetClaimValue(user, "FirstName");
        }
        public static string LastName(this IPrincipal user)
        {
            return GetClaimValue(user, "LastName");
        }
        public static string Email(this IPrincipal user)
        {
            return GetClaimValue(user, "Email");
        }
        
        public static string Department(this IPrincipal user)
        {
            return GetClaimValue(user, "Department");
        }
        public static string MobileNo(this IPrincipal user)
        {
            return GetClaimValue(user, "MobileNo");
        }
        public static string UserId(this IPrincipal user)
        {
            return GetClaimValue(user, "UserId");
        }

        public static string GetClaimValue(IPrincipal user, string claimName)
        {
            if (user.Identity.IsAuthenticated)
            {
                ClaimsIdentity claimsIdentity = user.Identity as ClaimsIdentity;
                foreach (var claim in claimsIdentity.Claims)
                {
                    if (claim.Type == claimName)
                        return claim.Value;
                }
                return "";
            }
            else
                return "";
        }
    }
}