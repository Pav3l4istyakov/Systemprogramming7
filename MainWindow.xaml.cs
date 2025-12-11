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
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(3, 3);
        private readonly ReaderWriterLockSlim _rwLock = new ReaderWriterLockSlim();

        private const string FileName = "Operation.txt";
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        private void StartTasks_Click(object sender, RoutedEventArgs e)
        {
            
            for (int i = 1; i <= 5; i++)
            {
                var taskNumber = i;
                var thread = new Thread(() => AccessFile(taskNumber));
                thread.Start();
            }
        }
        private void AccessFile(int taskNumber)
        {
            
            _semaphore.Wait();

            try
            {
                
                _rwLock.EnterWriteLock();

                try
                {
                    
                    Thread.Sleep(2000);
                    File.AppendAllLines(FileName, new[] { $"Task {taskNumber}: {DateTime.Now}" });
                    SendLogMessage($"Задача {taskNumber} записала данные в файл");
                }
                finally
                {
                    _rwLock.ExitWriteLock();
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        
        private void ClearFile_Click(object sender, RoutedEventArgs e)
        {
            _rwLock.EnterWriteLock();
            try
            {
                File.Delete(FileName);
                SendLogMessage("Файл очищен");
            }
            finally
            {
                _rwLock.ExitWriteLock();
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




   

