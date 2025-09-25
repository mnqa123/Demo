using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Services
{
	public static class DatabaseService
	{
		private static string GetConnectionString()
		{
			var cs = ConfigurationManager.ConnectionStrings["AppDb"]?.ConnectionString;
			if (string.IsNullOrWhiteSpace(cs))
			{
				throw new InvalidOperationException("Не задана строка подключения 'AppDb' в App.config.");
			}
			return cs;
		}

		public static async Task<DataTable> LoadPartnersAsync()
		{
			using (var connection = new SqlConnection(GetConnectionString()))
			using (var command = new SqlCommand(@"SELECT id_партнера AS Id,
					наименование_партнера AS Наименование,
					руководитель AS Руководитель,
					электронная_почта AS [Электронная почта],
					телефон AS Телефон,
					юридический_адрес AS [Юридический адрес]
				FROM Партнеры ORDER BY Наименование;", connection))
			using (var adapter = new SqlDataAdapter(command))
			{
				var data = new DataTable();
				await connection.OpenAsync();
				adapter.Fill(data);
				return data;
			}
		}

		public static async Task<DataTable> LoadPartnerTypesAsync()
		{
			using (var connection = new SqlConnection(GetConnectionString()))
			using (var command = new SqlCommand(@"SELECT id_типа_услуги, тип_услуги FROM Тип_услуги ORDER BY тип_услуги", connection))
			using (var adapter = new SqlDataAdapter(command))
			{
				var data = new DataTable();
				await connection.OpenAsync();
				adapter.Fill(data);
				return data;
			}
		}

		public static async Task<DataRow> GetPartnerByIdAsync(int partnerId)
		{
			using (var connection = new SqlConnection(GetConnectionString()))
			using (var command = new SqlCommand(@"SELECT id_партнера,
					наименование_партнера,
					руководитель,
					электронная_почта,
					телефон,
					юридический_адрес
				FROM Партнеры WHERE id_партнера = @id", connection))
			{
				command.Parameters.AddWithValue("@id", partnerId);
				using (var adapter = new SqlDataAdapter(command))
				{
					var dt = new DataTable();
					await connection.OpenAsync();
					adapter.Fill(dt);
					return dt.Rows.Count > 0 ? dt.Rows[0] : null;
				}
			}
		}

		public static async Task<int> InsertPartnerAsync(string name, string manager, string email, string phone, string address)
		{
			using (var connection = new SqlConnection(GetConnectionString()))
			using (var command = new SqlCommand(@"INSERT INTO Партнеры (наименование_партнера, руководитель, электронная_почта, телефон, юридический_адрес)
					VALUES (@n, @m, @e, @p, @a); SELECT SCOPE_IDENTITY();", connection))
			{
				command.Parameters.AddWithValue("@n", name);
				command.Parameters.AddWithValue("@m", (object)manager ?? DBNull.Value);
				command.Parameters.AddWithValue("@e", (object)email ?? DBNull.Value);
				command.Parameters.AddWithValue("@p", (object)phone ?? DBNull.Value);
				command.Parameters.AddWithValue("@a", (object)address ?? DBNull.Value);
				await connection.OpenAsync();
				var idObj = await command.ExecuteScalarAsync();
				return Convert.ToInt32(idObj);
			}
		}

		public static async Task UpdatePartnerAsync(int id, string name, string manager, string email, string phone, string address)
		{
			using (var connection = new SqlConnection(GetConnectionString()))
			using (var command = new SqlCommand(@"UPDATE Партнеры SET
					наименование_партнера = @n,
					руководитель = @m,
					электронная_почта = @e,
					телефон = @p,
					юридический_адрес = @a
				WHERE id_партнера = @id", connection))
			{
				command.Parameters.AddWithValue("@id", id);
				command.Parameters.AddWithValue("@n", name);
				command.Parameters.AddWithValue("@m", (object)manager ?? DBNull.Value);
				command.Parameters.AddWithValue("@e", (object)email ?? DBNull.Value);
				command.Parameters.AddWithValue("@p", (object)phone ?? DBNull.Value);
				command.Parameters.AddWithValue("@a", (object)address ?? DBNull.Value);
				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();
			}
		}

		public static async Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
		{
			using (var connection = new SqlConnection(GetConnectionString()))
			using (var command = new SqlCommand(sql, connection))
			{
				if (parameters != null && parameters.Length > 0)
				{
					command.Parameters.AddRange(parameters);
				}
				await connection.OpenAsync();
				return await command.ExecuteScalarAsync();
			}
		}

		public static async Task<decimal?> ExecuteDecimalAsync(string sql, params SqlParameter[] parameters)
		{
			var result = await ExecuteScalarAsync(sql, parameters);
			if (result == null || result == DBNull.Value)
			{
				return null;
			}
			return Convert.ToDecimal(result);
		}
	}
} 