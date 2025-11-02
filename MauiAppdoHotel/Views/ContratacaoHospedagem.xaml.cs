using Microsoft.Maui.Controls;
using System;

namespace MauiAppHotel.Views
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        public ContratacaoHospedagem()
        {
            InitializeComponent();

            // data atual no label
            lblData.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // datas minimas 
            dtpck_checkin.MinimumDate = DateTime.Now;
            dtpck_checkout.MinimumDate = DateTime.Now;
        }

        private async void BtnAvancar_Clicked(object sender, EventArgs e)
        {
            int adultos = (int)stp_adultos.Value;
            int criancas = (int)stp_criancas.Value;
            string suiteSelecionada = pck_quarto.SelectedItem?.ToString() ?? "Nenhuma";
            DateTime checkin = dtpck_checkin.Date;
            DateTime checkout = dtpck_checkout.Date;

            if (checkout <= checkin)
            {
                await DisplayAlert("Erro", "A data de check-out deve ser posterior ao check-in.", "OK");
                return;
            }

            int totalDias = (checkout - checkin).Days;
            await DisplayAlert("Resumo",
                $"Adultos: {adultos}\nCrianças: {criancas}\nSuíte: {suiteSelecionada}\nCheck-in: {checkin:d}\nCheck-out: {checkout:d}\nTotal de dias: {totalDias}",
                "OK");
        }

        private async void BtnSobre_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Views.Sobre());
        }
    }
}
