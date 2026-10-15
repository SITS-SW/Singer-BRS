using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SITS.EKR.Logic.Utility
{
   public static class Logger
    {
       
       public static void LogWriter(string solution,Exception ex,string module,string method)
       {

           FileStream fileStream = null;
           StreamWriter streamWriter = null;
           try
           {

                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Logs/");

                string exceptionMessage = "Source :" + Assembly.GetCallingAssembly().GetName().Name + Environment.NewLine + "Module:" + module + Environment.NewLine + "Method:" + method + Environment.NewLine + "Message :" + ex.Message + Environment.NewLine + "StackTrace :" + ex.StackTrace + Environment.NewLine + "Inner Ex :" + ex.InnerException + " Ex:" + ex.ToString() +
                   "" + Environment.NewLine+"DateTime: "+DateTime.Now.ToString()+Environment.NewLine+"-------------------------------------------------------------------------------------";

               filePath = filePath + "SolutionLog- " + solution + DateTime.Now.ToString("yyyyMMdd") + "." + "txt";

               if (filePath.Equals("")) return;        
               DirectoryInfo logDirInfo = null;
               FileInfo logFileInfo = new FileInfo(filePath);
               logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
               if (!logDirInfo.Exists) logDirInfo.Create();
       

               if (!logFileInfo.Exists)
               {
                   fileStream = logFileInfo.Create();
               }
               else
               {
                   fileStream = new FileStream(filePath, FileMode.Append);
               }
               streamWriter = new StreamWriter(fileStream);
               streamWriter.WriteLine(exceptionMessage);
           }
          
           finally
           {
               if (streamWriter != null) streamWriter.Close();
               if (fileStream != null) fileStream.Close();
           }
       }

        public static void LogWriter2(string solution, string  count, string module, string method)
        {

            FileStream fileStream = null;
            StreamWriter streamWriter = null;
            try
            {


                string logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(logsDirectory))
                {
                    Directory.CreateDirectory(logsDirectory);
                }
               // string filePath = Path.Combine(logsDirectory, $"SolutionLog-{solution}{DateTime.Now:yyyyMMdd}.txt");
               // string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Logs/");

                string exceptionMessage = "Source :" + Assembly.GetCallingAssembly().GetName().Name + Environment.NewLine + "Module:" + module + Environment.NewLine + "Method:" + method + Environment.NewLine + "Message :"+ 
                   count + Environment.NewLine + "DateTime: " + DateTime.Now.ToString() + Environment.NewLine + "-------------------------------------------------------------------------------------";

                // filePath = filePath + "SolutionLog- " + solution + DateTime.Now.ToString("yyyyMMdd") + "." + "txt";
                string filePath = Path.Combine(logsDirectory, $"SolutionLog-{solution}{DateTime.Now:yyyyMMdd}.txt");
                if (filePath.Equals("")) return;
                DirectoryInfo logDirInfo = null;
                FileInfo logFileInfo = new FileInfo(filePath);
                logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
                if (!logDirInfo.Exists) logDirInfo.Create();


                if (!logFileInfo.Exists)
                {
                    fileStream = logFileInfo.Create();
                }
                else
                {
                    fileStream = new FileStream(filePath, FileMode.Append);
                }
                streamWriter = new StreamWriter(fileStream);
                streamWriter.WriteLine(exceptionMessage);
            }

            finally
            {
                if (streamWriter != null) streamWriter.Close();
                if (fileStream != null) fileStream.Close();
            }
        }

        public static void LogWriter3(string solution, Exception ex, string module, string method)
        {

            FileStream fileStream = null;
            StreamWriter streamWriter = null;
            try
            {

                string logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(logsDirectory))
                {
                    Directory.CreateDirectory(logsDirectory);
                }

                string exceptionMessage = "Source :" + Assembly.GetCallingAssembly().GetName().Name + Environment.NewLine + "Module:" + module + Environment.NewLine + "Method:" + method + Environment.NewLine + "Message :" + ex.Message + Environment.NewLine + "StackTrace :" + ex.StackTrace + Environment.NewLine + "Inner Ex :" + ex.InnerException + " Ex:" + ex.ToString() +
                   "" + Environment.NewLine + "DateTime: " + DateTime.Now.ToString() + Environment.NewLine + "-------------------------------------------------------------------------------------";

                string filePath = Path.Combine(logsDirectory, $"SolutionLog-{solution}{DateTime.Now:yyyyMMdd}.txt");

                if (filePath.Equals("")) return;
                DirectoryInfo logDirInfo = null;
                FileInfo logFileInfo = new FileInfo(filePath);
                logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
                if (!logDirInfo.Exists) logDirInfo.Create();


                if (!logFileInfo.Exists)
                {
                    fileStream = logFileInfo.Create();
                }
                else
                {
                    fileStream = new FileStream(filePath, FileMode.Append);
                }
                streamWriter = new StreamWriter(fileStream);
                streamWriter.WriteLine(exceptionMessage);
            }

            finally
            {
                if (streamWriter != null) streamWriter.Close();
                if (fileStream != null) fileStream.Close();
            }
        }

        public static int ToInt(this string s)
        {
            try
            {
                return int.Parse(s);
            }
            catch
            {
            }
            return 0;
        }
    }
}
