namespace ListaDadosDoFirebase.Models;

public class Models_Lista_Dados : ContentView
{
	public string Nome { get; set; }
	public string Placa { get; set; }
	public string Propietario { get; set; }

    public Models_Lista_Dados(string nome, string placa, string propietario)
	{
		Nome = nome;
		Placa = placa;
		Propietario = propietario;
	}
	
	public void DisplayNome()
	{
		Console.WriteLine(Nome);
	}

	public void UpdateNome(string novoNome)
	{
		Nome = novoNome;
	}

	public void ClearDados()
	{
		Nome = string.Empty;
		Placa = string.Empty;
		Propietario = string.Empty;
    }
	
	public override string ToString()
	{
		return $"Nome: {Nome}, Placa: {Placa}, Propietario: {Propietario}";
    }
}