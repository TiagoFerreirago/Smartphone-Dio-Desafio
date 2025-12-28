
public interface ISmartphone
{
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

    public void InstalarAplicativo(string nomeApp);
}