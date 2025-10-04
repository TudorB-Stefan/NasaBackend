using System.ComponentModel.DataAnnotations;

namespace NasaBackend.Core.DTOs;

public class Promp
{
    [Required(ErrorMessage = "The prompt can not be empty!")]
    public string Description { get; set; }
    
}