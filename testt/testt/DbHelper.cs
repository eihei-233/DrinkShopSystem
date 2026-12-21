using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace testt
{
    /// <summary>
    /// 数据库访问辅助类：统一管理连接与参数化查询。
    /// 全部 SQL 均使用绑定变量（参数化），从根本上防止 SQL 注入。
    /// </summary>
    public static class DbHelper
    {
        /// <summary>
        /// 连接字符串（Docker 中的 Oracle 26ai Free，PDB 服务名为 FREEPDB1）。
        /// 使用完整 TNS 描述符，避免 EZConnect 简写 "host:port/service"
        /// 解析出错（ORA-12261 语法错误）。
        /// 请把 your_username / your_password 替换为你实际的数据库账号和密码。
        /// </summary>
        public const string ConnString =
            "User Id=your_username;Password=your_password;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
            "(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=FREEPDB1)))";

        /// <summary>创建并打开数据库连接。</summary>
        public static OracleConnection GetConnection()
        {
            OracleConnection conn = new OracleConnection(ConnString);
            conn.Open();
            return conn;
        }

        /// <summary>执行增/删/改语句，返回受影响行数（参数化，防 SQL 注入）。</summary>
        public static int ExecuteNonQuery(string sql, params OracleParameter[] ps)
        {
            using (OracleConnection conn = GetConnection())
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>执行查询语句，返回 DataTable（参数化）。</summary>
        public static DataTable ExecuteQuery(string sql, params OracleParameter[] ps)
        {
            using (OracleConnection conn = GetConnection())
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>执行查询语句，返回第一行第一列的值（参数化）。</summary>
        public static object ExecuteScalar(string sql, params OracleParameter[] ps)
        {
            using (OracleConnection conn = GetConnection())
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>构造一个绑定参数，null 自动转换为 DBNull。</summary>
        public static OracleParameter P(string name, object value)
        {
            return new OracleParameter(name, value ?? DBNull.Value);
        }

        /// <summary>把查询结果安全转为 int（兼容 ODP.NET 返回的 OracleDecimal）。</summary>
        public static int ToInt32(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            if (value is OracleDecimal) return ((OracleDecimal)value).ToInt32();
            return Convert.ToInt32(value);
        }

        /// <summary>把查询结果安全转为 long（兼容 OracleDecimal）。</summary>
        public static long ToInt64(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            if (value is OracleDecimal) return ((OracleDecimal)value).ToInt64();
            return Convert.ToInt64(value);
        }

        /// <summary>把查询结果安全转为 decimal（兼容 OracleDecimal）。</summary>
        public static decimal ToDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            if (value is OracleDecimal) return ((OracleDecimal)value).Value;
            return Convert.ToDecimal(value);
        }
    }
}
