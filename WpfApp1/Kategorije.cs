using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp1
{


    internal class Kategorije : INotifyPropertyChanged
    {

        private int id;
        private string naziv;
        private string opis;
        private string putslike;
     

        public event PropertyChangedEventHandler PropertyChanged;

        public Kategorije(int id, string naziv, string opis, string putslike)
        {
            this.id = id;
            this.naziv = naziv;
            this.opis = opis;
            this.putslike = putslike;

            kurseviK = new ObservableCollection<Kurs>();
    }

        public Kategorije()
        {
        
        }

        public int Id
        {
            get { return this.id; }
            set
            {
                if (this.id != value)
                {
                    this.id = value;
                    this.NotifyPropertyChanged("IdK");
                }
            }
        }

        public ObservableCollection<Kurs> kurseviK
        {
            get;
            set;
        }



        public void dodajkursuK(Kurs k)
        { 
            kurseviK.Add(k);

          
        }

        public ObservableCollection<Kurs> getlist()
        { 
            return kurseviK;
        }

        public string Slika
        {
            get { return this.putslike; }
            set
            {
                if (this.putslike != value)
                {
                    this.putslike = value;
                    this.NotifyPropertyChanged("SlikaK");
                }
            }
        }


        public string Naziv
        {
            get { return this.naziv; }
            set
            {
                if (this.naziv != value)
                {
                    this.naziv = value;
                    this.NotifyPropertyChanged("NazivK");
                }
            }
        }


        public string Opis
        {
            get { return this.opis; }
            set
            {
                if (this.opis != value)
                {
                    this.opis = value;
                    this.NotifyPropertyChanged("OpisK");
                }
            }
        }




        private void NotifyPropertyChanged(string v)
        {
            throw new NotImplementedException();
        }



    }
}



