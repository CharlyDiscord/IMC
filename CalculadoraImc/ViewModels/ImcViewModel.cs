using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using CalculadoraImc.Models;

namespace CalculadoraImc.ViewModels
{
    internal class ImcViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? nombre = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }
        private string _peso = "";
        public string Peso
        {
            get => _peso;
            set { _peso = value; OnPropertyChanged(); }
        }

        private string _altura = "";
        public string Altura
        {
            get => _altura;
            set { _altura = value; OnPropertyChanged(); }
        }

        private string _resultado = "";
        public string Resultado
        {
            get => _resultado;
            set { _resultado = value; OnPropertyChanged(); }
        }

        public ICommand CalcularCommand { get; }

        public ImcViewModel()
        {
            CalcularCommand = new Command(Calcular);
        }

        private void Calcular()
        {
            if (!double.TryParse(Peso, out double peso) || !double.TryParse(Altura, out double altura))
            {
                Resultado = "Por favor, ingrese valores válidos para peso y altura.";
                return;
            }

            if (peso <= 0 || altura <= 0)
            {
                Resultado = "Por favor, ingrese valores mayores a cero para peso y altura.";
                return;
            }

            var persona = new Persona { Peso = peso, Altura = altura };
            Resultado = $"IMC: {persona.CalcularIMC():F2}, Categoría: {persona.ObtenerCategoria()}";
        }


    }
}
