namespace SajamKnjiga.Api.Domain;

public class Book
{
    public int Id {  get; set; }
    public string Naslov { get; set; } = "";
    public string Autor { get; set; } = "";
    public decimal Cena { get; set; }
    public int Godina { get; set; }
}