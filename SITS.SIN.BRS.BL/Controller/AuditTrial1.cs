using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SITS.SIN.BRS.BL.Controller
{
    public  class AuditTrial1:IDisposable
    {
        JObject jObject;
        dynamic Audit;
        public AuditTrial1()
        {
        jObject = new JObject();
            Audit = new ExpandoObject();

        }


        public string Addlogcreator( decimal id, string  Form_Name)
        {



            jObject.Add("ID", id);
            jObject.Add("Form", Form_Name);
            var json = JsonConvert.SerializeObject(jObject);
            jObject.RemoveAll();
            return json;
        }


        public string SystemLogging(string json)
        {
           var obj = JObject.Parse(json);
            obj.Add("ip", getclientIP());
        
                  
            return JsonConvert.SerializeObject(obj);
        }

        internal void Table_name_extraxcter(SBRSEntities bms)
        {
          
            try
            {
                var x = bms.ChangeTracker.Entries().Where(p => p.State == EntityState.Added).ToList().First();
                jObject.RemoveAll();
                jObject.Add("TableName", x.Entity.GetType().Name);
               // Debug.Print(x.Entity.GetType().Name);
            }
            catch (Exception e)
            {

                throw;
            }
   
        }

  

        //public string updatelogcreator(BMSEntities bms)
        //{
        //    var modifiedEntities = bms.ChangeTracker.Entries()
        //        .Where(p => p.State == EntityState.Modified).ToList();
        //    var now = DateTime.UtcNow;

        //    foreach (var change in modifiedEntities)
        //    {

        //        var entityName = change.Entity.GetType().Name;
        //        string primaryKeyValue = change.CurrentValues.GetValue<object>("ID").ToString();

        //        jObject.Add("TableName", entityName);
        //        jObject.Add("ID", primaryKeyValue);


        //        foreach (var prop in change.OriginalValues.PropertyNames)
        //        {

        //            {
        //                var originalValue = change.OriginalValues[prop].ToString();
        //                var currentValue = change.CurrentValues[prop].ToString();
        //                if (originalValue != currentValue)
        //                {
        //                    jObject.Add(prop + "_Previous", originalValue);
        //                    jObject.Add(prop, currentValue);
        //                }
        //            }
        //        }
        //    }
        //    var json = JsonConvert.SerializeObject(jObject);
        //     jObject.RemoveAll();
        //    return json;
        //}






        public string updatelogcreator(SBRSEntities bms,string Form_Name)
        {

            try
            {

                var ents = bms.ChangeTracker.Entries().Where(te => te.State == EntityState.Modified).ToLookup(te => te.Entity.GetType());
                //var s = bms.ChangeTracker.Entries().Where(te => te.State == EntityState.Modified).Select(p => p.Entity).First();
                //var x = bms.ChangeTracker.Entries().Where(p => p.State == EntityState.Modified).ToList().First();
                //jObject.Add("TableName", (x.Entity.GetType().Name));
                var temp = 1;
                foreach (var e in ents)
                {

                    foreach (var p in e.Key.GetProperties(
                                            BindingFlags.Public |
                                            BindingFlags.Instance).Where(p => p.PropertyType == typeof(string)))
                    {

                        foreach (var ent in e)
                        {

                            string current = ent.CurrentValues.GetValue<string>(p.Name);
                            string previous = ent.OriginalValues.GetValue<string>(p.Name);
                            var entityName = ent.Entity.GetType().Name;
                            string primaryKeyValue = ent.CurrentValues.GetValue<object>("ID").ToString();
                            if (temp == 1)
                            {
                                if (entityName.Contains("__"))
                                    entityName = entityName.Substring(entityName.LastIndexOf("__"));
                                if ((entityName.Substring(entityName.LastIndexOf("_"))).Length > 20)
                                    entityName = entityName.Substring(0, entityName.LastIndexOf("_"));


                                jObject.Add("TableName", entityName);
                                jObject.Add("ID", primaryKeyValue);
                                temp = 0;
                            }


                            {
                                if (current != previous)
                                {
                                    if (!string.IsNullOrEmpty(previous))
                                        jObject.Add(p.Name + "_Previous", previous);
                                    jObject.Add(p.Name, current);
                                }

                                if (p.Name == "ID")
                                {
                                    jObject.Add("ID", current);
                                }

                            }
                        }
                    }

                }
                jObject.Add("Form", Form_Name);



                var json = JsonConvert.SerializeObject(jObject);
                jObject.RemoveAll();
                return json;
            }
            catch (Exception e)
            {
                var json = JsonConvert.SerializeObject(jObject);
                jObject.RemoveAll();
                return json;

            }
   
           


        }

        public void Dispose()
        {


           // Dispose();
           // GC.SuppressFinalize(this);

        }

        public static string getclientIP()
        {
            var IPAddress = "";
                IPHostEntry Host = default(IPHostEntry);
                string Hostname = null;
                Hostname = System.Environment.MachineName;
                Host = Dns.GetHostEntry(Hostname);
                foreach (IPAddress IP in Host.AddressList)
                {
                    if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        IPAddress = Convert.ToString(IP);
                    }
                }
                return IPAddress;
           
        }

        public  bool UpdateAuditTrails(string Event, string description, string currentUser, string currentLocation)
        {
            if (string.IsNullOrEmpty(currentUser))
            {
                currentUser = "Unauthorized access";
            }
            if (string.IsNullOrEmpty(currentLocation))
            {
                currentLocation = getclientIP();
            }

            if (!string.IsNullOrEmpty(Event) && !string.IsNullOrEmpty(description)
            )
            {

                var sBRSETEntities = new SBRSEntities();
                // var  currentUser = BMSEntities.TBL_BMS_USER_ALLOCATION.Where(p => p.ID == Int32.Parse(currentUserId) && p.ISACTIVE==1).Select(p => p.USER_NAME).Single();
                using (var transaction = sBRSETEntities.Database.BeginTransaction())
                {

                try
                {



                    var appEventlog = new TBL_APPEVENTLOG
                    {
                        CREATEDDATETIME = DateTime.Now,
                        CREATEDBY = currentUser,
                        CREATEDLOCATION = currentLocation,
                        DESCRIPTION = description,
                        EVENT = Event
                    };

                    if (appEventlog.DESCRIPTION != "{}")
                    {
                            sBRSETEntities.TBL_APPEVENTLOG.Add(appEventlog);
                            sBRSETEntities.SaveChanges();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception e)
                {
                    //transaction.Rollback();
                    Logger.LogWriter("SITS.SIN.BRS.Utility.Utility", e, "AuditTrail", "UpdateAuditTrails");
                    return false;
                }
            }

                }
            //}
            return true;

        }

        public bool UpdateAuditTrailsWithPreviousValues(string Event, string p_description, string n_description, string currentUser, string currentLocation)
        {
            if (string.IsNullOrEmpty(currentUser))
            {
                currentUser = "Unauthorized access";
            }
            if (string.IsNullOrEmpty(currentLocation))
            {
                currentLocation = getclientIP();
            }

            if (!string.IsNullOrEmpty(Event) && !string.IsNullOrEmpty(n_description)
            )
            {

                var sBRSETEntities = new SBRSEntities();
                // var  currentUser = BMSEntities.TBL_BMS_USER_ALLOCATION.Where(p => p.ID == Int32.Parse(currentUserId) && p.ISACTIVE==1).Select(p => p.USER_NAME).Single();
                using (var transaction = sBRSETEntities.Database.BeginTransaction())
                {

                    try
                    {



                        var appEventlog = new TBL_APPEVENTLOG
                        {
                            CREATEDDATETIME = DateTime.Now,
                            CREATEDBY = currentUser,
                            CREATEDLOCATION = currentLocation,
                            DESCRIPTION = n_description,
                            //P_DESCRIPTION = p_description,
                            EVENT = Event
                        };

                        if (appEventlog.DESCRIPTION != "{}")
                        {
                            sBRSETEntities.TBL_APPEVENTLOG.Add(appEventlog);
                            sBRSETEntities.SaveChanges();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception e)
                    {
                        //transaction.Rollback();
                        Logger.LogWriter("SITS.SIN.BRS.Utility.Utility", e, "AuditTrail", "UpdateAuditTrails");
                        return false;
                    }
                }

            }
            //}
            return true;

        }

        public string IPfinder(string userName)
        {
            Audit.IP = GetVisitorIPAddress();
            Audit.UserName = userName;
            var json = JsonConvert.SerializeObject(Audit);
            return json;
        }

        private static string GetVisitorIPAddress(bool GetLan = false)
        {
            string visitorIPAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (String.IsNullOrEmpty(visitorIPAddress))
                visitorIPAddress = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

            if (string.IsNullOrEmpty(visitorIPAddress))
                visitorIPAddress = System.Web.HttpContext.Current.Request.UserHostAddress;

            if (string.IsNullOrEmpty(visitorIPAddress) || visitorIPAddress.Trim() == "::1")
            {
                GetLan = true;
                visitorIPAddress = string.Empty;
            }

            if (GetLan && string.IsNullOrEmpty(visitorIPAddress))
            {
                //This is for Local(LAN) Connected ID Address
                string stringHostName = Dns.GetHostName();
                //Get Ip Host Entry
                IPHostEntry ipHostEntries = Dns.GetHostEntry(stringHostName);
                //Get Ip Address From The Ip Host Entry Address List
                IPAddress[] arrIpAddress = ipHostEntries.AddressList;

                try
                {
                    visitorIPAddress = arrIpAddress[arrIpAddress.Length - 2].ToString();
                }
                catch
                {
                    try
                    {
                        visitorIPAddress = arrIpAddress[0].ToString();
                    }
                    catch
                    {
                        try
                        {
                            arrIpAddress = Dns.GetHostAddresses(stringHostName);
                            visitorIPAddress = arrIpAddress[0].ToString();
                        }
                        catch
                        {
                            visitorIPAddress = "127.0.0.1";
                        }
                    }
                }

            }


            return visitorIPAddress;
        }

    }
}
