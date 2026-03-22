using ModelContextProtocol.Server;
using ModelContextProtocol.WebApi.Models;
using ModelContextProtocol.WebApi.Services;
using System.ComponentModel;

namespace ModelContextProtocol.WebApi.McpTools
{
    [McpServerToolType]
    public static class McpTool
    {

        [McpServerTool, Description("verilen şehir bilgisine göre hava durum bilgisini döndürür.")]
        public static WeatherModel GetWeather(string city, WeatherService weatherService)
        {
            var res = weatherService.GetWeather(city);
            return res;
        }
        [McpServerTool, Description("verilen bilgilere göre ödeme listesini döndürür")]

        public static List<Payment> GetPayments()
        {
            return Payment.Payments;
        }

        [McpServerTool, Description("verilen bilgilere göre satış listesini döndürür.")]
        public static List<Sale> GetSales()
        {
            return Sale.Sales;
        }
    }
}
