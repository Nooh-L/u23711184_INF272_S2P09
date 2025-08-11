using System.Web;
using System.Web.Mvc;

namespace u23711184_INF272_S2P09
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
