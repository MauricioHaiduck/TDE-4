using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace RadioButtons
{
    public class CurrencyConverter
    {
        private readonly HttpClient _httpClient;

        public CurrencyRates ratesUSD;
        public string USDtoEUR;
        public string USDtoBRL;


        public CurrencyRates ratesBRL;
        public string BRLtoUSD;
        public string BRLtoEUR;


        public CurrencyRates ratesEUR;
        public string EURtoBRL;
        public string EURtoUSD;


        public CurrencyConverter()
        {
            _httpClient = new HttpClient();

            GetAllCurrencyRates();
        }

        public async Task<CurrencyRates> GetRatesAsync(string baseCurrency)
        {
            try
            {
                var url = $"https://open.er-api.com/v6/latest/{baseCurrency}";

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var jsonString = await response.Content.ReadAsStringAsync();

                CurrencyStorage.Save(baseCurrency, jsonString);

                return JsonSerializer.Deserialize<CurrencyRates>(jsonString);
            }
            catch (Exception ex)
            {
                var jsonString = CurrencyStorage.Load(baseCurrency);

                if (jsonString == null)
                    throw new Exception($"Falha ao tentar desserializar!");

                return JsonSerializer.Deserialize<CurrencyRates>(jsonString);
            }
        }

        private async void GetAllCurrencyRates()
        {
            ratesUSD = await GetRatesAsync("USD");
            ratesBRL = await GetRatesAsync("BRL");
            ratesEUR = await GetRatesAsync("EUR");

            // Peso Argentino (ARS)
        }

        public decimal ConvertValue(decimal amount, string from, string to)
        {
            // 1. Modificar a função para que os Pickers aceitem mais do
            // que 3 tipos de moeda.

            CurrencyRates rates;

            if (from == "USD")
                rates = ratesUSD;
            else if (from == "EUR")
                rates = ratesEUR;
            else
                rates = ratesBRL;

            if (from == to)
                return amount;
            else
                return amount / rates.rates[from] * rates.rates[to];
        }
        // 2. Criar uma classe para salvar e para ler
        // todos os dados das cotações em  
        // arquivos no dispositivo no formato da string JSON
        // São 3 arquivos. Um para cada moeda.
        // Permite que o aplicativo funcione tanto Online quanto Offline


    }
}
