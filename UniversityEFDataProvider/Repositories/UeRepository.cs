using UniversityDomain.DataAdapters;
using UniversityDomain.Entities;
using UniversityEFDataProvider.Data;

namespace UniversityEFDataProvider.Repositories;

public class UeRepository(UniversityDbContext context) : Repository<Ue>(context), IUeRepository)
{
    
}