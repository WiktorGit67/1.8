class Program
{
    static void Main(string[] args)
    {
        Urzadzenie urzadzenie1 = new Urzadzenie(
            "Smartfon",
            "Galaxy S23",
            "Samsung",
            2023,
            "Nowoczesny telefon komorkowy",
            "Telefonowanie, internet, aparat fotograficzny"
        );

        urzadzenie1.Wlacz();
        urzadzenie1.Ustawienia();
        urzadzenie1.Zresetuj();
        urzadzenie1.Wylacz();
    }
}