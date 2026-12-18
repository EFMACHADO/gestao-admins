using System.ComponentModel.DataAnnotations;

namespace GestaoAdmins.Models;

public class NovoAdminViewModel
{
    [Required(ErrorMessage = "O endereço de correio eletrónico é obrigatório.")]
    [EmailAddress(ErrorMessage = "Introduza um endereço de correio eletrónico válido.")]
    [Display(Name = "Correio eletrónico")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A palavra-passe deve ter entre 8 e 100 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Palavra-passe")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "A confirmação da palavra-passe é obrigatória.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "A confirmação não corresponde à palavra-passe.")]
    [Display(Name = "Confirmar palavra-passe")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}
