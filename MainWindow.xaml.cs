using System.IO;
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

namespace WpfSystemprogramming_7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SemaphoreSlim Semaphore = new SemaphoreSlim(3, 3);
        private ReaderWriterLockSlim Lock = new ReaderWriterLockSlim();

        private  string FileName = "Operations.txt";
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void StartTasks_Click(object sender, RoutedEventArgs e)
        {
            
            for (int i = 1; i <= 5; i++)
            {
                var TaskNumber = i;
                var Thread = new Thread(() => AccessFile(TaskNumber));
                Thread.Start();
            }
        }
        private void AccessFile(int TaskNumber)
        {
            
            Semaphore.Wait();

            try
            {
                
                Lock.EnterWriteLock();

                try
                {
                    
                    Thread.Sleep(2000);
                    File.AppendAllLines(FileName, new[] { $"Задача: {TaskNumber}" });
                    SendLogMessage($"Задача {TaskNumber} записала данные в файл");
                }
                finally
                {
                    Lock.ExitWriteLock();
                }
            }
            finally
            {
                Semaphore.Release();
            }
        }

        
        private void ClearFile_Click(object sender, RoutedEventArgs e)
        {
            Lock.EnterWriteLock();
            try
            {
                File.Delete(FileName);
                SendLogMessage("Файл очищен");
            }
            finally
            {
                Lock.ExitWriteLock();
            }
        }


        private void SendLogMessage(string message)
        {
            Dispatcher.BeginInvoke((Action)(() =>
            {
                LogListBox.Items.Insert(0, message); 
            }));
        }
    }
}




   

