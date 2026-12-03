using System.Threading.Tasks;
using Statiq.App;
using Statiq.Web;

namespace MyWebsite
{
    public class Program
    {
        public static async Task Main(string[] args) =>
            await Bootstrapper
                .Factory
                .CreateWeb(args)
                .RunAsync();
    }
}