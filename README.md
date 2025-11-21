# Teste de Vaga - RPA em C#

Este projeto é uma solução para o teste de vaga de RPA, que consiste em automatizar a extração de cotações de moedas do site do Banco Central do Brasil.

## Descrição

O programa em C# utiliza a biblioteca Selenium para navegar no site do Banco Central, preencher um formulário de pesquisa de cotações e extrair os dados de uma tabela de resultados.

### Funcionalidades

- Acessa o site do Banco Central do Brasil.
- Navega até a seção de cotações de moedas por período.
- Preenche o formulário com a data inicial e a moeda desejada (Euro).
- Realiza a pesquisa e aguarda o carregamento dos resultados.
- Extrai os seguintes dados da tabela de resultados para cada moeda listada:
  - Data da cotação
  - Nome da moeda
  - Cotação de compra (em R$)
  - Cotação de venda (em R$)
  - Paridade de compra
  - Paridade de venda
- Exibe os dados extraídos de forma estruturada no console.

## Tecnologias Utilizadas

- **Linguagem:** C#
- **Framework:** .NET
- **Biblioteca de Automação:** Selenium WebDriver
- **Pacotes NuGet:**
  - `Selenium.WebDriver`
  - `Selenium.WebDriver.ChromeDriver`
  - `Selenium.Support`

## Como Executar

1.  **Pré-requisitos:**
    - [.NET SDK](https://dotnet.microsoft.com/download) instalado.
    - Google Chrome instalado.

2.  **Clonar o repositório (se aplicável):**
    ```bash
    git clone <url-do-repositorio>
    cd <diretorio-do-projeto>
    ```

3.  **Restaurar as dependências:**
    ```bash
    dotnet restore
    ```

4.  **Executar o projeto:**
    ```bash
    dotnet run
    ```

O programa iniciará, executará a automação em modo headless (sem abrir uma janela do navegador visível) e exibirá os resultados da cotação no console.

## Estrutura do Código

- **`Program.cs`**: Contém toda a lógica da aplicação.
  - **`Main`**: Método principal que orquestra a automação.
    - Inicializa o `ChromeDriver` em modo headless.
    - Navega pelas páginas do site do Banco Central.
    - Interage com os elementos do formulário (campos de data, dropdown de moeda, botão de pesquisa).
    - Realiza o scraping dos dados da tabela de resultados.
    - Imprime os dados no console.
    - Inclui tratamento de exceções para lidar com possíveis erros durante a execução.
    - Garante que o navegador seja fechado ao final da execução, mesmo em caso de erro.
