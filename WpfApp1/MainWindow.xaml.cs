using Microsoft.Win32;
using System.Collections.ObjectModel;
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

namespace WpfApp1
{




    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        private ObservableCollection<Kurs> kursevi1 = new ObservableCollection<Kurs>();
        private ObservableCollection<Kurs> kursevi2 = new ObservableCollection<Kurs>();
        private ObservableCollection<Kurs> korpalist = new ObservableCollection<Kurs>();
        private ObservableCollection<Kategorije> kategorije1 = new ObservableCollection<Kategorije>();/// lista kategorija a svaka kategorija u sebi sadrzi listu kurseva koji spadaju u tu kategoriju


        Point startPoint = new Point();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            //relativni put nije hteo da radi kada su slike bile u istom folderu kao i exe fajl pa sam morao na malo duzi nacin da ga nadjem, radi za txt fajlove ali za jpg i png nece
            string relpath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string[] pom;
            pom = relpath.Split("bin");
            relpath = pom[0] + "slike\\";


            Kurs k1  = new Kurs(1, "fudbal", 3600, Vrsta.SPORT, true, relpath+"rnd.png");
            Kurs k2 = new Kurs(2, "plivanje", 3800, Vrsta.SPORT, false, relpath+"rnd2.jpg");
            Kurs k3 = new Kurs(3, "oot", 4600, Vrsta.PROGRAMIRANJE, true, relpath+"rnd3.jpg");
            Kurs k4 = new Kurs(4, "oop", 460, Vrsta.PROGRAMIRANJE, false, relpath+"rnd4.jpg");
            Kurs k5 = new Kurs(5, "spanski", 3600, Vrsta.JEZIK, true, relpath+"rnd5.png");
            Kurs k6 = new Kurs(6, "engleski", 3800, Vrsta.JEZIK, false, relpath+"rnd.png");
            Kurs k7 = new Kurs(7, "algebra", 4600, Vrsta.MATEMATIKA, true, relpath+"rnd2.jpg");
            Kurs k8 = new Kurs(8, "analiza", 460, Vrsta.MATEMATIKA, false, relpath+"rnd3.jpg");

 
            kursevi1.Add(k1);
            kursevi2.Add(k2);
            kursevi1.Add(k3);
            kursevi2.Add(k4);
            kursevi1.Add(k5);
            kursevi2.Add(k6);
            kursevi1.Add(k7);
            kursevi2.Add(k8);

            Kategorije vezbe = new Kategorije(1,"vezbe","praktican_rad", relpath+"rnd.png");
            vezbe.dodajkursuK(k3);
            vezbe.dodajkursuK(k4);
            vezbe.dodajkursuK(k1);
            vezbe.dodajkursuK(k2);
            Kategorije predavanja = new Kategorije(2,"predavanja","predavanja_profesora_uzivo", relpath+"rnd.png");
            predavanja.dodajkursuK(k5);
            predavanja.dodajkursuK(k6);
            predavanja.dodajkursuK(k7);
            predavanja.dodajkursuK(k8);
            Kategorije seminari = new Kategorije(3, "seminari", "predavanja_i_upoznavanje", relpath+"rnd.png");
            seminari.dodajkursuK(k3);
            seminari.dodajkursuK(k4);
            seminari.dodajkursuK(k6);

            kategorije1.Add(vezbe);
            kategorije1.Add(predavanja);
            kategorije1.Add(seminari);

   
            trvKnjige.ItemsSource = kategorije1;
            tabela13.ItemsSource = kategorije1;

