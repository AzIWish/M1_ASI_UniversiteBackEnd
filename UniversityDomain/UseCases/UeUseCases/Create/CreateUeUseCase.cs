using UniversityDomain.Entities;
using UniversityDomain.Util;
using UniversityDomain.DataAdapters.DataAdaptersFactory;
using UniversityDomain.Exceptions.UeExceptions;

namespace UniversityDomain.UseCases.UeUseCases.Create;

public class CreateUeUseCase(IRepositoryFactory factory)
{
    public async Task<Ue> ExecuteAsync(string numeroUe, string intitule)
    {
        var ue = new Ue{NumeroUe = numeroUe, Intitule = intitule};
        return await ExecuteAsync(ue);
    }
    
    public async Task<Ue> ExecuteAsync(Ue uniteEnseignement)
    {
        await CheckBusinessRules(uniteEnseignement);
        Ue ue = await factory.UeRepository().CreateAsync(uniteEnseignement);
        factory.SaveChangesAsync().Wait();
        return ue;
    }


    private async Task CheckBusinessRules(Ue uniteEnseignement)
    {
        ArgumentNullException.ThrowIfNull(uniteEnseignement);
        ArgumentNullException.ThrowIfNull(uniteEnseignement.NumeroUe);
        ArgumentNullException.ThrowIfNull(uniteEnseignement.Intitule);  
        
        //nom non null, pas même nom, intitulé plus long que 3 caractères
        if (string.IsNullOrWhiteSpace(uniteEnseignement.Intitule))
        {
            throw new NotNullNomUeException(uniteEnseignement.Intitule + " - l'intitulé de l'ue ne doit pas être vide.");
        }
        
        List<Ue> existant = await factory.UeRepository().FindByConditionAsync(u =>u.Intitule.Trim().ToLower() == uniteEnseignement.Intitule.Trim().ToLower()
            && u.NumeroUe == uniteEnseignement.NumeroUe);
        
        if (existant is {Count:>0}) throw new DuplicateUeException(uniteEnseignement.Intitule + " - Cette unité d'enseignement existe déjà.");
        
    }
    
}