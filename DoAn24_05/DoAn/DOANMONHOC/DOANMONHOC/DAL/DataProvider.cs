using System.Data;
using Microsoft.Data.SqlClient;

namespace DOANMONHOC.DAL
{
    public class DataProvider
    {
        private static DataProvider? _instance;
        public static DataProvider Instance => _instance ??= new DataProvider();

        private DataProvider() { }

        readonly string _connectionString = @"Data Source=(local)\SQLEXPRESS;Initial Catalog=QLNhaThuoc;Integrated Security=True;TrustServerCertificate=True";
        // 1. Hàm truy vấn dữ liệu (Select)
        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable data = new();
            try
            {
                using SqlConnection connection = new(_connectionString);
                connection.Open(); 

                using SqlCommand command = new(query, connection);
                if (parameters != null) command.Parameters.AddRange(parameters);

                using SqlDataAdapter adapter = new(command);
                adapter.Fill(data);
            }
            catch (Exception ex)
            {
                // Thông báo này sẽ cho bạn biết chính xác tại sao không lấy được dữ liệu
                MessageBox.Show("Lỗi kết nối DB: " + ex.Message);
            }
            return data;
        }

        // 2. Hàm thực thi (Insert, Update, Delete)
        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection connection = new(_connectionString);
            connection.Open();

            using SqlCommand command = new(query, connection);
            if (parameters != null) command.Parameters.AddRange(parameters);

            return command.ExecuteNonQuery();
        }

        // 3. Hàm lấy 1 giá trị duy nhất (Ví dụ: Count, Sum, Max...)
        public object ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection connection = new(_connectionString);
            connection.Open();

            using SqlCommand command = new(query, connection);
            if (parameters != null) command.Parameters.AddRange(parameters);

            return command.ExecuteScalar() ?? 0;
        }
    }
}