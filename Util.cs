
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;
using System.Text.Json;
namespace Monitor
{
  public class Util
  {
    public static Dictionary<String, Object> ParseDict(String s)
    {
      var d = System.Text.Json.JsonDocument.Parse(s);
      var res = new Dictionary<String, Object>();
      var e = d.RootElement;
      if (e.ValueKind != System.Text.Json.JsonValueKind.Object)
      {
        throw new ApplicationException("bad json");
      }

      foreach (var o in e.EnumerateObject())
      {
        var k = o.Name;
        var e2 = o.Value;
        Object v = null;
        switch (e2.ValueKind)
        {
          case JsonValueKind.String:
            v = e2.GetString();
            break;
          case JsonValueKind.Number:
            v = e2.GetDouble();
            break;
          case JsonValueKind.Undefined:
            v = null;
            break;
          case JsonValueKind.Null:
            v = null;
            break;
          default:
            throw new ApplicationException("aua");
        }
        res[k] = v;

      }
      return res;
    }


    public static string ToJsonString(DataTable t)
    {
      var sb = new StringBuilder();
      var d = new Dictionary<string, object>();
      foreach (DataColumn col in t.Columns)
      {
        d.Add(col.ColumnName, "");
      }
      sb.Append("[");
      bool first = true;
      foreach (DataRow row in t.Rows)
      {
        if (!first)
        {
          sb.Append(",\n");
        }
        foreach (DataColumn col in t.Columns)
        {
          d[col.ColumnName] = row[col.ColumnName];
          first = false;
        }
        sb.Append(JsonSerializer.Serialize(d));
      }
      sb.Append("]");
      return sb.ToString();
    }


    public static DataTable QueryTable(Microsoft.Data.SqlClient.SqlConnection con, string sql)
    {
      using (var cmd = con.CreateCommand())
      {
        cmd.CommandText = sql;
        var d = new System.Data.DataTable();

        using (var adapter = new SqlDataAdapter())
        {
          adapter.SelectCommand = cmd;

          adapter.Fill(d);
        }
        return d;
      }
    }
  }
}
