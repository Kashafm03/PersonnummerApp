
namespace PersonnummerApp.Models
{
    public class Person
    {
        // För att lagra personens förnamn, efternamn och personnummer
        public string Förnamn { get; set; } 
        public string Efternamn { get; set; }
        public string Personnummer { get; set; }

        // För att skapa en person med förnamn, efternamn och personnummer
        public Person(string förnamn, string efternamn, string personnummer)
        {
            Förnamn = förnamn;
            Efternamn = efternamn;
            Personnummer = personnummer;
        }

        // För att kontrollera om personnumret är giltigt med Luhn-algoritmen
        public bool ÄrPersonnummerGiltigt()
        {
            int sum = 0; // Variabel som lagrar summan av beräkningarna
            string digits = Personnummer.Replace("-", "").Substring(0, 10); // Tar bort strecken och hämtar de första 10 siffrorna

            // Loopar igenom varje siffra i personnumret
            for (int i = 0; i < digits.Length; i++)
            {
                // Multiplicerar siffrorna växelvis med 2 och 1 (Luhn algoritmen)
                int num = (digits[i] - '0') * ((i % 2 == 0) ? 2 : 1);
                // Om siffran blir tvåsiffrig, summeras dess siffror (ex. 14 -> 1+4)
                sum += (num > 9) ? num - 9 : num;
            }

            // Personnumret är giltigt om summan är jämnt delbar med 10
            return sum % 10 == 0;
        }

        // Metod för att avgöra kön baserat på den näst sista siffran i personnumret
        public string AvgörKön()
        {
            // Hämtar näst sista siffran i personnumret
            int sistaSiffra = int.Parse(Personnummer.Substring(Personnummer.Length - 2, 1));
            
            // Jämn siffra = kvinna, udda siffra = man
            return (sistaSiffra % 2 == 0) ? "Kvinna" : "Man";
        }
    }
}