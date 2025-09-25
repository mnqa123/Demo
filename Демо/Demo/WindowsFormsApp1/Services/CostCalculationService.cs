using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Services
{
	public static class CostCalculationService
	{
		public static async Task<decimal> CalculateServiceCostAsync(int serviceId)
		{
			// Проверяем, существует ли услуга
			var serviceExists = await DatabaseService.ExecuteScalarAsync(
				"SELECT COUNT(1) FROM Услуги WHERE id_услуги = @id",
				new SqlParameter("@id", serviceId)
			);
			if (serviceExists == null || Convert.ToInt32(serviceExists) == 0)
			{
				return -1m;
			}

			// Стоимость материалов: сумма(норма_расхода * текущая цена материала)
			// В качестве текущей цены берем последнюю по дате дату_начала из Цены_материалов
			const string materialsSql = @"
				SELECT SUM(r.норма_расхода * p.цена) AS MaterialsCost
				FROM Расход_материалов r
				JOIN (
					SELECT c1.id_материала, c1.цена
					FROM Цены_материалов c1
					JOIN (
						SELECT id_материала, MAX(дата_начала) AS max_date
						FROM Цены_материалов
						GROUP BY id_материала
					) last ON last.id_материала = c1.id_материала AND last.max_date = c1.дата_начала
				) p ON p.id_материала = r.id_материала
				WHERE r.id_услуги = @id";

			var materialsCost = await DatabaseService.ExecuteDecimalAsync(materialsSql, new SqlParameter("@id", serviceId));

			// Трудозатраты: норма времени * часовая ставка сотрудника соответствующей квалификации
			// В ТЗ не указано прямое соответствие услуги и квалификации. Примем за правило:
			// используем коэффициент_сложности типа услуги: 1.0 -> Стажер, 2.0 -> Специалист, 3.0 и более -> Эксперт.
			const string complexitySql = @"
				SELECT t.коэффициент_сложности
				FROM Услуги s
				JOIN Тип_услуги t ON t.id_типа_услуги = s.id_типа_услуги
				WHERE s.id_услуги = @id";
			var complexityObj = await DatabaseService.ExecuteDecimalAsync(complexitySql, new SqlParameter("@id", serviceId));
			if (complexityObj == null)
			{
				return -1m;
			}
			decimal complexity = complexityObj.Value;

			string qualification;
			if (complexity < 1.5m) qualification = "Стажер";
			else if (complexity < 2.5m) qualification = "Специалист";
			else qualification = "Эксперт";

			const string timeNormSql = "SELECT норма_времени_часы FROM Нормы_времени WHERE id_услуги = @id";
			var timeNorm = await DatabaseService.ExecuteDecimalAsync(timeNormSql, new SqlParameter("@id", serviceId));
			if (timeNorm == null)
			{
				return -1m;
			}

			const string rateSql = "SELECT часовая_ставка FROM Ставки_сотрудников WHERE квалификация = @q";
			var rate = await DatabaseService.ExecuteDecimalAsync(rateSql, new SqlParameter("@q", qualification));
			if (rate == null)
			{
				return -1m;
			}

			decimal laborCost = timeNorm.Value * rate.Value;
			decimal materials = materialsCost ?? 0m;
			decimal totalCost = materials + laborCost;

            const string minPriceSql = "SELECT минимальная_стоимость FROM Услуги WHERE id_услуги = @id";
            var minPrice = await DatabaseService.ExecuteDecimalAsync(minPriceSql, new SqlParameter("@id", serviceId));
            if (minPrice != null)
            {
                totalCost = Math.Max(totalCost, minPrice.Value);
            }
            return Math.Round(totalCost, 2);

            return Math.Round(totalCost, 2);
		}
	}
} 