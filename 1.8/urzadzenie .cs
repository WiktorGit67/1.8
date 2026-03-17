using System;

class Urzadzenie
{
    // Pola
    public string nazwa;
    public string model;
    public string producent;
    public int rokProdukcji;
    public string opis;
    public string funkcje;

    private bool czyWlaczone;

    // Konstruktor
    public Urzadzenie(string nazwa, string model, string producent, int rokProdukcji, string opis, string funkcje)
    {
        this.nazwa = nazwa;
        this.model = model;
        this.producent = producent;
        this.rokProdukcji = rokProdukcji;
        this.opis = opis;
        this.funkcje = funkcje;

        czyWlaczone = false;
    }

    // Metody

    public void Wlacz()
    {
        czyWlaczone = true;
        Console.WriteLine("Urzadzenie zostalo wlaczone.");
    }

    public void Wylacz()
    {
        czyWlaczone = false;
        Console.WriteLine("Urzadzenie zostalo wylaczone.");
    }

    public void Ustawienia()
    {
        Console.WriteLine("Otwarto panel ustawien urzadzenia.");
    }

    public void Zresetuj()
    {
        Console.WriteLine("Urzadzenie zostalo zresetowane do ustawien fabrycznych.");
        czyWlaczone = false;
    }
}