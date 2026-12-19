using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSat_OOP01
{
    #region IInsurable Interface
    /// <summary>Contract for anything that has an insurance cost.</summary>
    public interface IInsurable
    {
        decimal CalculateInsurance();
    }
    #endregion
}
