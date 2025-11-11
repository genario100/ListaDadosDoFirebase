using System.Net.Http.Headers;
using System.Text.Json;

public class FirestoreService
{
    private readonly HttpClient client;
    private readonly string projectId = "SEU_PROJECT_ID";
    private readonly string apiKey = "SUA_API_KEY"; // use método seguro para guardar

    public FirestoreService()
    {
        client = new HttpClient();
        client.BaseAddress = new Uri($"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents/");
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task ListarDocumentosAsync(string colecao)
    {
        var url = $"{colecao}?key={apiKey}";
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var documentos = JsonSerializer.Deserialize<FirestoreResponse>(json);

        // Aqui você pode manipular os documentos retornados
    }
}

public class FirestoreResponse
{
    public List<Document> Documents { get; set; }
}

public class Document
{
    public string Name { get; set; }
    public Dictionary<string, Value> Fields { get; set; }
}

public class Value
{
    public string StringValue { get; set; }
    // Você pode adicionar outros tipos que o Firestore suporta
}
    
