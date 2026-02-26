namespace BMI_Calculator.Controls;

public partial class BmiButtonControl : ContentView
{

    public static readonly BindableProperty IconImageSourceProperty = BindableProperty.Create(
    nameof(ImageSource),
    typeof(string),
    typeof(BmiButtonControl),
    string.Empty);

    public BmiButtonControl()
    {
        InitializeComponent();
    }

    public string ImageSource
    {
        get => (string)GetValue(IconImageSourceProperty);
        set => SetValue(IconImageSourceProperty, value);
    }

    // Expose a public event so consumers of this control can subscribe
    public event EventHandler OnClicked;

    // This method matches the XAML: Clicked="OnButtonPressd"
    public void OnButtonPressd(object? sender, EventArgs e)
    {
        // Forward the event to any subscribers of the control
        OnClicked?.Invoke(this, e);
    }

}