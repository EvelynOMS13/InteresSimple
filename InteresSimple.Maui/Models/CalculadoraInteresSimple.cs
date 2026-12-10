using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    public class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(
            decimal capital, 
            decimal tasaInteres, 
            int periodo)
        {
            decimal tasaEnFraccion = tasaInteres / 100m; 
            return capital * tasaEnFraccion * periodo;
        }

        public static decimal CalcularImporteTotalPagado(
            decimal capital, 
            decimal tasaInteres, 
            int periodo)
        {
            decimal interes = CalcularInteresDelPeriodo(capital, tasaInteres, periodo);
            return capital + interes;
        }
    }
}
//maestro si sale XDR es porque mi windows no es latinoamericano por eso no me sale la moneda mexicana
