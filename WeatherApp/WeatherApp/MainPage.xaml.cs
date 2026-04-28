using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WeatherApp
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient client=new HttpClient();      

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnGetWeatherClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CityEntry.Text))
            {
                WeatherLabel.Text = "Пожалуйста, введите название города!";
                return;
            }
            try
            {
                LoadingIndicator.IsVisible = true;
                LoadingIndicator.IsRunning = true;
                WeatherLabel.Text = "Загрузка данных...";

                string apiKey = "your_api_key";
                string city = CityEntry.Text.Trim();
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";
                string json = await client.GetStringAsync(url);
                var weatherData = JsonSerializer.Deserialize<WeatherData>(json);
                if (weatherData != null && weatherData.Weather != null && weatherData.Weather.Length > 0)
                {
                    WeatherLabel.Text = $"{weatherData.Main.Temp}С, {weatherData.Weather[0].Description}";
                }
                else
                {
                    WeatherLabel.Text = "Не удалось получить данные о погоде";
                }
            }
            catch (HttpRequestException)
            {
                WeatherLabel.Text = "Ошибка сети. Проверьте подключение к интернету.";
            }
            catch (JsonException)
            {
                WeatherLabel.Text = "Ошибка обработки данных от сервера.";
            }
            catch (Exception ex) 
            {
                WeatherLabel.Text=$"Ошибка: {ex.Message}";
            }
            finally
            {
                LoadingIndicator.IsVisible = false;
                LoadingIndicator.IsRunning= false;
            }
           
        }
    }
    public class WeatherData
    {
        [JsonPropertyName("main")]
        public MainData Main {  get; set; }
        [JsonPropertyName("weather")]
        public WeatherInfo[] Weather { get; set; }
    }

    public class MainData
    {
        [JsonPropertyName("temp")]
        public double Temp {  get; set; }
    }
    public class WeatherInfo
    {
        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

}
