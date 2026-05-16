using System.Collections.Generic;
using Warehouse.Core.Models;

namespace Warehouse.Core.Interfaces;

public interface IOrganizationService
{
    IReadOnlyList<Organization> GetAll();
    Organization? GetById(int id);
    void Add(Organization org);
    void Update(Organization org);
    void Delete(int id);
}