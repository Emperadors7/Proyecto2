using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto2
{
    /// Genera y valida códigos de carné usando un vector de control configurable.
    /// Estructura del código: Fecha(4) + IDCarrera(2) + Correlativo(3) + Verificador(1)
    public class CalculadoraCodigo
    {
        public List<int> VectorControl {  get; private set; }
        public CalculadoraCodigo()
        {
            VectorControl = new List<int> { 1, 3, 1, 5, 1, 7, 1, 9, 1, 1};
        }
        public string GenerarCodigo(string fecha, string idCarrera, string correlativo)
        {
            string datoBase = $"{fecha}{idCarrera}{correlativo}";
            int digitoVerificador = CalcularDigitoVerificador(datoBase);
            return $"{datoBase}{digitoVerificador}";
        }
        private int CalcularDigitoVerificador(string datoBase)
        {
            // 0. Inicializar la suma y un índice para el vector
            int suma = 0;
            int indiceVector = 0;

            foreach (char c in datoBase)
            {
                // Índice separado porque solo contamos dígitos válidos
                if (char.IsDigit(c) && indiceVector < VectorControl.Count)
                {
                    suma += (c - '0') * VectorControl[indiceVector];
                    indiceVector++;
                }
            }

            // Retornar el módulo 10 para obtener un solo dígito verificador
            return suma % 10;
        }
        public bool ActualizarVectorControl(string nuevoVector)
        {
            string[] partes = nuevoVector.Split(',');
            if (partes.Length != 10) return false;

            List<int> temporal = new List<int>();
            foreach (var parte in partes)
            {
                if (!int.TryParse(parte.Trim(), out int numero)) return false;
                temporal.Add(numero);
            }
            VectorControl = temporal;
            return true;
        }
    }
}