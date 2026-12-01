using MediatR;

namespace Notes.Application.Notes.Commands.CreateNotes
{
    //internal class CreateNoteCommand : IRequest<Guid>
    //{
    //    public Guid UserId { get; set; }
    //    public string Title { get; set; }
    //    public string Description { get; set; }
    //}

    // это более новый синтаксис + использование рекорда, который в .NET 9 появился вроде как 
    public record CreateNoteCommand(Guid UserId, string Title, string Description) : IRequest<Guid>;
}
