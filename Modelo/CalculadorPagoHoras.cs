using System;
using System.Collections.Generic;
using System.Linq;
using MODELO;

namespace Modelo_Ids
{
    public class CalculadorPagoHoras : CalculadorPago
    {
        public override void CalcularMonto(PagoDetalle pago)
        {
            if (pago.Ticket is not Ticket_Diario ticket)
                return;

            if (ticket.Tarifas == null || !ticket.Tarifas.Any())
                throw new InvalidOperationException("El ticket no tiene tarifas asignadas");

            double totalMinutos = ticket.Horas * 60 + ticket.Minutos;

            var tarifas = ticket.Tarifas
                .OrderByDescending(t => t.TipoFraccion.Minutos)
                .ToList();

            decimal montoPorFracciones = 0;
            double minutosRestantes = totalMinutos;

            while (minutosRestantes > 0)
            {
                var tarifa = tarifas
                    .FirstOrDefault(t => t.TipoFraccion.Minutos <= minutosRestantes)
                    ?? tarifas.Last();

                montoPorFracciones += tarifa.Precio;
                minutosRestantes -= tarifa.TipoFraccion.Minutos;
            }

            if (ticket.TopeDiario != null
                && totalMinutos >= ticket.TopeDiario.MinutosMaximo
                && montoPorFracciones > ticket.TopeDiario.Precio)
            {
                pago.Monto += ticket.TopeDiario.Precio;
                pago.Detalle = "Pago estadía (tope diario aplicado)";
            }
            else
            {
                pago.Monto += montoPorFracciones;
                pago.Detalle = "Pago estadía por fracciones";
            }
        }
    }
}