using Microsoft.Maui.Controls;
using System.ComponentModel;
using System.Diagnostics;

namespace BMI_Calculator
{
    public partial class MainPage : ContentPage
    {
        private BmiViewModel viewModel;

        public MainPage()
        {
            InitializeComponent();
            viewModel = new BmiViewModel();
            BindingContext = viewModel;
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            var heightInCm = heightSlider.Value;
            var weightInKg = weightSlider.Value;

            var heightInMeter = heightInCm / 100;  // Changed from * 100 to / 100

            var bmi = weightInKg / (Math.Pow(heightInMeter, 2));

            var (bmiStatus, statusColor) = GetBmiStatusAndColor(bmi);
            viewModel.SetModel(bmi, bmiStatus, statusColor, true);
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            viewModel.SetModel(0, "", Colors.Black, false);
        }

        public (string, Color) GetBmiStatusAndColor(double _bmi)
        {
            switch (_bmi)
            {
                case < 18.5:
                    return ("You Are Underweight", Colors.Blue);
                case >= 18.5 and < 25:
                    return ("You Are Normal Weight", Colors.Green);
                case >= 25 and < 30:
                    return ("You Are Overweight", Colors.Yellow);
                case >= 30:
                    return ("You Are Obese", Colors.Red);
            }
            return ("", Colors.Black);
        }
    }

    //View Model
    public class BmiViewModel : INotifyPropertyChanged
    {
        private double _bmi;
        private string _bmiStatus;
        private Color _statusColor = Colors.Black;
        private bool _isCalculated;

        public event PropertyChangedEventHandler PropertyChanged;

        public float bmi
        {
            get => (float)_bmi;
            private set
            {
                if (_bmi != value)
                {
                    _bmi = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(bmi)));
                }
            }
        }

        public string bmiStatus
        {
            get => _bmiStatus;
            private set
            {
                if (_bmiStatus != value)
                {
                    _bmiStatus = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(bmiStatus)));
                }
            }
        }

        public Color statusColor
        {
            get => _statusColor;
            private set
            {
                if (_statusColor != value)
                {
                    _statusColor = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(statusColor)));
                }
            }
        }

        public bool isCalculated
        {
            get => _isCalculated;
            private set
            {
                if (_isCalculated != value)
                {
                    _isCalculated = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(isCalculated)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(isNotCalculated)));
                }
            }
        }

        public bool isNotCalculated => !isCalculated;

        public void SetModel(double _bmi, string _bmiStatus, Color _statusColor, bool _isCalculated)
        {
            bmi =(float) _bmi;
            bmiStatus = _bmiStatus;
            statusColor = _statusColor;
            isCalculated = _isCalculated;
        }
    }
}
