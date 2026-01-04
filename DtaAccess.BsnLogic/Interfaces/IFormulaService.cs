using System.Collections.Generic;
using System.Threading.Tasks;
using DtaAccess.BsnLogic.Models;

 
namespace DtaAccess.BsnLogic.Interfaces
{
    public interface IFormulaService
    {
        Task<IEnumerable<Formula>> GetAllFormulasAsync();
        Task<Formula?> GetFormulaByIdAsync(int id);
        Task<Formula> CreateFormulaAsync(Formula formula);
        Task UpdateFormulaAsync(Formula formula);
        Task DeleteFormulaAsync(int id);

    }
}
