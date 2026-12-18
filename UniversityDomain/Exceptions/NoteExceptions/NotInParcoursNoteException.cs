namespace UniversityDomain.Exceptions.NoteExceptions;

[Serializable]
public class NotInParcoursNoteException: Exception
{
    public NotInParcoursNoteException() : base() { }
    public NotInParcoursNoteException(string message) : base(message) { }
    public NotInParcoursNoteException(string message, Exception inner) : base(message, inner) { }
}