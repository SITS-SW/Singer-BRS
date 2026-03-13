using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SITS.LDAP.Services;
using System.Collections.Generic;
using Novell.Directory.Ldap;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            RunLdap ldapobj = new RunLdap();

            List<LdapEntry>  users=  ldapobj.getAlluserlist("sdfsdf");
        }
    }
}
