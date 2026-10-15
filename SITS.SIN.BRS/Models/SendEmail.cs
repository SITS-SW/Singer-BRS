using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Quartz;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.Threading.Tasks;
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.BL.Controller;

namespace SITS.SIN.BRS.Models
{
    public class SendEmail:IJob
    {
        SendEmailLogic sendEmailLogic = new SendEmailLogic();
        public static readonly string SchedulingStatus = ConfigurationManager.AppSettings["ExecuteTaskServiceCallSchedulingStatus"];
        public static readonly string imagePath = ConfigurationManager.AppSettings["ImagePath"];
        public Task Execute(IJobExecutionContext context)
        {
            Logger.LogWriter2("IJobExecutionContext", "strat", "IJobExecutionContext", "IJobExecutionContext");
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
                        Logger.LogWriter("IJobExecutionContext", ex, "IJobExecutionContext", "IJobExecutionContext");
                    }
                }
            });
            return task;
        }
    }
}