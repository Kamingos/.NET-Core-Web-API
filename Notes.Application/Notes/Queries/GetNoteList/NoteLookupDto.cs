using MediatR;
using Notes.Domain;

namespace Notes.Application.Notes.Queries.GetNoteList
{
    public record NoteLookupDto(Guid NoteId, string title) : IRequest<Note>;
}
