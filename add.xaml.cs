using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace arkusz
{
    /// <summary>
    /// Logika interakcji dla klasy add.xaml
    /// </summary>
    public partial class Add : Window
    {
        private List<string> elements;
        private List<string> classes;
        private Creature creature;

        public Add()
        {
            InitializeComponent();
            elements = new List<string>();
            classes = new List<string>();
            for (int i = 0; i < 6; i++)
            {
                elements.Add(((Creature.Element)i).ToString());
            }
            for (int i = 0; i < 5; i++)
            {
                classes.Add(((Creature.Class)i).ToString());
            }
            Element.ItemsSource = elements;
            Class.ItemsSource = classes;
            time.Text = DateTime.Now.ToString();
            DataContext = this;
        }
        public Add(Creature creature) : this() 
        {        
            name.Text = creature.Name;
            Element.SelectedIndex = (int)creature.element;
            Class.SelectedIndex = (int)creature.CClass;
            Check.IsChecked = creature.HumanLike;
            time.SelectedDate = creature.TimeSpotted;
            this.creature = creature;

            AddB.Content = "Confirm";
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (creature != null)
            {
                Creature newCreature = new Creature(name.Text, (Creature.Element)Element.SelectedIndex, (Creature.Class)Class.SelectedIndex, (bool)Check.IsChecked, time.SelectedDate.Value);
                MainWindow.instance.creatures.Insert(MainWindow.instance.creatures.IndexOf(creature), newCreature);
                MainWindow.instance.creatures.Remove(creature);
                creature = newCreature;
            }
            else
            {
                MainWindow.instance.creatures.Add(new Creature(name.Text, (Creature.Element)Element.SelectedIndex, (Creature.Class)Class.SelectedIndex, (bool)Check.IsChecked, time.SelectedDate.Value));
            }
        }        
}
}
