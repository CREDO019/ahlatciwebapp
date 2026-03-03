namespace ahlatciapp.Models
{
	public class Personel
	{
		public int Id { get; set; }

		public string? PrAdı { get; set; }

		public string? PrSoyAdı { get; set; }

		public string? PrTcNo { get; set; }

		public string? PrTel { get; set; }

		public string? PrAdress { get; set; }

		public string? PrSifre { get; set; }

        public string Role { get; set; } = "Personel"; // Default rol Personel, db seed ile Admin ayarlanacak

	}
}
