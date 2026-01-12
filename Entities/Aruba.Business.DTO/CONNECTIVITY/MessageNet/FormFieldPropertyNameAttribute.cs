namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
	[System.AttributeUsage(System.AttributeTargets.Property)]
	public class FormFieldPropertyNameAttribute : System.Attribute
	{
		public string Name { get; set; }
	}
}