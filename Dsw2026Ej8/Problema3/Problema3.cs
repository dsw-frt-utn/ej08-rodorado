using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema3
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copiaValor = originalValue;
            copiaValor++;

            Product copiaProducto = product;
            copiaProducto.SetDescription("Modificado");

            return $"{originalValue}-{copiaValor}-{product.GetDescription()}";
        }
    }
}
