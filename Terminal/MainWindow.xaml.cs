using Common;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Terminal
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static List<News> News = new List<News>();
        public MainWindow()
        {
            InitializeComponent();
        }
        public void LoadNews()
        {
            parentNews.Items.Clear();
            foreach(var item in News)
            {
                parentNews.Items.Add(item);
            }
        }
        public void GetContent()
        {
            IPAddress ip = IPAddress.Parse("127.0.0.1");
            IPEndPoint end = new IPEndPoint(ip, 5000);
            Socket listner = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listner.Connect(end);
            if (listner.Connected)
            {
                Command command = new Command() { Message = "start" };
                string strCommand = JsonConvert.SerializeObject(command);
                byte[] Bytes = Encoding.UTF8.GetBytes(strCommand);
                listner.Send(Bytes);

                byte[] buffer = new byte[10000];
                int length = listner.Receive(buffer);
                string response = Encoding.UTF8.GetString(buffer,0,length);
                News = JsonConvert.DeserializeObject<List<News>>(response);
                LoadNews();
            }
            listner.Close();
        }

        private void Get(object sender, RoutedEventArgs e)
        {
            GetContent();
        }
    }
}