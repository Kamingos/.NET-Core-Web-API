using Notes.Domain;

namespace Notes.Application.Notes.Queries.GetNoteDetails
{
    // использую методы расширения, а не маппинг
    public static class ExpandNoteClass
    {
        public static NoteDetailsVm GetNoteDetailsVm(this Note note)
        {
            return new NoteDetailsVm(
                NoteId: note.NoteId,
                Title: note.Title,
                Description: note.Description,
                CreationTime: note.CreationTime,
                EditTime: note.EditTime);
        }
    }
}
