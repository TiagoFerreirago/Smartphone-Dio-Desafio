
public class Iphone : ISmartphone
{
    public Iphone(string numero, string modelo, string imei, int memoria){
        this.Numero = numero;
        this.Modelo = modelo;
        this.IMEI = imei;
        this.Memoria = memoria;
    }

    public string Numero { get; set; }
    public string Modelo { get; set; }
    public string IMEI { get; set; }
    public int Memoria { get; set; }

    public void Ligar()
    {
        Console.WriteLine("Ligando...");
    }

    public void RecebeLigacao(){
        Console.WriteLine("Recebendo ligação...");
    }

    public void InstalarAplicativo(string nomeApp)
    {
        Console.WriteLine($"Instalando o aplicativo {nomeApp} no Iphone");
    }
}