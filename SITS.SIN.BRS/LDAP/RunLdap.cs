using System;
using System.Collections;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
//using System.DirectoryServices.AccountManagement;
using SITS.Services.Ldap;
using Novell.Directory.Ldap;
using LdapConnection = Novell.Directory.Ldap.LdapConnection;
namespace SITS.LDAP.Services
{
    public class RunLdap
    {
        private static string _userName;
        private static string _userPassword;
        private static string _Server = Settings.Server;
        private int _Port = Settings.Port;
        private static string _Domain = Settings.Domain;
        private static string _ServiceAccountDn = Settings.ServiceAccountDn;
        private static string _SearchBase = Settings.SearchBase;


        public bool ValidateCredentials(string userName, string userPassword)
        {


            _userName = userName;
            _userPassword = userPassword;

            LdapDirectoryIdentifier ldi = new LdapDirectoryIdentifier(_Server, _Port);
            System.DirectoryServices.Protocols.LdapConnection ldapConnection =
                new System.DirectoryServices.Protocols.LdapConnection(ldi);
            Console.WriteLine("LdapConnection is created successfully.");
            ldapConnection.AuthType = AuthType.Basic;
            ldapConnection.SessionOptions.ProtocolVersion = 3;
            string UserNameString = "uid=" + _userName + ",ou=people,o=" + _Domain + ",dc=com";
            NetworkCredential nc = new NetworkCredential(UserNameString, _userPassword); //password


            try
            {
                //We use using so we dispose the object as soon as it goes out of scope 
                using (System.DirectoryServices.Protocols.LdapConnection connection = new System.DirectoryServices.Protocols.LdapConnection(ldi))
                {

                    ldapConnection.Bind(nc);
                    ldapConnection.Dispose();

                }
                return true;

            }
            catch (System.DirectoryServices.Protocols.LdapException ldapException)
            {
                return false;
            }



        }//End of ValidateCredentials

        public bool ValidateCredentialsDoccap(string userName, string userPassword)
        {
            string userNameString = "uid=" + userName + ",ou=people,o=" + _Domain + ",dc=com";

            LdapDirectoryIdentifier ldi = new LdapDirectoryIdentifier(_Server, _Port);
            NetworkCredential nc = new NetworkCredential(userNameString, userPassword);

            System.DirectoryServices.Protocols.LdapConnection ldapConnection = null;

            try
            {
                ldapConnection = new System.DirectoryServices.Protocols.LdapConnection(ldi)
                {
                    AuthType = AuthType.Basic
                };
                ldapConnection.SessionOptions.ProtocolVersion = 3;
                ldapConnection.Bind(nc);
                return true;
            }
            catch (System.DirectoryServices.Protocols.LdapException ldapEx)
            {
                Console.WriteLine("LDAP Auth Failed: " + ldapEx.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
                return false;
            }
            finally
            {
                ldapConnection?.Dispose();
            }
        }

        public string getUserdetails(string username)
        {

            string user = "";
            user = Search.getUser("uid", username);
            return user;
        }

        public string getUsergroup(string usergroup)
        {

            string user = "";
            user = Search.ForGroup("ou", usergroup);
            return user;
        }

        public List<LdapEntry> getAlluserlist(string searchfiltre)
        {
            List<LdapEntry> users = null;
            users = Search.ForUsers(searchfiltre);

            return users;

        }

        internal object getAlluserlist()
        {
            throw new NotImplementedException();
        }

        public bool CreateNewUser(LdapUser user)
        {
            LdapConnection conn = new LdapConnection();

            try
            {
                conn.Connect(Settings.Server, Settings.Port);
                conn.Bind(Settings.ServiceAccountDn, Settings.ServiceAccountPassword);

                LdapAttributeSet attributeSet = new LdapAttributeSet();
                foreach (var attribute in user.Attributes)
                {
                    attributeSet.Add(new Novell.Directory.Ldap.LdapAttribute(attribute.Name, attribute.Value));
                }

                LdapEntry newEntry = new LdapEntry(user.DistinguishedName, attributeSet);
                conn.Add(newEntry);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LDAP Exception: " + ex.Message);
                return false;
            }
            finally
            {
                conn.Disconnect();
            }
        }

        public bool UpdateUserDetails(string userDistinguishedName, string newFirstName = null, string newLastName = null, string newEmail = null, string newMobileNumber = null, string  newDepartment = null)
        {
            LdapConnection conn = new LdapConnection();

            try
            {
                conn.Connect(Settings.Server, Settings.Port);
                conn.Bind(Settings.ServiceAccountDn, Settings.ServiceAccountPassword);

                var modifications = new List<LdapModification>();

                if (!string.IsNullOrEmpty(newFirstName))
                {
                    LdapAttribute cnAttr = new LdapAttribute("cn", newFirstName);
                    modifications.Add(new LdapModification(LdapModification.REPLACE, cnAttr));
                }

                if (!string.IsNullOrEmpty(newLastName))
                {
                    LdapAttribute snAttr = new LdapAttribute("sn", newLastName);
                    modifications.Add(new LdapModification(LdapModification.REPLACE, snAttr));
                }

                if (!string.IsNullOrEmpty(newEmail))
                {
                    LdapAttribute mailAttr = new LdapAttribute("mail", newEmail);
                    modifications.Add(new LdapModification(LdapModification.REPLACE, mailAttr));
                }

                if (!string.IsNullOrEmpty(newMobileNumber))
                {
                    LdapAttribute mobileAttr = new LdapAttribute("mobile", newMobileNumber);
                    modifications.Add(new LdapModification(LdapModification.REPLACE, mobileAttr));
                }
              
                if (!string.IsNullOrEmpty(newDepartment))
                {
                    LdapAttribute departmentAttr = new LdapAttribute("departmentNumber", newDepartment);
                    modifications.Add(new LdapModification(LdapModification.REPLACE, departmentAttr));
                }

                if (!string.IsNullOrEmpty(newDepartment))
                {
                    LdapAttribute employeetypeAttr = new LdapAttribute("employeeType", newDepartment);
                    modifications.Add(new LdapModification(LdapModification.REPLACE, employeetypeAttr));
                }
                if (modifications.Count > 0)
                {
                    conn.Modify(userDistinguishedName, modifications.ToArray());
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LDAP Exception: " + ex.Message);
                return false;
            }
            finally
            {
                conn.Disconnect();
            }
        }


        public bool ChangeUserPassword(string userDistinguishedName, string newPassword)
        {
            LdapConnection conn = new LdapConnection();

            try
            {
                conn.Connect(Settings.Server, Settings.Port);
                conn.Bind(Settings.ServiceAccountDn, Settings.ServiceAccountPassword);

                LdapModification[] mods = new LdapModification[1];
                LdapAttribute attr = new LdapAttribute("userPassword", newPassword);
                mods[0] = new LdapModification(LdapModification.REPLACE, attr);

                conn.Modify(userDistinguishedName, mods);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LDAP Exception: " + ex.Message);
                return false;
            }
            finally
            {
                conn.Disconnect();
            }
        }

        public class LdapUser
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string DistinguishedName { get; set; }
            public List<LdapAttributeModel> Attributes { get; set; }
        }

        public class LdapAttributeModel
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }
    }
}