using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Iniciando automação para obter cotações do Banco Central...\n");

        var chromeOptions = new ChromeOptions();
        chromeOptions.AddArgument("--start-maximized");
        chromeOptions.AddArgument("--no-sandbox");
        chromeOptions.AddArgument("--disable-dev-shm-usage");
        chromeOptions.AddArgument("--disable-blink-features=AutomationControlled");
        chromeOptions.AddArgument("--disable-extensions");
        chromeOptions.AddArgument("--disable-gpu");
        chromeOptions.AddArgument("--disable-features=IsolateOrigins,site-per-process");
        chromeOptions.AddArgument("--ignore-certificate-errors");
        chromeOptions.AddArgument("--log-level=3");

        IWebDriver driver = new ChromeDriver(chromeOptions);
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

        string dataInicial = "01/10/2025";
        string dataFinal = "17/11/2025";
        string moeda = "EURO";

        try
        {
            Retry(() => AcessarSite(driver), "Acessar site", 3);
            Retry(() => AceitarCookies(driver), "Aceitar cookies", 3);

            Retry(() => NavegarParaCotacoes(driver, wait), "Navegar para cotações", 3);

            var iframe = Retry(() => EsperarIframeInicial(driver, wait), "Esperar iframe inicial", 3);
            driver.SwitchTo().Frame(iframe);

            Retry(() => PreencherFormulario(driver, wait, dataInicial, dataFinal, moeda), "Preencher formulário", 3);

            driver.SwitchTo().DefaultContent();

            var iframeTabela = Retry(() => EsperarIframeTabela(driver, wait), "Esperar iframe tabela", 3);
            driver.SwitchTo().Frame(iframeTabela);

            Retry(() => ExtrairEExibirResultados(driver, wait), "Extrair tabela", 3);
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n Erro fatal:");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
        finally
        {
            driver.Quit();
            Console.WriteLine("\nAutomação finalizada. Navegador encerrado.");

            Console.WriteLine("\nPressione ENTER para sair...");
            Console.ReadLine();
        }
    }

    // ============================================================
    // FUNÇÃO DE RETENTATIVA
    // ============================================================
    static T Retry<T>(Func<T> action, string descricao, int tentativas = 3)
    {
        int delay = 1500;

        for (int i = 1; i <= tentativas; i++)
        {
            try
            {
                Console.WriteLine($"[{descricao}] Tentativa {i}/{tentativas}...");
                return action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro na tentativa {i}: {ex.Message}");

                if (i == tentativas)
                    throw;

                Thread.Sleep(delay);
                delay += 1500;
            }
        }
        throw new Exception("Erro inesperado no Retry()");
    }

    static void Retry(Action action, string descricao, int tentativas = 3)
    {
        Retry(() => { action(); return true; }, descricao, tentativas);
    }

    // ============================================================
    // MÉTODOS
    // ============================================================
    static IWebElement? ElementIsPresent(IWebDriver driver, By by)
    {
        var elems = driver.FindElements(by);
        return elems.Count > 0 ? elems[0] : null;
    }


    static IWebElement? ElementIsVisible(IWebDriver driver, By by)
    {
        var elems = driver.FindElements(by);
        if (elems == null || elems.Count == 0)
            return null;

        foreach (var e in elems)
        {
            try
            {
                if (e.Displayed)
                    return e;
            }
            catch
            {
                continue; // ignora elementos instáveis
            }
        }

        return null;
    }



    // ============================================================
    // Funções
    // ============================================================
    static IWebElement TryFindElement(IWebDriver driver, By by, int timeout = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeout));
        return wait.Until(d => ElementIsVisible(d, by));
    }

    static void TryClick(IWebDriver driver, By by)
    {
        var element = TryFindElement(driver, by);
        try
        {
            element.Click();
        }
        catch
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }
    }

    static void TrySendKeys(IWebDriver driver, By by, string texto)
    {
        var element = TryFindElement(driver, by);
        element.Clear();
        element.SendKeys(texto);
    }

    // ============================================================
    // Fluxo principal
    // ============================================================

    static void AcessarSite(IWebDriver driver)
    {
        try
        {
            driver.Navigate().GoToUrl("https://www.bcb.gov.br");
        }
        catch (WebDriverException ex)
        {
            Console.WriteLine($"Falha ao carregar a página: {ex.Message}");
            throw;
        }

        Console.WriteLine("Site do Banco Central acessado.");
    }


    static void AceitarCookies(IWebDriver driver)
    {
        try
        {
            TryClick(driver, By.XPath("//button[contains(., 'Aceitar cookies')]"));
            Console.WriteLine("Cookies aceitos.");
        }
        catch
        {
            Console.WriteLine("Nenhum banner de cookies encontrado.");
        }
    }

    static void NavegarParaCotacoes(IWebDriver driver, WebDriverWait wait)
    {
        TryClick(driver, By.XPath("//a[contains(., 'Estabilidade financeira')]"));
        Console.WriteLine("Menu: Estabilidade financeira");

        TryClick(driver, By.XPath("//a[contains(., 'Câmbio e Capitais internacionais')]"));
        Console.WriteLine("Menu: Câmbio e Capitais internacionais");

        TryClick(driver, By.XPath("//a[contains(., 'Cotação de moedas')]"));
        Console.WriteLine("Submenu: Cotação de moedas");

        TryClick(driver, By.XPath("//a[contains(., 'Consulta de cotações e boletins')]"));
        Console.WriteLine("Página: Consulta de cotações e boletins");
    }

    static IWebElement EsperarIframeInicial(IWebDriver driver, WebDriverWait wait)
    {
        Console.WriteLine("Aguardando iframe principal...");
        driver.SwitchTo().DefaultContent();
        return wait.Until(d => ElementIsVisible(d, By.XPath("//div[@class='col-md-8']//iframe")));
    }

    static void PreencherFormulario(IWebDriver driver, WebDriverWait wait, string dataini, string datafim, string moeda)
    {
        Console.WriteLine("Preenchendo formulário...");

        TryClick(driver, By.XPath("//input[@name='RadOpcao' and @value='1']"));
        Console.WriteLine("Opção 'Cotação de uma moeda em um período' selecionada.");

        TrySendKeys(driver, By.Id("DATAINI"), dataini.Replace("/", ""));
        Console.WriteLine($"Data inicial preenchida: {dataini}");

        TrySendKeys(driver, By.Id("DATAFIM"), datafim.Replace("/", ""));
        Console.WriteLine($"Data final preenchida: {datafim}");
        
        var moedaSelect = new SelectElement(TryFindElement(driver, By.Name("ChkMoeda")));
        moedaSelect.SelectByText(moeda.ToUpper());
        Console.WriteLine($"Moeda Selecionada: {moeda}");

        TryClick(driver, By.XPath("//input[@value='Pesquisar']"));
        Console.WriteLine($"Clicado em Pesquisar");
    }

    static IWebElement EsperarIframeTabela(IWebDriver driver, WebDriverWait wait)
    {
        Console.WriteLine("Aguardando iframe da tabela...");

        return wait.Until(d => ElementIsVisible(d, By.XPath("//iframe[contains(@src,'consultaBoletim')]")));
    }

    static void ExtrairEExibirResultados(IWebDriver driver, WebDriverWait wait)
    {
        Console.WriteLine("\nTabela encontrada. Extraindo dados...\n");

        var tabela = TryFindElement(driver, By.ClassName("tabela"));
        var linhas = tabela.FindElements(By.TagName("tr"));

        Console.WriteLine($"{"Data",-12} | {"Moeda",-7} | {"Compra (R$)",15} | {"Venda (R$)",15} | {"Parid. Compra",15} | {"Parid. Venda",15}");
        Console.WriteLine(new string('-', 90));

        foreach (var linha in linhas)
        {
            var colunas = linha.FindElements(By.TagName("td"));
            if (colunas.Count < 6) continue;

            Console.WriteLine(
                $"{colunas[0].Text,-12} | " +
                $"{colunas[1].Text,-7} | " +
                $"{colunas[2].Text,15} | " +
                $"{colunas[3].Text,15} | " +
                $"{colunas[4].Text,15} | " +
                $"{colunas[5].Text,15}"
            );
        }
    }
}
