using System.ComponentModel.DataAnnotations;

namespace Music4LifeKaraokeSongbookApp.Client.Models;

public sealed class SongRequestInput
{
    [Required(ErrorMessage = "Indica o teu nome.")]
    [StringLength(AskDJRequest.MaxNameLength, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Indica a música pretendida.")]
    [StringLength(AskDJRequest.MaxMessageLength, ErrorMessage = "O resumo da música não pode exceder 500 caracteres.")]
    public string Message { get; set; } = null!;
}