            tabela1.ItemsSource = kursevi1;
            tabela2.ItemsSource = kursevi2;
          
        }




        ////////////////////////////////////////////////////////////////////////////////////////////////dugme dodaj sa ugradjenom validacijom

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {

            double n;
            if (tbNaziv.Text == "" || tbCena.Text == "" || tbVrsta.SelectedIndex == -1 || tbDostupnost.SelectedIndex == -1 || !double.TryParse(tbCena.Text, out n))
            {
                MessageBox.Show("Greska, nisu popunjeni svi podaci ili su pogresno popunjeni");
            }
            else
            {
        
                Vrsta vrstapom = new Vrsta();
                string nazivpom = tbNaziv.Text;
                double cenapom = Convert.ToDouble(tbCena.Text);
                //vrsta
                int pomi = tbVrsta.SelectedIndex;

                if (pomi==0)
                {
                    vrstapom = Vrsta.JEZIK;
                }
                else if (pomi == 1)
                {
                    vrstapom = Vrsta.PROGRAMIRANJE;
                }
                else if (pomi == 2)
                {
                    vrstapom = Vrsta.MATEMATIKA;
                }
                else if (pomi == 3)
                {
                    vrstapom = Vrsta.SPORT;
                }

                //dostupnost
                int pomi2=tbDostupnost.SelectedIndex;
                bool x = false;
                if (pomi2==0)
                {
                    x = true;
                }
                else if (pomi2 == 1)
                {
                    x = false;
                }

                //dodavanje
                if (x == false)
                {
                    int nextid  = 0;
                    int nextid2 = 0;

                    foreach (Kurs k in kursevi1)
                    {
                        if (k.Id > nextid)
                        { 
                            nextid = k.Id;
                        }
                    }
                    foreach (Kurs k2 in kursevi2)
                    {
                        if (k2.Id > nextid2)
                        {
                            nextid2 = k2.Id;
                        }
                    }

                    if (nextid > nextid2)
                    {
                        if (slikawindow.Source != null)
                        {
                            kursevi2.Add(new Kurs(nextid + 1, nazivpom, cenapom, vrstapom, x, slikawindow.Source.ToString()));
                        }
                        else
                        {
                            kursevi2.Add(new Kurs(nextid + 1, nazivpom, cenapom, vrstapom, x, ""));
                        }
                    }
                    else 
                    {
                        if (slikawindow.Source != null)
                        {
                            kursevi2.Add(new Kurs(nextid2 + 1, nazivpom, cenapom, vrstapom, x, slikawindow.Source.ToString()));
                        }
                        else
                        {
                            kursevi2.Add(new Kurs(nextid2 + 1, nazivpom, cenapom, vrstapom, x,""));
                        }
                    }
                }
                else
                {
                    int nextid = 0;
                    int nextid2 = 0;

                    foreach (Kurs k in kursevi1)
                    {
                        if (k.Id > nextid)
                        {
                            nextid = k.Id;
                        }
                    }
                    foreach (Kurs k2 in kursevi2)
                    {
                        if (k2.Id > nextid2)
                        {
                            nextid2 = k2.Id;
                        }
                    }

                    if (nextid > nextid2)
                    {
                        if(slikawindow.Source != null)
                        { 
                        kursevi1.Add(new Kurs(nextid + 1, nazivpom, cenapom, vrstapom, x, slikawindow.Source.ToString()));
                        }
                        else
                        {
                              kursevi1.Add(new Kurs(nextid + 1, nazivpom, cenapom, vrstapom, x, ""));
                        }
                    }
                    else
                    {
                        if (slikawindow.Source != null)
                        {
                            kursevi1.Add(new Kurs(nextid2 + 1, nazivpom, cenapom, vrstapom, x, slikawindow.Source.ToString()));
                        }
                        else
                        {
                            kursevi1.Add(new Kurs(nextid2 + 1, nazivpom, cenapom, vrstapom, x,""));
                        }
                    }

                }
                tbNaziv.Text = "";
                tbCena.Text = "";
                tbVrsta.SelectedIndex = -1;
                tbDostupnost.SelectedIndex = -1;
                slikawindow.Source = null;
            }

        }

        ///////////////////////////////////////////////////////////////////////////////dugme obrisi
        private void btnObrisi_Click(object sender, RoutedEventArgs e)
        {
            Kurs k = tabela1.SelectedItem as Kurs;
            kursevi1.Remove(k);

            Kurs k2 = tabela2.SelectedItem as Kurs;
            kursevi2.Remove(k2);

        }

        private void btnIzmeni_Click(object sender, RoutedEventArgs e)
        {
   
        }

        ///aktivna pretraga preko dugmeta ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        private void btnPretrazi_Click(object sender, RoutedEventArgs e)
        {
            List<Kurs> pretrazenaLista = new List<Kurs>();

            if (tbPretrazi.Text.Equals(""))
            {
                pretrazenaLista.AddRange(kursevi1);
            }
            else
            {
                foreach (Kurs st in kursevi1)
                {
                    string pom = "";
                    if (st.Vrsta == Vrsta.SPORT)
                    {
                        pom = "SPORT";
                    }
                    else if (st.Vrsta == Vrsta.MATEMATIKA)
                    {
                        pom = "MATEMATIKA";
                    }
                    else if (st.Vrsta == Vrsta.PROGRAMIRANJE)
                    {
                        pom = "PROGRAMIRANJE";
                    }
                    else if (st.Vrsta == Vrsta.JEZIK)
                    {
                        pom = "JEZIK";
                    }

                    if (st.Naziv.ToLower().Contains(tbPretrazi.Text.ToLower()) || pom.ToLower().Contains(tbPretrazi.Text.ToLower()))
                    {
                        pretrazenaLista.Add(st);

                    }
                }
            }

            tabela1.ItemsSource = pretrazenaLista.ToList();

            List<Kurs> pretrazenaLista2 = new List<Kurs>();

            if (tbPretrazi.Text.Equals(""))
            {
                pretrazenaLista2.AddRange(kursevi2);
            }
            else
            {
                foreach (Kurs st in kursevi2)
                {

                    string pom2 = "";
                    if (st.Vrsta == Vrsta.SPORT)
                    {
                        pom2 = "SPORT";
                    }
                    else if (st.Vrsta == Vrsta.MATEMATIKA)
                    {
                        pom2 = "MATEMATIKA";
                    }
                    else if (st.Vrsta == Vrsta.PROGRAMIRANJE)
                    {
                        pom2 = "PROGRAMIRANJE";
                    }
                    else if (st.Vrsta == Vrsta.JEZIK)
                    {
                        pom2 = "JEZIK";
                    }

                    if (st.Naziv.ToLower().Contains(tbPretrazi.Text.ToLower()) || pom2.ToLower().Contains(tbPretrazi.Text.ToLower()))
                    {
                        pretrazenaLista2.Add(st);

                    }
                }
            }
            tabela2.ItemsSource = pretrazenaLista2.ToList();
        }



        //drag and drop////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        private void ListView1_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(null);
        }

        private void ListView1_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePos = e.GetPosition(null);
            Vector diff = startPoint - mousePos;

            if (e.LeftButton == MouseButtonState.Pressed &&
                (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance))
            {
                ListView listView = sender as ListView;
                ListViewItem listViewItem =
                    FindAncestor<ListViewItem>((DependencyObject)e.OriginalSource);

                if (tabela1.SelectedIndex != -1)//morao sam da dodam ovaj if jer je inace brakeovalo kada se drag and dropuje radnom u listview bet da se selectuje item
                {
                    Kurs k = (Kurs)listView.ItemContainerGenerator.
                        ItemFromContainer(listViewItem);
                    DataObject dragData = new DataObject("myFormat", k);
                    DragDrop.DoDragDrop(listViewItem, dragData, DragDropEffects.Move);
                }
            }
        }

        private void ListView2_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("myFormat") || sender == e.Source)
            {
                e.Effects = DragDropEffects.None;
            }
        }
        private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            do
            {
                if (current is T)
                {
                    return (T)current;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            while (current != null);
            return null;
        }


        private void ListView2_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("myFormat"))
            {
                Kurs k = e.Data.GetData("myFormat") as Kurs;
                if (kursevi1.Contains(k))
                {
                    kursevi1.Remove(k);
                }
                else 
                {
                    kursevi2.Remove(k);
                }
                Kurs k2 = new Kurs(k.Id,k.Naziv, k.Cena, k.Vrsta, false,k.Slika);
                kursevi2.Add(k2);
            }
        }
        private void ListView1_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("myFormat"))
            {
                Kurs k = e.Data.GetData("myFormat") as Kurs;
                if (kursevi2.Contains(k))
                {
                    kursevi2.Remove(k);
                }
                else 
                {
                    kursevi1.Remove(k);
                }

                Kurs k2 = new Kurs(k.Id, k.Naziv, k.Cena, k.Vrsta, true, k.Slika);
                kursevi1.Add(k2);
            }
        }
        private void ListView1_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("myFormat") || sender == e.Source)
            {
                e.Effects = DragDropEffects.None;
            }
        }
        private void ListView2_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePos = e.GetPosition(null);
            Vector diff = startPoint - mousePos;

            if (e.LeftButton == MouseButtonState.Pressed &&
                (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance))
            {
                ListView listView = sender as ListView;
                ListViewItem listViewItem =
                    FindAncestor<ListViewItem>((DependencyObject)e.OriginalSource);

                if (tabela2.SelectedIndex != -1)//morao sam da dodam ovaj if jer je inace brakeovalo kada se drag and dropuje radnom u listview bet da se selectuje item
                {
                    Kurs k = (Kurs)listView.ItemContainerGenerator.
                        ItemFromContainer(listViewItem);
                    DataObject dragData = new DataObject("myFormat", k);
                    DragDrop.DoDragDrop(listViewItem, dragData, DragDropEffects.Move);
                }
            }
        }
        private void ListView2_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(null);
        }






        //pretraga po text changed trenutno ugaseno, koristi se samo da resetuje tabelu nakon izmene, samo vrati prvobitnu tabelu nakon backspacea, a pretraga se radi preko dugmeta ili entera, pretraga radi i kad je ova opcija upaljena ali nakon pretrage
        //ne radi drag and drop zato sto nisu vise isti itemsource za tabele 
        private void tbPretrazi_TextChanged(object sender, TextChangedEventArgs e)
        {
            List<Kurs> pretrazenaLista = new List<Kurs>();

            if (tbPretrazi.Text.Equals(""))
            {
                tabela1.ItemsSource = kursevi1;
                pretrazenaLista.AddRange(kursevi1);
            }
            else
            {
                foreach (Kurs st in kursevi1)
                {
                    string pom = "";
                    if (st.Vrsta == Vrsta.SPORT)
                    {
                        pom = "SPORT";
                    }
                    else if (st.Vrsta == Vrsta.MATEMATIKA)
                    {
                        pom = "MATEMATIKA";
                    }
                    else if (st.Vrsta == Vrsta.PROGRAMIRANJE)
                    {
                        pom = "PROGRAMIRANJE";
                    }
                    else if (st.Vrsta == Vrsta.JEZIK)
                    {
                        pom = "JEZIK";
                    }
              
                    if (st.Naziv.ToLower().Contains(tbPretrazi.Text.ToLower()) || pom.ToLower().Contains(tbPretrazi.Text.ToLower()))
                    {
                        pretrazenaLista.Add(st);

                    }
                }

                tabela1.ItemsSource = kursevi1;

                List<Kurs> pretrazenaLista2 = new List<Kurs>();

                if (tbPretrazi.Text.Equals(""))
                {
                    tabela2.ItemsSource = kursevi2;
                    pretrazenaLista2.AddRange(kursevi2);
                }
                else
                {
                    foreach (Kurs st in kursevi2)
                    {
                        string pom = "";
                        if (st.Vrsta == Vrsta.SPORT)
                        {
                            pom = "SPORT";
                        }
                        else if (st.Vrsta == Vrsta.MATEMATIKA)
                        {
                            pom = "MATEMATIKA";
                        }
                        else if (st.Vrsta == Vrsta.PROGRAMIRANJE)
                        {
                            pom = "PROGRAMIRANJE";
                        }
                        else if (st.Vrsta == Vrsta.JEZIK)
                        {
                            pom = "JEZIK";
                        }

                        if (st.Naziv.ToLower().Contains(tbPretrazi.Text.ToLower()) || pom.ToLower().Contains(tbPretrazi.Text.ToLower()))
                        {
                            pretrazenaLista2.Add(st);

                        }
                    }
                }
                tabela2.ItemsSource = kursevi2;
            }
        }


        //dugme za sliku
        private void dodajsliku_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Image files|*.bmp;*.jpg;*.png";
            openDialog.FilterIndex = 1;
            if (openDialog.ShowDialog() == true)
            {
                slikawindow.Source = new BitmapImage(new Uri(openDialog.FileName));
            }
            MessageBox.Show(slikawindow.Source.ToString());
        }

        //novi focus nakon entera
        private void tbPretrazi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)  { btnPretrazi_Click(sender, e); }
        }
        private void tbNaziv_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter) { tbCena.Focus(); }
        }
        private void tbCena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { tbVrsta.Focus(); }
        }




        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ///drugi tab
     
        private void tabela13_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          
                foreach (Kategorije ka in kategorije1)
                {
                    if (ka.Id == tabela13.SelectedIndex+1)
                    {
                        Kategorije vezbe = ka;
                        ObservableCollection<Kurs> ku = vezbe.getlist();
                        tabela23.ItemsSource = ku;

                    }
                }    
        }

        private void exportbtn_Click(object sender, RoutedEventArgs e)
        {
            StreamWriter sw = new StreamWriter("kategorije.txt");
            foreach (Kategorije ka in kategorije1)
            {
                sw.WriteLine(ka.Id +", "+ ka.Naziv + ", " + ka.Opis + ", " + ka.Slika);
            }
            sw.Close();

            StreamWriter sw2 = new StreamWriter("kursevi.txt");
            foreach (Kategorije ka in kategorije1)
            {
                if (ka.Id == tabela13.SelectedIndex + 1)
                {
                    foreach (Kurs k in ka.getlist())
                    {

                        sw2.WriteLine(k.Id + ", " + k.Naziv + ", " + k.Cena + ", " + ka.Slika);

                    }

                }
            }
            sw2.Close();
        }

        private void korpaAdd_Click(object sender, RoutedEventArgs e)
        {
            if(trvKnjige.SelectedItem != null)
            {

                Kurs k = trvKnjige.SelectedItem as Kurs;
                if (k != null)
                {
                    korpalist.Add(k);
                    korpa.ItemsSource = korpalist;
                }
               
           }



        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            korpa.ItemsSource = null;
            korpalist.Clear();
        }
    }
}