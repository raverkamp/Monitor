using Microsoft.AspNetCore.Builder;
using Microsoft.Data.SqlClient;

namespace Monitor
{
  public class Program
  {
    static void RegisterDBQuery(WebApplication app, String route,DBQuery q)
    {
      app.MapPost(route, async delegate (HttpContext c)
      {
        string body;
        using (StreamReader stream = new StreamReader(c.Request.Body))
        {
          body = await stream.ReadToEndAsync();
        }
        var a = Util.ParseDict(body);
        var res = q.Query(a);
        c.Response.StatusCode = 200;
        c.Response.ContentType = "application/json";
        await c.Response.WriteAsync(Util.ToJsonString(res));
      });
    }

    static void InitMonitor(WebApplication app, String path, String connectionString)
    {
      var q = new SessionQuery(connectionString);
      RegisterDBQuery(app, path + "/sessions-query", q);

    }

    static void MyInit(WebApplication app)
    {
      var sb = new SqlConnectionStringBuilder();
      sb.DataSource = "C11-L434U8IP9WG";
      sb.Encrypt = false;
      sb.IntegratedSecurity = true;
      InitMonitor(app, "/prod", sb.ConnectionString);
      InitMonitor(app, "/dev", sb.ConnectionString);
    }

    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);
      builder.Host.ConfigureLogging(logging =>
      {
        logging.ClearProviders();
        logging.AddConsole();
      });

      // Add services to the container.
      //builder.Services.AddRazorPages();
      builder.Services.AddAuthorization();
      var app = builder.Build();

      // Configure the HTTP request pipeline.
      if (!app.Environment.IsDevelopment())
      {
        app.UseExceptionHandler("/Error");
      }
      app.UseStaticFiles();
      app.UseStaticFiles("/prod");
      app.UseStaticFiles("/dev");

      app.UseRouting();

      //app.UseAuthorization();

      //app.MapRazorPages();

      /*app.MapGet("{env}/sessions-query", async delegate (HttpContext c)
      {
        c.Response.StatusCode = 200;
        c.Response.ContentType = "text/html";
        await c.Response.WriteAsync("Hallo " + c.Request.RouteValues["env"]);
      });
      */
      MyInit(app);

      app.Run();
    }
  }
}
