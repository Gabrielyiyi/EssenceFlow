using EssenceFloww.Data;
using EssenceFloww.Models;
using Microsoft.EntityFrameworkCore;

namespace EssenceFloww.Services
{
    public class ServicioAutomatizacion
    {
        private readonly ApplicationDbContext _context;

        public ServicioAutomatizacion(ApplicationDbContext context)
        {
            _context = context;
        }

        // ResultObject para mostrar en el Dashboard de Admin
        public class ResultadoProceso
        {
            public int TotalProcesados { get; set; }
            public int EnviosGenerados { get; set; }
            public List<string> Errores { get; set; } = new List<string>();
        }

        /// <summary>
        /// ESTE ES EL NÚCLEO DEL NEGOCIO.
        /// Se ejecuta una vez al mes para generar los envíos.
        /// </summary>
        public async Task<ResultadoProceso> GenerarCicloEnviosMensual()
        {
            var resultado = new ResultadoProceso();

            // 1. Identificar Clientes Activos
            // Nota: En Identity el ID es string.
            var clientesActivos = await _context.Users
                .Include(u => u.PerfilOlfativo)
                .Where(u => u.PlanSuscripcion == "Basico" || u.PlanSuscripcion == "Premium")
                .ToListAsync();

            foreach (var cliente in clientesActivos)
            {
                resultado.TotalProcesados++;

                // Validar que tenga perfil olfativo
                if (cliente.PerfilOlfativo == null)
                {
                    resultado.Errores.Add($"Cliente {cliente.Email} no tiene Quiz completado.");
                    continue;
                }

                // 2. Determinar cuántas muestras enviar (Ej. Básico=3, Premium=5)
                int cantidadMuestras = cliente.PlanSuscripcion == "Premium" ? 5 : 3;
                int mlPorMuestra = 10; // 10ml por decant

                // 3. Obtener historial de los últimos 12 meses para NO REPETIR
                var fechaLimite = DateTime.UtcNow.AddMonths(-12);
                var perfumesYaEnviadosIds = await _context.HistorialEnvios
                    .Where(h => h.UserId == cliente.Id && h.FechaEnvio > fechaLimite)
                    .Select(h => h.PerfumeId)
                    .ToListAsync();

                // 4. ALGORITMO DE SELECCIÓN (Matching)
                // Busca perfumes que:
                // a) Tengan Stock suficiente
                // b) No se hayan enviado recientemente
                // c) Coincidan con Familia Preferida (Prioridad 1)
                // d) NO sean de la Familia No Deseada

                var candidatos = await _context.Perfumes
                    .Where(p => p.StockMuestrasMl >= mlPorMuestra) // Check Stock
                    .Where(p => !perfumesYaEnviadosIds.Contains(p.PerfumeId)) // Check Historial
                    .Where(p => p.FamiliaOlfativa != cliente.PerfilOlfativo.FamiliaNoDeseada) // Check Gustos Negativos
                    .OrderByDescending(p => p.FamiliaOlfativa == cliente.PerfilOlfativo.FamiliaPreferida) // Priorizar gusto
                    .ThenBy(r => Guid.NewGuid()) // Randomizar el resto para variedad
                    .Take(cantidadMuestras)
                    .ToListAsync();

                // 5. Generar Órdenes y Descontar Stock
                if (candidatos.Count < cantidadMuestras)
                {
                    resultado.Errores.Add($"Stock insuficiente o falta de variedad para cliente {cliente.Email}. Se encontraron solo {candidatos.Count}.");
                    // Aquí podrías decidir enviar lo que haya o saltar al cliente.
                }

                foreach (var perfume in candidatos)
                {
                    // A. Descontar Inventario
                    perfume.StockMuestrasMl -= mlPorMuestra;

                    // B. Crear Registro en Historial (Picking List)
                    var envio = new HistorialEnvio
                    {
                        UserId = cliente.Id,
                        PerfumeId = perfume.PerfumeId,
                        FechaEnvio = DateTime.UtcNow,
                        CalificacionCliente = null
                    };

                    _context.HistorialEnvios.Add(envio);
                    resultado.EnviosGenerados++;
                }
            }

            // Guardar todos los cambios en la BD en una sola transacción
            await _context.SaveChangesAsync();

            return resultado;
        }

        // Método para el Upsell (Compra de Botella Completa)
        public async Task<bool> ComprarBotella(string userId, int perfumeId)
        {
            var perfume = await _context.Perfumes.FindAsync(perfumeId);

            if (perfume == null || perfume.StockBotellas < 1)
                return false; // Sin stock

            // Crear pedido
            var pedido = new PedidoBotella
            {
                UserId = userId,
                PerfumeId = perfumeId,
                PrecioVenta = 120.00m, // Precio ejemplo, debería venir de la BD
                Estado = "Procesando"
            };

            // Restar stock físico
            perfume.StockBotellas -= 1;

            _context.PedidosBotellas.Add(pedido);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
