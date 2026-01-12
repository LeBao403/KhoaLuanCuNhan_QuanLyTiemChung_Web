using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLTiemChung_Web.DBContext
{
    public class BackupRestoreDB
    {
        private readonly string connectStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        private readonly string connectStrMaster = ConfigurationManager.ConnectionStrings["dbcsMaster"].ConnectionString;

        public bool BackupFull(out string message)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectStr)) // QL_TiemChung
                using (SqlCommand cmd = new SqlCommand("BackupFull_QLTiemChung", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                message = "Sao lưu dữ liệu thành công.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Sao lưu thất bại: " + ex.Message;
                return false;
            }
        }

        public bool RestoreFull(out string message)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectStrMaster)) // master
                using (SqlCommand cmd = new SqlCommand("RestoreFull_QLTiemChung", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                message = "Phục hồi dữ liệu thành công.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Phục hồi thất bại: " + ex.Message;
                return false;
            }
        }
        public DateTime? GetLastFullBackupTime()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["dbcsMaster"].ConnectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT TOP 1 backup_finish_date
                FROM msdb.dbo.backupset
                WHERE database_name = 'QL_TiemChung'
                  AND type = 'D'  -- Full
                ORDER BY backup_finish_date DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return (DateTime)result;
                        }
                    }
                }
            }
            catch
            {
                // bỏ qua lỗi, trả null
            }
            return null;
        }
        public DateTime? GetLastRestoreTime()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["dbcsMaster"].ConnectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT TOP 1 restore_date
                FROM msdb.dbo.restorehistory
                WHERE destination_database_name = 'QL_TiemChung'
                ORDER BY restore_date DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            return (DateTime)result;
                    }
                }
            }
            catch { }

            return null;
        }
    }
}
