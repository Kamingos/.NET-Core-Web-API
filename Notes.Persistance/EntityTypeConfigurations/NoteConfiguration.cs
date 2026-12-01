using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notes.Domain;

namespace Notes.Persistance.EntityTypeConfigurations
{
    // класс для конфигурации Note, который выше делался
    // тут настройка для EFCore, которая показывает как этот класс будет потом мигрировать в БД
    internal class NoteConfiguration : IEntityTypeConfiguration<Note>
    {
        public void Configure(EntityTypeBuilder<Note> builder)
        {
            builder.HasKey(note => note.NoteId);
            builder.HasIndex(note => note.NoteId).IsUnique(); // инлексация по ключу лишняя. как я понял, это для наглядности, других параметров для примера и нету особо
            builder.Property(note => note.Title).HasMaxLength(128);
        }
    }
}
