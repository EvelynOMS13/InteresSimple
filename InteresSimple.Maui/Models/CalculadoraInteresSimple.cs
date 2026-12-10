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
            int periodos)
        {
            decimal tasaEnFraccion = tasaInteres / 100m; 
            return capital * tasaInteres * periodos;
        }

        public static decimal CalcularImporteTotalPagado(
            decimal capital, 
            decimal tasaInteres, 
            int periodos)
        {
            decimal interes = CalcularInteresDelPeriodo(capital, tasaInteres, periodos);
            return capital + interes;
        }
    }
}
