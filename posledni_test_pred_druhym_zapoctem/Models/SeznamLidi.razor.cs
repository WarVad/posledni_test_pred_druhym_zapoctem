using System.ComponentModel.DataAnnotations;

namespace posledni_test_pred_druhym_zapoctem.Models
{
    public class SeznamLidi
    {
        private string PrivateJmeno = string.Empty;

        private string PrivateEmail = string.Empty;

        private DateTime PrivateDatum = DateTime.Now;  

        private double PrivateVlozene = 0;

        private bool PrivateAktivni = true;

        private bool PrivateZaplaceno = false;

        [Required(ErrorMessage = "Jméno je povinné.")]
        public string PublicJmeno { get => PrivateJmeno; set => PrivateJmeno = value; }

        [EmailAddress(ErrorMessage = "Neplatný formát e-mailu.")]
        public string PublicEmail { get => PrivateEmail; set => PrivateEmail = value; }
        [DataType(DataType.Date)]
        public DateTime PublicDatum { get => PrivateDatum; set => PrivateDatum = value; }
        [Range(0, double.MaxValue, ErrorMessage = "Vložená částka musí být kladné číslo.")]
        public double PublicVlozene { get => PrivateVlozene; set => PrivateVlozene = value; }

        public bool PublicAktivni { get => PrivateAktivni; set => PrivateAktivni = value; }

        public bool PublicZaplaceno { get => PrivateZaplaceno; set => PrivateZaplaceno = value; }







    }
}
