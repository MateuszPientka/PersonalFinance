using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using PersonalFinance.Data;
using PersonalFinance.Models;

namespace PersonalFinance.Services
{
    public class CurrencyService(AppDbContext context, HttpClient http)
    {
        public async Task<decimal> GetRateForDateOrLatest(string currencyCode, DateTime date)
        {
            if (currencyCode == "PLN") return 1m;

            return await GetLatestAvailableRate(currencyCode, date);
        }

        public async Task<decimal> GetLatestAvailableRate(string currencyCode, DateTime date)
        {
            if (currencyCode == "PLN") return 1m;

            for (int dayOffset = 0; dayOffset < 7; dayOffset++)
            {
                DateTime checkDate = date.AddDays(-dayOffset);
                string formattedDate = checkDate.ToString("yyyy-MM-dd");

                var rateInDb = await context.CurrencyRates
                    .FirstOrDefaultAsync(r => r.Code == currencyCode && r.LastUpdated.Date == checkDate.Date);

                if (rateInDb != null) return rateInDb.Rate;

                try
                {
                    var nbpRate = await http.GetFromJsonAsync<NbpExchangeRateResponse>(
                        $"https://api.nbp.pl/api/exchangerates/rates/A/{currencyCode}/{formattedDate}/?format=json");

                    if (nbpRate?.Rates is { Count: > 0 } rates && rates[0].Mid > 0m)
                    {
                        decimal midRate = rates[0].Mid;

                        context.CurrencyRates.Add(new CurrencyRate
                        {
                            Code = currencyCode,
                            Rate = midRate,
                            LastUpdated = DateTime.SpecifyKind(checkDate.Date, DateTimeKind.Utc)
                        });
                        await context.SaveChangesAsync();

                        return midRate;
                    }
                }
                catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    continue;
                }
                catch (Exception)
                {
                    break;
                }
            }

            var lastAnyRate = await context.CurrencyRates
                .Where(r => r.Code == currencyCode)
                .OrderByDescending(r => r.LastUpdated)
                .FirstOrDefaultAsync();

            return lastAnyRate?.Rate ?? 1m;
        }

        private sealed class NbpExchangeRateResponse
        {
            public List<NbpRate> Rates { get; set; } = new();
        }

        private sealed class NbpRate
        {
            public decimal Mid { get; set; }
        }
    }
}
