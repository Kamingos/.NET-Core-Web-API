using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Notes.Queries.GetNoteDetails
{
    public record NoteDetailsVm(Guid NoteId, string Title, string Description, DateTime CreationTime, DateTime? EditTime);
}
