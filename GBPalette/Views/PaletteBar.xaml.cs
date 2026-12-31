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
        public ObservableCollection<Color> Colors
        {
            get { return (ObservableCollection<Color>)GetValue(ColorsProperty); }
            set { SetValue(ColorsProperty, value); }
        }

        public static readonly DependencyProperty ColorsProperty =
            DependencyProperty.Register(nameof(Colors), typeof(ObservableCollection<Color>), typeof(PaletteBar), new PropertyMetadata(new ObservableCollection<Color>()));

        public int ActiveIndex
        {
            get { return (int)GetValue(ActiveIndexProperty); }
            set { SetValue(ActiveIndexProperty, value); }
        }

        public static readonly DependencyProperty ActiveIndexProperty =
            DependencyProperty.Register(nameof(ActiveIndex), typeof(int), typeof(PaletteBar), new PropertyMetadata(-1, OnActiveIndexChanged));

        public Color? ActiveColor
        {
            get { return (Color?)GetValue(ActiveColorProperty); }
            set { SetValue(ActiveColorProperty, value); }
        }

        public static readonly DependencyProperty ActiveColorProperty =
            DependencyProperty.Register(nameof(ActiveColor), typeof(Color?), typeof(PaletteBar), new PropertyMetadata(null, OnActiveColorChanged));

        public PaletteBar()
        {
            InitializeComponent();
            Colors.CollectionChanged += Colors_CollectionChanged;
        }

        private void Colors_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (ActiveIndex >= Colors.Count)
            {
                ActiveIndex = -1;
            }
        }

        private void ListViewItem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ListViewItem item = (ListViewItem)sender;
            int index = ListView.ItemContainerGenerator.IndexFromContainer(item);
            if (index >= 0)
            {
                ActiveIndex = index != ActiveIndex ? index : -1;
            }
        }

        private static void OnActiveIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PaletteBar paletteBar = (PaletteBar)d;
            int index = (int)e.NewValue;
            if (index >= 0)
            {
                paletteBar.ActiveColor = paletteBar.Colors[index];
            }
        }

        private static void OnActiveColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PaletteBar paletteBar = (PaletteBar)d;
            if (e.NewValue is Color color && paletteBar.ActiveIndex >= 0)
            {
                paletteBar.Colors[paletteBar.ActiveIndex] = color;
            }
        }
    }
}
