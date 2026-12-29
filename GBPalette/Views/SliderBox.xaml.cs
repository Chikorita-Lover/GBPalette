using System.Windows;
using System.Windows.Controls;

namespace GBPalette.Views
{
    /// <summary>
    /// Interaction logic for SliderBox.xaml
    /// </summary>
    public partial class SliderBox : UserControl
    {
        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(int), typeof(SliderBox));

        public SliderBox()
        {
            InitializeComponent();
        }
    }
}
