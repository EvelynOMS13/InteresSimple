using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _capital;

        [ObservableProperty]
        private string _tasaInteres;

        [ObservableProperty]
        private string _periodo;

        [ObservableProperty]
        private string _interesDelPeriodo;

        [ObservableProperty]
        private string _importeTotal;

        public MainViewModel()
        {
            Limpiar();
        }

        [RelayCommand]
        public void Calcular()
        {
            decimal capital;
            decimal tasaInteres;
            int periodo;

            bool capitalEsValido = decimal.TryParse(Capital, out capital);
            bool tasaInteresEsValido = decimal.TryParse(TasaInteres, out  tasaInteres);
            bool periodoEsValido = int.TryParse(Periodo, out periodo);

            if (capitalEsValido 
                && tasaInteresEsValido 
                && periodoEsValido)
            {
                decimal interes = CalculadoraInteresSimple.CalcularInteresDelPeriodo(
                    capital,
                    tasaInteres,
                    periodo);
                decimal Total = CalculadoraInteresSimple.CalcularImporteTotalPagado(
                    capital,
                    tasaInteres,
                    periodo);

                InteresDelPeriodo = interes.ToString("C2");
                ImporteTotal = Total.ToString("C2");
            }

        }

        [RelayCommand]
        public void Limpiar()
        {
            Capital = string.Empty;
            TasaInteres = string.Empty;
            Periodo = string.Empty;
            InteresDelPeriodo = string.Empty;
            ImporteTotal = string.Empty;
        }

    }
}
