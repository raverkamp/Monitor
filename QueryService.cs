using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;

namespace Monitor
{
  class QueryService
  {
    public static string Query(Microsoft.Data.SqlClient.SqlConnection con, string sql)
    {
      using (var cmd = con.CreateCommand())
      {
        cmd.CommandText = sql;
        var reader = cmd.ExecuteReader();
        var results = new List<Dictionary<string, object>>();
        var cols = new List<string>();
        for (var i = 0; i < reader.FieldCount; i++)
          cols.Add(reader.GetName(i));

        while (reader.Read())
        {
          var d = new Dictionary<string, object>();
          foreach (var col in cols)
          {
            d.Add(col, reader[col]);
          }
          results.Add(d);
        }

        return JsonSerializer.Serialize(results);
      }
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

    public static string ToJson(DataTable t)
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
  }
}