using System.ComponentModel.DataAnnotations;
public class PersonBindingModel {
	[Required]
	[StringLength(100, ErrorMessage = "Maximum length is {1}")]
	[Display(Name = "Person Name")]
	public required string Name {get; set;}
}
