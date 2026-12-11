# SecAuth: exemplo C# para Windows

[← Todos os exemplos do SecAuth](https://github.com/Sentineladev/secauth-examples)

Cliente de console e classe reutilizável para **WinForms/WPF em .NET moderno**. Usa a API desktop v2 já publicada e usa BouncyCastle.Cryptography para verificar Ed25519. Não é um projeto de .NET Framework antigo.

- Cadastro: usuário, senha e licença.
- Login: usuário e senha. Nenhum e-mail é pedido ou enviado pelo aplicativo.
- Renovação da sessão a cada 30 segundos. O acesso cessa após 90 segundos sem confirmação, antes disso se a licença expirar, e imediatamente em caso de revogação ou versão recusada pelo servidor.

## Respostas assinadas

Esta versão exige a API desktop v2 com Ed25519 ativo. Atualize a API antes de distribuir o executável. O cliente confere a assinatura antes de interpretar a resposta, com um nonce aleatório por operação e tolerância de 60 segundos no relógio. A chave pública do SDK é independente da Client Key. O reset da aplicação continua exigindo uma nova Client Key.

## Configurar e distribuir

1. Instale o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) na máquina de desenvolvimento.
2. Preencha as quatro constantes em [AppConfig.cs](AppConfig.cs) com os valores do painel. Mantenha cada declaração em uma linha, com aspas duplas. Use a Client Key e nunca a Secret Key. Não envie o arquivo preenchido ao Git.
3. Para executar localmente, use `dotnet run --project SecAuth.Example.csproj`. Com campos vazios o console encerra antes de chamar a API.
4. Para distribuir no Windows x64, execute na raiz do projeto

```powershell
dotnet publish SecAuth.Example.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=None
```

Distribua somente `bin/Release/net10.0/win-x64/publish/SecAuth.Example.exe`. O cliente não precisa instalar o .NET nem configurar chaves. O menu oferece **1. Entrar**, **2. Cadastrar** e **3. Sair**.

O MSBuild exclui o arquivo original da compilação. Antes de compilar, `AppConfig.targets` gera uma cópia ofuscada com uma máscara XOR aleatória por campo. O executável contém as máscaras e pode recuperar os valores. A ofuscação dificulta a leitura direta, mas não garante sigilo. Após trocar a Client Key, recompile e redistribua o executável.

## Integrar com WinForms/WPF

Instale `BouncyCastle.Cryptography` 2.7.0 e inclua `SecAuthClient.cs` e `DesktopSignature.cs` no seu projeto Windows e chame `RegisterAsync(usuario, senha, licenca)`, `LoginAsync(usuario, senha)`, `RefreshAsync()` e `LogoutAsync()` com `await`. Mantenha uma única instância, faça as renovações periódicas como no console e confirme `IsAuthorized` antes de liberar recursos. Encerre o loop de renovação antes de descarregar o cliente. `LogoutAsync()` retorna falso se a sessão local foi encerrada, mas o servidor não confirmou a revogação.

O `device` é o identificador calculado automaticamente pelo aplicativo, não um campo de configuração. Ele é compatível com o exemplo C++ no mesmo Windows e para o mesmo App ID. O valor bruto do Windows não é transmitido. A Secret Key mestra nunca vai para o executável. A validação de licença permanece no servidor.
