using Notes.Domain;

namespace Notes.Application.Notes.Queries.GetNoteList
{
    public static class ExpandNoteLookupDto
    {
        public static NoteLookupDto GetNoteLookupDto(this Note note)
        {
            return new NoteLookupDto(note.NoteId, note.Title);
        }
    }
}
