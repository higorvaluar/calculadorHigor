using System;

class Program
{
    static void Main()
    {
        int pessoasAtivas = 1000;
        int pessoasAuxilio = 1200;

        int funcionariosPrefeitura = 125;
        int funcionariosComercio = 250;
        int funcionariosIndustria = 625;

        double salarioPrefeitura = 20000.0;
        double salarioComercio = 7500.0;
        double salarioIndustria = 10000.0;

        double caixaPrefeitura = 54_900_000.0;
        double caixaComercio = 100_000_000.0;
        double caixaIndustria = 500_000_000.0;

        double valorBolsa = 793.33;

        double precoVendaNoComercio = 203.0;
        double precoVendaIndustriaParaComercio = 75.0;
        double custoProducaoPorItem = 42.75;

        double taxaEncargosEmpregador = 0.61;
        double taxaImpostoColaborador = 0.25;
        double taxaImpostoVendaComercio = 0.38;
        double taxaImpostoVendaIndustria = 0.18;

        int mesAtual = 0;

        while (true)
        {
            mesAtual++;

            double impostoMesComercio = 0;
            double impostoMesIndustria = 0;
            double impostoMesPopulacao = 0;

            double folhaPrefeitura = funcionariosPrefeitura * salarioPrefeitura;
            double impostoSalarioPrefeitura = folhaPrefeitura * taxaImpostoColaborador;
            double salarioLiquidoPrefeitura = folhaPrefeitura - impostoSalarioPrefeitura;

            caixaPrefeitura -= folhaPrefeitura;
            caixaPrefeitura += impostoSalarioPrefeitura;
            impostoMesPopulacao += impostoSalarioPrefeitura;

            double folhaComercio = funcionariosComercio * salarioComercio;
            double impostoSalarioComercio = folhaComercio * taxaImpostoColaborador;
            double salarioLiquidoComercio = folhaComercio - impostoSalarioComercio;
            double encargosComercio = folhaComercio * taxaEncargosEmpregador;

            caixaComercio -= (folhaComercio + encargosComercio);
            caixaPrefeitura += (impostoSalarioComercio + encargosComercio);

            impostoMesPopulacao += impostoSalarioComercio;
            impostoMesComercio += encargosComercio;

            if (caixaComercio < 0)
                EncerrarSimulacao("Comércio quebrou ao pagar salários", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            double folhaIndustria = funcionariosIndustria * salarioIndustria;
            double impostoSalarioIndustria = folhaIndustria * taxaImpostoColaborador;
            double salarioLiquidoIndustria = folhaIndustria - impostoSalarioIndustria;
            double encargosIndustria = folhaIndustria * taxaEncargosEmpregador;

            caixaIndustria -= (folhaIndustria + encargosIndustria);
            caixaPrefeitura += (impostoSalarioIndustria + encargosIndustria);

            impostoMesPopulacao += impostoSalarioIndustria;
            impostoMesIndustria += encargosIndustria;

            if (caixaIndustria < 0)
                EncerrarSimulacao("Indústria quebrou ao pagar salários", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            double gastoBolsaTotal = pessoasAuxilio * valorBolsa;
            caixaPrefeitura -= gastoBolsaTotal;

            // Renda total calculada para referência (não altera a regra do estoque mínimo do enunciado)
            double rendaTotalDaSociedade = salarioLiquidoPrefeitura + salarioLiquidoComercio + salarioLiquidoIndustria + gastoBolsaTotal;

            int itensVendidosNoMes = pessoasAtivas;
            double faturamentoBrutoComercio = itensVendidosNoMes * precoVendaNoComercio;

            double impostoVendaComercio = faturamentoBrutoComercio * taxaImpostoVendaComercio;
            double faturamentoLiquidoComercio = faturamentoBrutoComercio - impostoVendaComercio;

            caixaComercio += faturamentoLiquidoComercio;
            caixaPrefeitura += impostoVendaComercio;
            impostoMesComercio += impostoVendaComercio;

            double custoReposicaoEstoque = itensVendidosNoMes * precoVendaIndustriaParaComercio;

            if (caixaComercio < custoReposicaoEstoque)
                EncerrarSimulacao("Comércio não conseguiu repor estoque", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            double custoTotalProducao = itensVendidosNoMes * custoProducaoPorItem;

            if (caixaIndustria < custoTotalProducao)
                EncerrarSimulacao("Indústria não conseguiu produzir", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            caixaComercio -= custoReposicaoEstoque;

            double impostoVendaIndustria = custoReposicaoEstoque * taxaImpostoVendaIndustria;
            double receitaLiquidaIndustria = custoReposicaoEstoque - impostoVendaIndustria;

            caixaIndustria += receitaLiquidaIndustria;
            caixaPrefeitura += impostoVendaIndustria;
            impostoMesIndustria += impostoVendaIndustria;

            caixaIndustria -= custoTotalProducao;

            if (caixaIndustria < 0)
                EncerrarSimulacao("Indústria quebrou após produção", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            ImprimirResumoDoMes(mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            if (caixaComercio <= 0)
                EncerrarSimulacao("Comércio ficou sem caixa", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);

            if (caixaIndustria <= 0)
                EncerrarSimulacao("Indústria ficou sem caixa", mesAtual, caixaPrefeitura, caixaComercio, caixaIndustria, impostoMesComercio, impostoMesIndustria, impostoMesPopulacao);
        }
    }

    static void ImprimirResumoDoMes(int mesAtual, double caixaPrefeitura, double caixaComercio, double caixaIndustria, double impostoMesComercio, double impostoMesIndustria, double impostoMesPopulacao)
    {
        int anoAtual = (mesAtual - 1) / 12 + 1;
        int mesDoAno = (mesAtual - 1) % 12 + 1;

        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine($"║  MÊS {mesAtual,-3}  |  ANO {anoAtual,-2}  |  MÊS {mesDoAno,-2}              ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine($"║ Prefeitura : R$ {caixaPrefeitura,15:N2}               ║");
        Console.WriteLine($"║ Comércio   : R$ {caixaComercio,15:N2}               ║");
        Console.WriteLine($"║ Indústria  : R$ {caixaIndustria,15:N2}               ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine($"║ Impostos Comércio   : R$ {impostoMesComercio,12:N2}       ║");
        Console.WriteLine($"║ Impostos Indústria  : R$ {impostoMesIndustria,12:N2}       ║");
        Console.WriteLine($"║ Impostos População  : R$ {impostoMesPopulacao,12:N2}       ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    static void EncerrarSimulacao(string motivoFim, int mesAtual, double caixaPrefeitura, double caixaComercio, double caixaIndustria, double impostoMesComercio, double impostoMesIndustria, double impostoMesPopulacao)
    {
        int ciclosDeGestao = mesAtual / 48;

        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║            FIM DA SIMULAÇÂO               ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine($"║ Motivo: {motivoFim,-33} ║");
        Console.WriteLine($"║ Meses executados : {mesAtual,-18} ║");
        Console.WriteLine($"║ Ciclos de gestão : {ciclosDeGestao,-18} ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine($"║ Prefeitura : R$ {caixaPrefeitura,15:N2}               ║");
        Console.WriteLine($"║ Comércio   : R$ {caixaComercio,15:N2}               ║");
        Console.WriteLine($"║ Indústria  : R$ {caixaIndustria,15:N2}               ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine($"║ Impostos Comércio   : R$ {impostoMesComercio,12:N2}       ║");
        Console.WriteLine($"║ Impostos Indústria  : R$ {impostoMesIndustria,12:N2}       ║");
        Console.WriteLine($"║ Impostos População  : R$ {impostoMesPopulacao,12:N2}       ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");

        Environment.Exit(0);
    }
}
