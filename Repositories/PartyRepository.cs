using Volvelle.Entiites.Models;
using System.Collections.Generic;

namespace Volvelle.Repositories;

public interface PartyRepository : Repository<Party>
{
    List<Party> GetSelectedParties();
}
