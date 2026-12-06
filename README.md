# LeadSoft® IP Geolocation Api Integration Adapter
## [LeadSoft.Adapter.IpGeolocation](https://www.nuget.org/packages/LeadSoft.Adapter.IpGeolocation)

Adapter .NET para descobrir **onde um endereço IP está localizado** (país, região, cidade, organização, rede etc.), consultando um provedor principal e, se ele falhar ou atingir o limite, um provedor reserva.
Fornece uma camada leve e testável, encapsulando chamadas HTTP, mapeamento de modelos e tratamento de erros de forma consistente para aplicações .NET 10.

> Este pacote é independente e não é afiliado oficialmente aos serviços [ipinfo.io](https://ipinfo.io/) e [ipapi.co](https://ipapi.co/).
> Ao utilizá-lo, você concorda com os termos de uso desses serviços e com os limites do plano gratuito de cada um.

#### [Nuget.Org: LeadSoft.Adapter.IpGeolocation](https://www.nuget.org/packages/LeadSoft.Adapter.IpGeolocation)
#### [GitHub Repo: leadsoft-adapter-ipgeolocation](https://github.com/LeadSoft-Solucoes-Web/leadsoft-adapter-ipgeolocation)

## Principais características
- Compatível com .NET 10.0.
- Chamadas assíncronas com `async`/`await`.
- Provedor principal e reserva (padrão: ipinfo.io, reserva ipapi.co), com **pausa automática** do provedor que falhou ou atingiu o limite.
- Faixas privadas, loopback, link local e reservadas são respondidas **sem consultar nenhum serviço** (não gastam cota).
- IPv4 mapeado em IPv6 (`::ffff:a.b.c.d`) é normalizado para IPv4.
- Fácil integração com injeção de dependência.
- Projetado para ser testável (injeção de `HttpClient`/`HttpMessageHandler`).
- Open Source (MIT License).

## Métodos disponíveis

- `Task<DTOIpGeo> GetLocationAsync(string aIp, CancellationToken cancellationToken = default)`
    - Retorna país, código do país, região, cidade, CEP, fuso, latitude/longitude, organização, rede (AS) e o provedor que respondeu.
    - `Status`: `Resolved`, `PrivateRange` ou `NotFound`.
    - Lança `BadRequestAppException` para IP inválido e `AppException` quando nenhum provedor pôde responder (tente mais tarde).

## Instalação
Pelo CLI do .NET:

```bash
dotnet add package LeadSoft.Adapter.IpGeolocation
```

Ou via NuGet Package Manager no Visual Studio (pesquise por `LeadSoft.Adapter.IpGeolocation`).

## Uso básico (exemplo)

```csharp
// Program.cs (exemplo)
using LeadSoft.Adapter.IpGeolocation;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

//...
builder.Services.AddIpGeoApi(); // builder.Services.AddIpGeoApi(true); para injeção em singleton
// ou, com configurações:
builder.Services.AddIpGeoApi(true, options =>
{
    options.Provider = IpGeoProvider.IpInfo;     // principal; o outro é o reserva
    options.IpInfoToken = builder.Configuration["IpInfoToken"]; // opcional: sem token o limite é menor
});
//...

WebApplication app = builder.Build();
app.Run();
```

Exemplo de chamada:

```csharp
DTOIpGeo location = await ipGeo.GetLocationAsync("8.8.4.4", cancellationToken);
```

## Configuração recomendada
- **Faça cache do resultado** (por exemplo, por 180 dias): os serviços limitam quantos IPs podem ser consultados e a localização de um IP muda pouco.
- Em processos longos, prefira registrar como *singleton*.
- A pausa do provedor com falha (`ProviderPause`, padrão 2 minutos) vale para o processo inteiro, independentemente do tempo de vida do serviço.
- O `CancellationToken` é verificado antes de cada chamada (a biblioteca HTTP usada não o repassa à requisição).

## Boas práticas de integração
- Nunca envie IPs de faixas privadas: o adapter já os trata, mas o cache do chamador também deve guardar esse resultado.
- Capture e logue erros com `ILogger<T>`; a mensagem de `AppException` lista o que cada provedor respondeu.
- IP é dado pessoal em muitas legislações (LGPD, GDPR): defina a finalidade, o prazo de guarda e o acesso aos dados de localização.

## Testes
- Para testes unitários, injete um `HttpClient` com `HttpMessageHandler` falso (`new IpGeo(httpClient, options)`).
- Cubra cenários: sucesso, limite atingido no principal (reserva responde), nenhum provedor disponível, faixa privada, IP inválido e cancelamento.

## Versionamento e Compatibilidade
- Destinado a .NET 10.0. Verifique a compatibilidade do pacote com seu projeto.
- Siga versionamento semântico: breaking changes → major, novas features → minor, correções → patch.

## Licença
Consulte o arquivo de licença no repositório para detalhes sobre uso e redistribuição.

---

LeadSoft.Adapter.IpGeolocation — adapter simples e testável para descobrir a localização de endereços IP em aplicações .NET 10.

###  Development
Desenvolvido pelo time da LeadSoft® Soluções Web.
* [Lucas Resende Tavares](https://www.linkedin.com/in/lucasrtavares/)

#### Nossa empresa
LeadSoft Soluções Web Ltda
CNPJ 38.043.762/0001-48

#### Como nos encontrar:
- [Nosso Site](https://www.leadsoft.inf.br)
- [GitHub](https://github.com/LeadSoft-Solucoes-Web)
- [LinkedIn](https://www.linkedin.com/company/leadsoft-solucoes-web)

#### INFORMAÇÕES DE CONTATO  Se você tiver alguma dúvida sobre estes Termos ou Serviços, entre em contato conosco em
[developers@leadsoft.inf.br](mailto:developers@leadsoft.inf.br).
