using System.Web;
using System.Web.Optimization;

namespace MTG.SPA
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new StyleBundle("~/Content/css")
                .Include("~/Content/bootstrap.css"));

            bundles.Add(new ScriptBundle("~/bundles/mtg")
                .IncludeDirectory("~/Scripts/Controllers", "*.js")
                .Include("~/Scripts/mtg.js"));
        }
    }
}
