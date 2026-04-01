using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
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

namespace arkusz
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Creature> creatures { get; set; }
        public Creature creature { get; set; }
        public static MainWindow instance { get; set; }

        public MainWindow()
        {
            instance = this;
            creatures = new ObservableCollection<Creature>();
            creatures.Add(new Creature("glacio prism", Creature.Element.glacio, Creature.Class.common, false));
            creatures.Add(new Creature("Chasm guardian", Creature.Element.havoc, Creature.Class.elite, false));
            creatures.Add(new Creature("Autopupet scout", Creature.Element.glacio, Creature.Class.elite, false));
            creatures.Add(new Creature("Crownless", Creature.Element.havoc, Creature.Class.overlord, true));
            creatures.Add(new Creature("Dreemless", Creature.Element.havoc, Creature.Class.calamity, true));
            creatures.Add(new Creature("Ovatrax", Creature.Element.havoc, Creature.Class.threnodian, false));
            DataContext = this;
            InitializeComponent();

        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Add add = new Add();
            add.ShowDialog();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (data.SelectedItem == null)
            {
                return;
            }
            Add add = new Add(data.SelectedItem as Creature);
            add.ShowDialog();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (data.SelectedItem == null)
            {
                return;
            }
            Creature creature = data.SelectedItem as Creature;
            MessageBoxResult res = MessageBox.Show("potwierdz usuniecie wpisu "+ creature.Name, "uwaga", MessageBoxButton.YesNo);
            if (res == MessageBoxResult.Yes)
            {
                creatures.Remove(data.SelectedItem as Creature);
            }
        }
    }
}