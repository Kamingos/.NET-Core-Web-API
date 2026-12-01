using MediatR;
using Notes.Application.Notes.Queries.GetNoteDetails;

namespace Notes.Application.Notes.Querries.GetNoteDetails
{
    public record GetNoteDetailsQuery(Guid NoteId) : IRequest<NoteDetailsVm>;
}