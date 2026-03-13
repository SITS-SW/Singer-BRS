using System.Web;
using System.Web.Optimization;

namespace SITS.SIN.BRS
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js", "~/Scripts/bootstrap.js", "~/Scripts/moment.js"));

            bundles.Add(new ScriptBundle("~/bundles/JqueryDataTable").Include(
              "~/Scripts/jquery.dataTables.min.js", "~/Scripts/dataTables.bootstrap.min.js"));

           

            bundles.Add(new ScriptBundle("~/bundles/angular").Include(
                        "~/Scripts/angular.js", "~/Scripts/angular-messages.js", "~/Scripts/angular-route.js","~/Scripts/angular-touch.js", "~/Scripts/angular-animate.js", "~/Scripts/angular-confirm.js", "~/Scripts/angular-datepicker.js", "~/Scripts/angular-datatables.js", "~/Scripts/webcam.min.js", "~/Scripts/csv.js", "~/Scripts/pdfmake.js", "~/Scripts/vfs_fonts.js", "~/Scripts/ui-grid.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                       "~/Scripts/jquery.validate*"));
            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                    
                      "~/Content/site.css","~/Content/angular-confirm.css", "~/Content/jquery-ui.css", "~/Content/ScrolBar.css", "~/Content/ui-grid.css"));

            bundles.Add(new StyleBundle("~/Content/DataTable").Include(
                     "~/Content/dataTables.bootstrap.min.css"));
        }
    }
}
