using UniversityDomain.DataAdapters;
using UniversityDomain.Entities;
using UniversityEFDataProvider.Data;

namespace UniversityEFDataProvider.Repositories;

public class ParcoursRepository(UniversityDbContext context) : Repository<Parcours>(context), IParcoursRepository)
{
    
}