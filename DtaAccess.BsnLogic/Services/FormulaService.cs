using DtaAccess.BsnLogic.Interfaces;
using DtaAccess.BsnLogic.Models;
using DtaAccess.BsnLogic.Core;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DtaAccess.BsnLogic.Services
{
    public class FormulaService : IFormulaService
    {
        private readonly ApplicationDbContext _context;

        public FormulaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Formula>> GetAllFormulasAsync()
        {
            return await _context.Formulas
                                 .Include(f => f.FormulaMaterials)
                                 .ToListAsync();
        }

        public async Task<Formula?> GetFormulaByIdAsync(int id)
        {
            return await _context.Formulas
                                 .Include(f => f.FormulaMaterials)
                                 .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Formula>  CreateFormulaAsync(Formula formula)
        {
            _context.Formulas.Add(formula); 
            await _context.SaveChangesAsync();
            return formula;
        }

        /*
        public async Task UpdateFormulaAsync(Formula formulaVm)
        {
            var formula = await _context.Formulas
                .Include(f => f.FormulaMaterials)
                .FirstOrDefaultAsync(f => f.Id == formulaVm.Id);

            if (formula == null)
                throw new Exception("Fórmula no encontrada");

            // Actualizar enc
            formula.NombreProducto = formulaVm.NombreProducto;
            formula.CodigoProducto = formulaVm.CodigoProducto;
            formula.UnidadMedida = formulaVm.UnidadMedida;
            formula.CantidadTotal = formulaVm.CantidadTotal;
            formula.Estado = formulaVm.Estado;

            // Borrar y recrear materiales
            _context.FormulaMaterials.RemoveRange(formula.FormulaMaterials);
            formula.FormulaMaterials = formulaVm.FormulaMaterials;
            await _context.SaveChangesAsync();
        }
        */

        public async Task UpdateFormulaAsync(Formula vm)
        {
            var formula = await _context.Formulas
                .Include(f => f.FormulaMaterials)
                .FirstOrDefaultAsync(f => f.Id == vm.Id);

            if (formula == null)
                throw new Exception("Fórmula no encontrada");

            formula.NombreProducto = vm.NombreProducto;
            formula.CodigoProducto = vm.CodigoProducto;
            formula.CantidadTotal = vm.CantidadTotal;
            formula.UnidadMedida = vm.UnidadMedida;
            formula.Estado = vm.Estado;
            formula.TipoFormula = vm.TipoFormula;

            _context.FormulaMaterials.RemoveRange(formula.FormulaMaterials);

            formula.FormulaMaterials = vm.FormulaMaterials.Select(m => new FormulaMaterial
            {
                CodigoMaterial = m.CodigoMaterial,
                DescripcionMaterial = m.DescripcionMaterial,
                Cantidad = m.Cantidad,
                UnidadMedida = m.UnidadMedida,
                CostoUnitario = m.CostoUnitario,
                Almacen = m.Almacen,
                TipoLinea = m.TipoLinea
            }).ToList();

            await _context.SaveChangesAsync();
        }


        public async Task DeleteFormulaAsync(int id)
        {
            var formula = await _context.Formulas.Include(f => f.FormulaMaterials).FirstOrDefaultAsync(f => f.Id == id);
            if (formula != null)
            {
                _context.FormulaMaterials.RemoveRange(formula.FormulaMaterials);
                _context.Formulas.Remove(formula);
                await _context.SaveChangesAsync();
            }
        }
    }
}
