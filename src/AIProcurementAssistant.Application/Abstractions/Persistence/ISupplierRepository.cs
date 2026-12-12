using AIProcurementAssistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.Abstractions.Persistence;

/// <summary>
/// Data access for suppliers.
/// Tedarikçiler için veri erişimi.
/// </summary>
public interface ISupplierRepository : IRepository<Supplier>
{
}
