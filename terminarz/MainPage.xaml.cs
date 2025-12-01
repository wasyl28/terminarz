namespace terminarz
{
    public partial class MainPage : ContentPage
    {
        int wybor = 0;

        public MainPage()
        {
            InitializeComponent();
            Pokaz();
        }

        void Pokaz()
        {
            if (wybor == 0)
            {
                TytulLabel.Text = "Kartkowka PrAm";
                OpisLabel.Text = "Opis kartkowki";
                DataLabel.Text = "21.02.2025";
                GodzinaLabel.Text = "09:30";
            }
            if (wybor == 1)
            {
                TytulLabel.Text = "Kartkowka Maui";
                OpisLabel.Text = "bedzie ciezko ale cos ogarniemy";
                DataLabel.Text = "09.02.2026";
                GodzinaLabel.Text = "06:30";
            }
            if (wybor == 2)
            {
                TytulLabel.Text = "Kartkowka CodeBlocks";
                OpisLabel.Text = "robimy pralke i tyle w temacie";
                DataLabel.Text = "11.12.2027";
                GodzinaLabel.Text = "07:30";
            }
        }
            private void Poprzedni(object sender, EventArgs e)
            {
                wybor--;
            if (wybor < 0)
            {
                wybor++;
            }
                Pokaz();

            }
            private void Nastepny(object sender, EventArgs e)
            { wybor++;
            if (wybor > 2)
            {
                wybor--;
            }
                Pokaz();
            }
        
        class Termin
        {
            public string Tytul {  get; set; }
            public string Opis {  get; set; }
            public string Data {  get; set; }
            public string Godzina {  get; set; }
        }

        /*private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }*/

    }

}