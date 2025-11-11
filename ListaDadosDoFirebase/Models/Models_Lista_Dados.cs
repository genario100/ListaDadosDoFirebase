namespace ListaDadosDoFirebase.Models;

public class Models_Lista_Dados
{
    public string Nome { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public string Propietario { get; set; } = string.Empty;
    public string Id { get; internal set; }

    // Necessário para a desserialização do Firebase.Database
    public Models_Lista_Dados() { }

    public Models_Lista_Dados(string nome, string placa, string propietario)
    {
        Nome = nome;
        Placa = placa;
        Propietario = propietario;
    }

    public void DisplayNome() => Console.WriteLine(Nome);

    public void UpdateNome(string novoNome) => Nome = novoNome;

    public void ClearDados()
    {
        Nome = string.Empty;
        Placa = string.Empty;
        Propietario = string.Empty;
    }

    public override string ToString()
        => $"Nome: {Nome}, Placa: {Placa}, Propietario: {Propietario}";
}