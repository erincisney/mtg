using BundleTransformer.Core.Transformers;
using System.Web;
using System.Web.Optimization;

namespace MTG.SPA
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            AddStylesBundles(bundles);

            bundles.Add(new ScriptBundle("~/bundles/mtg")
                .IncludeDirectory("~/Scripts/Controllers", "*.js")
                .Include("~/Scripts/mtg.js"));
        }

        public static void AddStylesBundles(BundleCollection bundles)
        {
            var bundle = new StyleBundle("~/Content/css");
            bundle.Include("~/Content/Site.less");
            bundle.Transforms.Add(new StyleTransformer());
            bundle.Transforms.Add(new CssMinify());
            bundles.Add(bundle);
        }    
    }
}
