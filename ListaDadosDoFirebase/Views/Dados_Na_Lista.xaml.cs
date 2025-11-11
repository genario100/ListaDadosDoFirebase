using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Database.Streaming;
using ListaDadosDoFirebase.Models;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using System.Linq;

namespace ListaDadosDoFirebase.Views;

public partial class Dados_Na_Lista : ContentPage
{
    // Unifique esta URL com a do seu projeto
    private readonly FirebaseClient client = new("https://faribirdvb-default-rtdb.firebaseio.com/");
    private IDisposable? _firebaseSubscription;
    private string? usuarioLogado = null;

    public ObservableCollection<Models_Lista_Dados> Veiculos { get; } = new();

    public Dados_Na_Lista()
    {
        InitializeComponent();
        BindingContext = this;
        IniciarEscutaFirebase();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Carrega filtro anterior (opcional)
        usuarioLogado = await SecureStorage.Default.GetAsync("Filtro Veiculos") ?? string.Empty;

        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            FiltroEntry_1.Text = usuarioLogado;
            ApplyFilter(usuarioLogado);
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        try { _firebaseSubscription?.Dispose(); }
        catch { }
        finally { _firebaseSubscription = null; }
    }

    // Atualiza a ItemsSource com lista filtrada materializada ou a coleção completa
    private void ApplyFilter(string? text)
    {
        var filtro = (text ?? string.Empty).Trim().ToLowerInvariant();

        if (filtro.Length > 0)
        {
            var filtered = Veiculos
                .Where(v =>
                    (v.Nome ?? string.Empty).Trim().ToLowerInvariant().Contains(filtro) ||
                    (v.Placa ?? string.Empty).Trim().ToLowerInvariant().Contains(filtro) ||
                    (v.Propietario ?? string.Empty).Trim().ToLowerInvariant().Contains(filtro))
                .ToList();

            Veiculos_CollectionView_1.ItemsSource = filtered;
        }
        else
        {
            Veiculos_CollectionView_1.ItemsSource = Veiculos;
        }
    }

    public async Task<List<Models_Lista_Dados>> ListarDadosAsync()
    {
        var lista = await client.Child("Veiculos").OnceAsync<Models_Lista_Dados>();

        var resultado = new List<Models_Lista_Dados>();
        foreach (var item in lista)
        {
            var v = item.Object;
            if (v is null) continue;

            if (string.IsNullOrWhiteSpace(v.Id) && !string.IsNullOrWhiteSpace(item.Key))
                v.Id = item.Key;

            resultado.Add(v);
        }

        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Veiculos.Clear();
            foreach (var v in resultado)
                if (!Veiculos.Any(x => x.Id == v.Id))
                    Veiculos.Add(v);

            ApplyFilter(FiltroEntry_1?.Text);
        });

        return resultado;
    }

    private void IniciarEscutaFirebase()
    {
        _firebaseSubscription?.Dispose();
        _firebaseSubscription = null;

        MainThread.BeginInvokeOnMainThread(() => Veiculos.Clear());

        _firebaseSubscription = client
            .Child("Veiculos")
            .AsObservable<Models_Lista_Dados>()
            .Subscribe(
                async dados =>
                {
                    try
                    {
                        var v = dados.Object;
                        if (v is null) return;

                        if (string.IsNullOrWhiteSpace(v.Id) && !string.IsNullOrWhiteSpace(dados.Key))
                            v.Id = dados.Key;

                        if (dados.EventType == FirebaseEventType.InsertOrUpdate)
                        {
                            await MainThread.InvokeOnMainThreadAsync(() =>
                            {
                                var existente = Veiculos.FirstOrDefault(x => x.Id == v.Id);
                                if (existente is not null)
                                {
                                    var index = Veiculos.IndexOf(existente);
                                    if (index >= 0 && index < Veiculos.Count)
                                        Veiculos[index] = v;
                                    else
                                    {
                                        Veiculos.Remove(existente);
                                        if (!Veiculos.Any(x => x.Id == v.Id))
                                            Veiculos.Add(v);
                                    }
                                }
                                else
                                {
                                    if (!Veiculos.Any(x => x.Id == v.Id))
                                        Veiculos.Add(v);
                                }

                                ApplyFilter(FiltroEntry_1?.Text);
                            });
                        }
                        else if (dados.EventType == FirebaseEventType.Delete)
                        {
                            await MainThread.InvokeOnMainThreadAsync(() =>
                            {
                                var itemARemover = Veiculos
                                    .FirstOrDefault(x => x.Id == v.Id || x.Id == dados.Key);
                                if (itemARemover is not null)
                                    Veiculos.Remove(itemARemover);

                                ApplyFilter(FiltroEntry_1?.Text);
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[Firebase Stream] erro ao processar evento: {ex}");
                    }
                },
                ex =>
                {
                    System.Diagnostics.Debug.WriteLine($"[Firebase Stream] erro na assinatura: {ex}");
                });
    }

    private async void FiltroEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilter(e.NewTextValue);

        // Exemplo de lookup por nome (opcional)
        var unico = await ObterPorNomeAsync(FiltroEntry_1.Text);
        if (unico is not null)
            System.Diagnostics.Debug.WriteLine($"Único: {unico.Nome}");
    }

    public Task<Models_Lista_Dados?> ObterPorNomeAsync(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return Task.FromResult<Models_Lista_Dados?>(null);

        var res = Veiculos.FirstOrDefault(v =>
            string.Equals(v.Nome?.Trim(), nome.Trim(), StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(res);
    }

    private async void OnAtualizarClicked(object sender, EventArgs e)
    {
        await ListarDadosAsync();
    }

    private async void OnItemTapped(object sender, TappedEventArgs e)
    {
        var item = (sender as VisualElement)?.BindingContext as Models_Lista_Dados;
        if (item is null) return;

        try
        {
            await SecureStorage.Default.SetAsync("Filtro Veiculos", item.Nome ?? string.Empty);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                FiltroEntry_1.Text = item.Nome ?? string.Empty;
                ApplyFilter(item.Nome);
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}