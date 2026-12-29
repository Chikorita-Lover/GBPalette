using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GBPalette.Views
{
    /// <summary>
    /// Interaction logic for PaletteBar.xaml
    /// </summary>
    public partial class PaletteBar : UserControl
    {
        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }

        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register(nameof(SelectedIndex), typeof(int), typeof(PaletteBar), new PropertyMetadata(-1));

        public ObservableCollection<Color> Colors
        {
            get { return (ObservableCollection<Color>)GetValue(ColorsProperty); }
            set { SetValue(ColorsProperty, value); }
        }

        public static readonly DependencyProperty ColorsProperty =
            DependencyProperty.Register(nameof(Colors), typeof(ObservableCollection<Color>), typeof(PaletteBar), new PropertyMetadata(new ObservableCollection<Color>()));

        public PaletteBar()
        {
            InitializeComponent();
        }
    }
}
