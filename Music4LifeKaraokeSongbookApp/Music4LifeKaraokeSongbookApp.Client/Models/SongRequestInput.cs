using System.ComponentModel.DataAnnotations;

namespace Music4LifeKaraokeSongbookApp.Client.Models;

public sealed class SongRequestInput
{
    [Required(ErrorMessage = "Indica o teu nome.")]
    [StringLength(AskDJRequest.MaxNameLength, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Indica a música pretendida.")]
    [StringLength(AskDJRequest.MaxSongDescriptionLength, ErrorMessage = "O resumo da música não pode exceder 478 caracteres, incluindo o horário do pedido.")]
    public string Message { get; set; } = null!;
}