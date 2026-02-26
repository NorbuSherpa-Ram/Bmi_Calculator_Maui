namespace BMI_Calculator.Controls;

public partial class GenderControl : ContentView
{
    public static readonly BindableProperty IconImageSourceProperty = BindableProperty.Create(
    nameof(ImageSource), // name 
    typeof(string), // return type
    typeof(GenderControl), //
    string.Empty); // default value

    public static readonly BindableProperty GenderLabelTextProperty = BindableProperty.Create(
    nameof(LabelText), // name 
    typeof(string), // return type
    typeof(GenderControl), //
     string.Empty); // default value


    public static readonly BindableProperty ColorProperty = BindableProperty.Create(
    nameof(ColorString), // name
    typeof(string), // return type
    typeof(GenderControl), //
    string.Empty,
    propertyChanged: OnColorChanged); // default value

    public GenderControl()
    {
        InitializeComponent();
    }

    public string ImageSource
    {
        get => (string)GetValue(IconImageSourceProperty);
        set => SetValue(IconImageSourceProperty, value);
    }
    public string LabelText
    {
        get => (string)GetValue(GenderLabelTextProperty);
        set => SetValue(GenderLabelTextProperty, value);
    }

    //Used In Image Color In Tutorial 4
    public String ColorString
    {
        get => (string)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public Color _tintColor = Colors.White;


    public Color TintColor
    {
        get => _tintColor;
        set
        {
            if (_tintColor != value)
            {
                _tintColor = value;
                OnPropertyChanged(nameof(TintColor));
            }
        }
    }

    private static void OnColorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is GenderControl control && newValue is string color)
        {
            if (oldValue != newValue && string.IsNullOrEmpty(color) == false)
            {
                try
                {
                    Color colorObj = Color.FromArgb(color);
                    control.TintColor = colorObj;
                }
                catch (FormatException)
                {
                    control.TintColor = Colors.Black;
                }
            }
        }
    }
}