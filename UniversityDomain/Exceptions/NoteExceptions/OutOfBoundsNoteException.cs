namespace UniversityDomain.Exceptions.NoteExceptions;

[Serializable]
public class OutOfBoundsNoteException : Exception
{
    public OutOfBoundsNoteException() : base() { }
    public OutOfBoundsNoteException(string message) : base(message) { }
    public OutOfBoundsNoteException(string message, Exception inner) : base(message, inner) { }
}