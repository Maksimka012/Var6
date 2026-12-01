using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://lenta.ru/parts/news/";
        public static System.Timers.Timer Timer;
        public static Stream file = File.Create("debug.txt");
        public static TextWriterTraceListener listner = new TextWriterTraceListener(file);
        public static List<News> News = new List<News>();

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(listner);
            Trace.AutoFlush = true;


            Console.WriteLine("Введите частоту");
            string timeUpdate = Console.ReadLine();
            if (timeUpdate != "")
                TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.WriteLine("Введите период");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate * 1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
        }

        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            SyncGetContent();
        }

        public static async void SyncGetContent()
        {
            string content = await GetContent();
            ParseContent(content);
        }
        public static async Task<string> GetContent()
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using (HttpWebResponse response = (HttpWebResponse) await request.GetResponseAsync())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string content = await reader.ReadToEndAsync();
                        Trace.WriteLine("Получение контента");
                        return content;
                    }
                }
            } catch (Exception ex)
            {
                Trace.WriteLine("Ошибка получения контента");
                return null;
            }
        }
        public static void ParseContent(string content)
        {
            try
            {
                News.Clear();
                Trace.WriteLine("Парсинг");
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(content);
                var doc = htmlDocument.DocumentNode;

                var listNews = doc.SelectNodes("//li[@class='parts-page__item']");

                foreach(var item in listNews)
                {
                    string name = item.SelectSingleNode(".//h3[@class='card-full-news__title']").InnerText;
                    string tag = item.SelectSingleNode(".//span[@class='card-full-news__info-item card-full-news__rubric']").InnerText;
                    string date = item.SelectSingleNode(".//time[@class='card-full-news__info-item card-full-news__date']").InnerText;
                    string src = item.SelectSingleNode(".//a[@class='card-full-news _parts-news']").GetAttributeValue("href", "");

                    DateTime nDate = DateTime.Parse(date);

                    News nNew = new News(name, tag, nDate, src);

                    News.Add(nNew);
                }

            } catch(Exception ex)
            {
                Trace.WriteLine("Ошибка парсинга" + ex.Message);
            }
        }
    }
}