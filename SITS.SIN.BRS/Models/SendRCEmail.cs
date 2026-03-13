using Quartz;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace SITS.SIN.BRS.Models
{
    public class SendRCEmail:IJob
    {
        SendEmailLogic sendEmailLogic = new SendEmailLogic();
        public static readonly string SchedulingStatus = ConfigurationManager.AppSettings["ExecuteTaskServiceCallSchedulingStatus"];
        public static readonly string imagePath = ConfigurationManager.AppSettings["ImagePath"];
        public Task Execute(IJobExecutionContext context)
        {
            var rr = new Exception();
            //  string path = HttpContext.Current.Server.MapPath("~/Images/emailsign.png");
            var task = Task.Run(() =>
            {
                if (SchedulingStatus.Equals("ON"))
                {
                    try
                    {
                        sendEmailLogic.SendUREmail(imagePath);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SendEmail", ex, "SendEmail", "SendEmail");
                    }
                }
            });
            return task;
        }
    }
}