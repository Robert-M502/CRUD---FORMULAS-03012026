using DtaAccess.BsnLogic.Interfaces;
using DtaAccess.BsnLogic.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize]
    public class FormulasController : Controller
    {
        private readonly IFormulaService _formulaService;

        public FormulasController(IFormulaService formulaService)
        {
            _formulaService = formulaService;
        }

        // GET: /Formulas
        [Authorize(Roles = "Administradores,Usuarios")]
        public async Task<IActionResult> Index()
        {
            var formulas = await _formulaService.GetAllFormulasAsync();
            return View(formulas);
        }

        // GET: /Formulas/Details/5
        [Authorize(Roles = "Administradores,Usuarios")]
        public async Task<IActionResult> Details(int id)
        {
            var formula = await _formulaService.GetFormulaByIdAsync(id);
            if (formula == null)
                return NotFound();

            return View(formula);
        }

        [HttpGet]
        [Authorize(Roles = "Administradores")]
        public IActionResult Create()
        {
            var vm = new FormulaViewModel();

            vm.CreadoPor = User.Identity?.Name ?? "Desconocido";

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Administradores")]
        public async Task<IActionResult> Create(FormulaViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            // Mapea ViewModel a Modelo de datos
            var formula = new Formula
            {
                UnidadMedida = vm.UnidadMedida,
                CantidadTotal = vm.CantidadTotal,
                CodigoProducto = vm.CodigoProducto,
                CreadoPor = vm.CreadoPor,
                Estado = vm.Estado,
                FechaCreacion = vm.FechaCreacion,
                NombreProducto = vm.NombreProducto,
                TipoFormula = vm.TipoFormula,
                FormulaMaterials = vm.Materiales.Select(m => new FormulaMaterial
                {
                    Almacen = m.Almacen,
                    Cantidad = m.Cantidad,
                    CodigoMaterial = m.CodigoMaterial,
                    CostoUnitario = m.CostoUnitario,
                    DescripcionMaterial = m.DescripcionMaterial,
                    TipoLinea = m.TipoLinea,
                    UnidadMedida = m.UnidadMedida
                }).ToList()
            };

            await _formulaService.CreateFormulaAsync(formula);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Formulas/Edit/5
        [Authorize(Roles = "Administradores")]
        public async Task<IActionResult> Edit(int id)
        {
            var formula = await _formulaService.GetFormulaByIdAsync(id);

            if (formula == null)
                return NotFound();

            var vm = new FormulaViewModel
            {
                Id = formula.Id,
                NombreProducto = formula.NombreProducto,
                CodigoProducto = formula.CodigoProducto,
                CantidadTotal = formula.CantidadTotal,
                UnidadMedida = formula.UnidadMedida,
                Estado = formula.Estado,
                TipoFormula = formula.TipoFormula,
                FechaCreacion = formula.FechaCreacion,
                CreadoPor = formula.CreadoPor,
                Materiales = formula.FormulaMaterials.Select(m => new FormulaMaterialViewModel
                {
                    CodigoMaterial = m.CodigoMaterial,
                    DescripcionMaterial = m.DescripcionMaterial,
                    Cantidad = m.Cantidad,
                    UnidadMedida = m.UnidadMedida,
                    CostoUnitario = m.CostoUnitario,
                    Almacen = m.Almacen,
                    TipoLinea = m.TipoLinea
                }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administradores")]
        public async Task<IActionResult> Edit(FormulaViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var formula = new Formula
            {
                Id = vm.Id,
                UnidadMedida = vm.UnidadMedida,
                CantidadTotal = vm.CantidadTotal,
                CodigoProducto = vm.CodigoProducto,
                CreadoPor = vm.CreadoPor,
                Estado = vm.Estado,
                FechaCreacion = vm.FechaCreacion,
                NombreProducto = vm.NombreProducto,
                TipoFormula = vm.TipoFormula,
                FormulaMaterials = vm.Materiales.Select(m => new FormulaMaterial
                {
                    Almacen = m.Almacen,
                    Cantidad = m.Cantidad,
                    CodigoMaterial = m.CodigoMaterial,
                    CostoUnitario = m.CostoUnitario,
                    DescripcionMaterial = m.DescripcionMaterial,
                    TipoLinea = m.TipoLinea,
                    UnidadMedida = m.UnidadMedida
                }).ToList()
            };

            await _formulaService.UpdateFormulaAsync(formula);

            return RedirectToAction(nameof(Index));

        }

        // GET: /Formulas/Delete/5
        [Authorize(Roles = "Administradores")]
        public async Task<IActionResult> Delete(int id)
        {
            var formula = await _formulaService.GetFormulaByIdAsync(id);
            if (formula == null)
                return NotFound();

            return View(formula);
        }

        // POST: /Formulas/Delete/5
        [Authorize(Roles = "Administradores")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _formulaService.DeleteFormulaAsync(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
