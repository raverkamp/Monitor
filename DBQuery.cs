using Microsoft.Data.SqlClient;
using System.Data;
namespace Monitor
{
  public abstract class DBQuery
  {
    private String connectionString;
    public DBQuery(String connectionString)
    {
      this.connectionString = connectionString;
    }

    public static string Q(string s)
    {
      return "'" +s.Replace("'", "''") +"'";
    }
    protected SqlConnection GetConnection()
    {
      var c = new SqlConnection(this.connectionString);
      c.Open();
      return c;
    }
    public abstract DataTable Query(Dictionary<String, Object> parameters);
  }
}