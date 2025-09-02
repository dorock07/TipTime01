namespace TipTime
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void QuinzeBtn_Clicked(object sender, EventArgs e)
        {
            PorcentagemSlider.Value = 15;
        }

        private void VinteBtn_Clicked(object sender, EventArgs e)
        {
            PorcentagemSlider.Value = 20;
        }

        private void RoundDownBtn_Clicked(object sender, EventArgs e)
        {

        }

        private void RoundUpBtn_Clicked(object sender, EventArgs e)
        {

        }

        private void PorcentagemSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            /*double valor = Double.Parse(ValorTotalEntry.Text);
            int porcent = (int)PorcentagemSlider.Value;
            var gorjeta = */

            /*ValorGorjetaLabel = valor * (porcent/100);
            return ValorGorjetaLabel.Text;*/
        }
    }
}