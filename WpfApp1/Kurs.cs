using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    enum Vrsta
    {
        SPORT,JEZIK,MATEMATIKA,PROGRAMIRANJE
    }

    internal class Kurs : INotifyPropertyChanged
    {

        private int id;
        private string naziv;
        private double cena;
        private Vrsta vrsta;
        private bool dostupnost;
        private string putslike;
     

        public event PropertyChangedEventHandler PropertyChanged;

        public Kurs( int id,string naziv, double cena, Vrsta vrsta, bool dostupnost,string putslike)
        {
            this.id = id;
            this.naziv = naziv;
            this.cena = cena;
            this.vrsta = vrsta;
            this.dostupnost = dostupnost;
            this.putslike = putslike;
        }

        public Kurs()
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
                    this.NotifyPropertyChanged("Id");
                }
            }
        }

        public string Slika
        {
            get { return this.putslike; }
            set
            {
                if (this.putslike != value)
                {
                    this.putslike = value;
                    this.NotifyPropertyChanged("Slika");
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
                    this.NotifyPropertyChanged("Naziv");
                }
            }
        }

        public double Cena
        {
            get { return this.cena; }
            set
            {
                if (this.cena != value)
                {
                    this.cena = value;
                    this.NotifyPropertyChanged("Cena");
                }
            }
        }

        public Vrsta Vrsta
        {
            get { return this.vrsta; }
            set
            {
                if (this.vrsta != value)
                {
                    this.vrsta = value;
                    this.NotifyPropertyChanged("Vrsta");
                }
            }
        }
        public bool Dostupnost
        {
            get { return this.dostupnost; }
            set
            {
                if (this.dostupnost != value)
                {
                    this.dostupnost = value;
                    this.NotifyPropertyChanged("Dostupnost");
                }
            }
        }

        private void NotifyPropertyChanged(string v)
        {
            throw new NotImplementedException();
        }



    }



}
