namespace ProyectoScoreboard
{
    public partial class MainPage : ContentPage
    {
        private int puntosA = 0;
        private int puntosB = 0;

        public int PuntosA
        {
            get => puntosA;
            set { puntosA = value; OnPropertyChanged(); }
        }
        public int PuntosB
        {
            get => puntosB;
            set { puntosB = value; OnPropertyChanged(); }
        }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

        }
        void SumarA(object sender, EventArgs e) => PuntosA++;
        void RestarA(object sender, EventArgs e) => PuntosA = Math.Max(0, PuntosA - 1);

        void SumarB(object sender, EventArgs e) => PuntosB++;
        void RestarB(object sender, EventArgs e) => PuntosB = Math.Max(0, PuntosB - 1);

        void Reset(object sender, EventArgs e)
        {
            PuntosA = 0;
            PuntosB = 0;




        }
    }
}
