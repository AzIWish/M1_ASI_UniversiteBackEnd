using UniversityDomain.DataAdapters.DataAdaptersFactory;
using UniversityDomain.Entities;
using UniversityDomain.Exceptions.NoteExceptions;

namespace UniversityDomain.UseCases.NoteUseCases.Create;

public class CreateNoteUseCase(IRepositoryFactory factory)
{
    public async Task<Note> ExecuteAsync(float valeur, long etudiantId, long ueId)
    {
        var note = new Note{Valeur = valeur,  EtudiantId = etudiantId, UeId = ueId};
        return await ExecuteAsync(note);
    }
    public async Task<Note> ExecuteAsync(Note note)
    {
        await CheckBusinessRules(note);
        Note nt = await factory.NoteRepository().CreateAsync(note);
        factory.NoteRepository().SaveChangesAsync().Wait();
        return nt;
    }

    private async Task CheckBusinessRules(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(note.Valeur);
        ArgumentNullException.ThrowIfNull(note.EtudiantId);
        ArgumentNullException.ThrowIfNull(note.UeId);
        
        //La note doit être comprise entre 0 et 20.
        if (note.Valeur > 20 || note.Valeur < 0) throw new OutOfBoundsNoteException(note.Valeur + "La note doit être comprise entre 0 et 20.");
        
        //Si l'étudiant a déjà une note dans cette UE, impossible d'ajouter une nouvelle note.
        List<Note> existe = await factory.NoteRepository().FindByConditionAsync(n =>n.EtudiantId == note.EtudiantId
            && n.UeId == note.UeId);
        
        if (existe is {Count:>0}) throw new DuplicateNoteException(note.EtudiantId + " - Cette étudiant a déjà une dans l'UE numéro " + note.UeId);
        
        //Un etudiant ne peut avoir une note que dans un UE du parcours où il est inscrit.
        List<Parcours> appartient = await factory.ParcoursRepository().FindByConditionAsync(p => p.Inscrits!.Any(e => e.Id == note.EtudiantId) &&
            p.UesEnseignees!.Any(u => u.Id == note.UeId));
        
        if (appartient is {Count:>0}) throw new NotInParcoursNoteException(note.EtudiantId + " - Cette étudiant n'est pas dans le parcours de cette UE :" + note.UeId);
    }
}