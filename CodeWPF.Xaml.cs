using System;
using System.IO.Ports;
using System.Windows;
using System.Windows.Media;

namespace Porject_ICT_ReactionTimeGame
{
    public partial class MainWindow : Window
    {
        private SerialPort seriePoort = new SerialPort();

        // 0 betekent: nog geen tijd.
        private int vorigeTijd = 0;
        private int top1 = 0;
        private int top2 = 0;
        private int top3 = 0;

        public MainWindow()
        {
            InitializeComponent();
            cmbPoorten.ItemsSource = SerialPort.GetPortNames();
            seriePoort.DataReceived += SeriePoort_DataReceived;
        }

        private void btnVerbinden_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                seriePoort.PortName = cmbPoorten.Text;
                seriePoort.BaudRate = 9600;
                seriePoort.NewLine = "\r\n";
                seriePoort.Open();

                txtMelding.Text = "Klaar om te starten!";
                btnVerbinden.IsEnabled = false;
                btnStart.IsEnabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Verbinden mislukt. Kies de juiste COM-poort en controleer de Nucleo.");
            }
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                seriePoort.Write("S");
                btnStart.IsEnabled = false;
                txtTijd.Text = "- ms";
            }
            catch (Exception)
            {
                MessageBox.Show("De Nucleo is niet verbonden.");
            }
        }

        private void SeriePoort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string bericht = seriePoort.ReadLine();

            // Het venster aanpassen moet via de Dispatcher.
            Dispatcher.InvokeAsync(() => VerwerkBericht(bericht));
        }

        private void VerwerkBericht(string bericht)
        {
            if (bericht == "BEZIG")
            {
                txtMelding.Text = "Kijk naar de leds...";
                txtMelding.Foreground = Brushes.Orange;
            }
            else if (bericht == "GO")
            {
                txtMelding.Text = "REAGEER NU!";
                txtMelding.Foreground = Brushes.LimeGreen;
            }
            else if (bericht == "VALS")
            {
                txtMelding.Text = "VALSE START!";
                txtMelding.Foreground = Brushes.Red;
                btnStart.IsEnabled = true;
            }
            else if (bericht.StartsWith("TIJD:"))
            {
                // De eerste 5 tekens ("TIJD:") weglaten en er een getal van maken.
                int tijd = int.Parse(bericht.Substring(5));

                txtTijd.Text = tijd + " ms";
                txtMelding.Text = "Goed gedaan!";
                txtMelding.Foreground = Brushes.White;

                if (vorigeTijd > 0)
                {
                    txtVorige.Text = "Vorige tijd: " + vorigeTijd + " ms";
                }
                vorigeTijd = tijd;

                VoegToeAanTop3(tijd);
                btnStart.IsEnabled = true;
            }
        }

        private void VoegToeAanTop3(int tijd)
        {
            // Is de nieuwe tijd beter, dan schuiven de andere een plaats op.
            if (top1 == 0 || tijd < top1)
            {
                top3 = top2;
                top2 = top1;
                top1 = tijd;
            }
            else if (top2 == 0 || tijd < top2)
            {
                top3 = top2;
                top2 = tijd;
            }
            else if (top3 == 0 || tijd < top3)
            {
                top3 = tijd;
            }

            if (top1 > 0) txtTop1.Text = "1.  " + top1 + " ms";
            if (top2 > 0) txtTop2.Text = "2.  " + top2 + " ms";
            if (top3 > 0) txtTop3.Text = "3.  " + top3 + " ms";
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            vorigeTijd = 0;
            top1 = 0;
            top2 = 0;
            top3 = 0;

            txtTijd.Text = "- ms";
            txtVorige.Text = "Vorige tijd: -";
            txtTop1.Text = "1.  -";
            txtTop2.Text = "2.  -";
            txtTop3.Text = "3.  -";
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            seriePoort.Close();
        }
    }
}