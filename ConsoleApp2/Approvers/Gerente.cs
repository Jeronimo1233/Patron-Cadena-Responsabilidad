using System;

namespace SistemaVacaciones
{
    public class Gerente : JefeBase
    {
        public override void Revisar(Solicitud pedido)
        {
            if (pedido.Dias <= 7)
                Console.WriteLine($"[Gerente] Permiso de {pedido.Dias} días para {pedido.Empleado} concedido.");
            else if (SiguienteJefe != null)
                SiguienteJefe.Revisar(pedido);
        }
    }
}