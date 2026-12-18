using UniversityDomain.DataAdapters;
using UniversityDomain.Entities;
using UniversityEFDataProvider.Data;

namespace UniversityEFDataProvider.Repositories;

public class NoteRepository(UniversityDbContext context) : Repository<Note>(context), INoteRepository
{
    
}