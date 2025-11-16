using System.Data;

namespace Monitor
{
  public class SessionQuery : DBQuery
  {
    public SessionQuery(string connectionString) : base(connectionString)
    {
    }
    public override DataTable Query(Dictionary<string, object> parameters)
    {
      using (var c = GetConnection())
      {
        var filter = " where 1=1 ";
        var ln = Convert.ToString(parameters["login_name"]);
        if (!String.IsNullOrEmpty(ln))
        {
          filter += " and login_name like " + Q(ln);
        }
        var oa = Convert.ToString(parameters["only_active"]);
        if (!String.IsNullOrEmpty(oa) && oa =="1")
        {
          filter += " and status <> 'sleeping' ";
        }

        return Util.QueryTable(c, "SELECT session_id, login_name,login_time,status " +
                "FROM  sys.dm_exec_sessions " + 
                filter +
                "order by session_id");

      }
    }
  }
}
