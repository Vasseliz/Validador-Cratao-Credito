using System;
using System.Text.RegularExpressions;

namespace ValidadorCartaoCredito
{
    public enum BandeiraCartao
    {
        Desconhecida,
        Visa,
        Mastercard,
        AmericanExpress,
        DinersClub,
        Discover,
        JCB,
        Elo,
        Hipercard,
        Aura
    }

    public class ValidadorCartao
    {
        public static bool ValidarNumero(string numeroCartao)
        {
            numeroCartao = Regex.Replace(numeroCartao, @"\s|-", "");

            if (!Regex.IsMatch(numeroCartao, @"^\d+$"))
                return false;

            if (numeroCartao.Length < 13 || numeroCartao.Length > 19)
                return false;

            int soma = 0;
            bool alternar = false;

            for (int i = numeroCartao.Length - 1; i >= 0; i--)
            {
                int digito = int.Parse(numeroCartao[i].ToString());

                if (alternar)
                {
                    digito *= 2;
                    if (digito > 9)
                        digito -= 9;
                }

                soma += digito;
                alternar = !alternar;
            }

            return soma % 10 == 0;
        }

        public static BandeiraCartao IdentificarBandeira(string numeroCartao)
        {
            numeroCartao = Regex.Replace(numeroCartao, @"\s|-", "");

            if (string.IsNullOrWhiteSpace(numeroCartao))
                return BandeiraCartao.Desconhecida;

            if (Regex.IsMatch(numeroCartao, @"^4[0-9]{12}(?:[0-9]{3})?$"))
                return BandeiraCartao.Visa;

            if (Regex.IsMatch(numeroCartao, @"^5[1-5][0-9]{14}$") ||
                Regex.IsMatch(numeroCartao, @"^2(?:2(?:2[1-9]|[3-9][0-9])|[3-6][0-9]{2}|7(?:[0-1][0-9]|20))[0-9]{12}$"))
                return BandeiraCartao.Mastercard;

            if (Regex.IsMatch(numeroCartao, @"^3[47][0-9]{13}$"))
                return BandeiraCartao.AmericanExpress;

            if (Regex.IsMatch(numeroCartao, @"^3(?:0[0-5]|[68][0-9])[0-9]{11}$"))
                return BandeiraCartao.DinersClub;

            if (Regex.IsMatch(numeroCartao, @"^6(?:011|5[0-9]{2}|4[4-9][0-9]|22(?:1(?:2[6-9]|[3-9][0-9])|[2-8][0-9]{2}|9(?:[01][0-9]|2[0-5])))[0-9]{12}$"))
                return BandeiraCartao.Discover;

            if (Regex.IsMatch(numeroCartao, @"^(?:2131|1800|35[0-9]{3})[0-9]{11}$"))
                return BandeiraCartao.JCB;

            if (Regex.IsMatch(numeroCartao, @"^(4011|4312|4389|4514|4573|5041|5066|5067|509[0-9]|6277|6362|6363|650[0-9]|6516|6550)[0-9]{12}$"))
                return BandeiraCartao.Elo;

            if (Regex.IsMatch(numeroCartao, @"^(38|60)[0-9]{11,17}$"))
                return BandeiraCartao.Hipercard;

            if (Regex.IsMatch(numeroCartao, @"^50[0-9]{14,17}$"))
                return BandeiraCartao.Aura;

            return BandeiraCartao.Desconhecida;
        }

        public static (bool valido, BandeiraCartao bandeira) ValidarCompleto(string numeroCartao)
        {
            bool valido = ValidarNumero(numeroCartao);
            BandeiraCartao bandeira = IdentificarBandeira(numeroCartao);

            return (valido, bandeira);
        }

        public static string FormatarNumeroMascarado(string numeroCartao)
        {
            numeroCartao = Regex.Replace(numeroCartao, @"\s|-", "");

            if (numeroCartao.Length < 4)
                return new string('*', numeroCartao.Length);

            string ultimos4 = numeroCartao.Substring(numeroCartao.Length - 4);
            string mascarado = new string('*', numeroCartao.Length - 4) + ultimos4;

            string formatado = "";
            for (int i = 0; i < mascarado.Length; i++)
            {
                if (i > 0 && i % 4 == 0)
                    formatado += " ";
                formatado += mascarado[i];
            }

            return formatado;
        }

        public static bool ValidarDataValidade(int mes, int ano)
        {
            if (mes < 1 || mes > 12)
                return false;

            if (ano < 100)
                ano += 2000;

            DateTime dataValidade = new DateTime(ano, mes, DateTime.DaysInMonth(ano, mes));
            return dataValidade >= DateTime.Now;
        }

        public static bool ValidarCVV(string cvv, BandeiraCartao bandeira)
        {
            if (string.IsNullOrWhiteSpace(cvv))
                return false;

            int tamanhoEsperado = bandeira == BandeiraCartao.AmericanExpress ? 4 : 3;

            return Regex.IsMatch(cvv, $@"^\d{{{tamanhoEsperado}}}$");
        }
    }

    public class ResultadoValidacao
    {
        public bool NumeroValido { get; set; }
        public bool DataValida { get; set; }
        public bool CVVValido { get; set; }
        public BandeiraCartao Bandeira { get; set; }
        public string NumeroMascarado { get; set; }
        public bool CartaoValido => NumeroValido && DataValida && CVVValido;

        public override string ToString()
        {
            return $"Bandeira: {Bandeira}\n" +
                   $"Número válido: {NumeroValido}\n" +
                   $"Data válida: {DataValida}\n" +
                   $"CVV válido: {CVVValido}\n" +
                   $"Cartão válido: {CartaoValido}\n" +
                   $"Número: {NumeroMascarado}";
        }
    }

    // Programa de exemplo
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║     VALIDADOR DE CARTÃO DE CRÉDITO                ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");

            while (true)
            {
                Console.WriteLine("\n" + new string('═', 52));
                Console.Write("📇 Digite o número do cartão (ou 'sair'): ");
                string numeroCartao = Console.ReadLine();

                if (numeroCartao?.ToLower() == "sair")
                {
                    Console.WriteLine("\n👋 Até logo!");
                    break;
                }

                if (string.IsNullOrWhiteSpace(numeroCartao))
                {
                    Console.WriteLine("❌ Número inválido! Tente novamente.");
                    continue;
                }

                // Validação do número
                var (valido, bandeira) = ValidadorCartao.ValidarCompleto(numeroCartao);
                string mascarado = ValidadorCartao.FormatarNumeroMascarado(numeroCartao);

                Console.WriteLine("\n" + new string('─', 52));
                Console.WriteLine($"🏦 Bandeira detectada: {bandeira}");
                Console.WriteLine($"✓  Número válido (Luhn): {(valido ? "✅ SIM" : "❌ NÃO")}");
                Console.WriteLine($"🔒 Número mascarado: {mascarado}");

                if (!valido)
                {
                    Console.WriteLine("\n⚠️  Número de cartão inválido! Verifique os dígitos.");
                    continue;
                }

                // Pedir data de validade
                Console.Write("\n📅 Digite o mês de validade (1-12): ");
                string mesStr = Console.ReadLine();
                
                if (!int.TryParse(mesStr, out int mes) || mes < 1 || mes > 12)
                {
                    Console.WriteLine("❌ Mês inválido!");
                    continue;
                }

                Console.Write("📅 Digite o ano de validade (ex: 2025 ou 25): ");
                string anoStr = Console.ReadLine();
                
                if (!int.TryParse(anoStr, out int ano))
                {
                    Console.WriteLine("❌ Ano inválido!");
                    continue;
                }

                bool dataValida = ValidadorCartao.ValidarDataValidade(mes, ano);
                Console.WriteLine($"✓  Data de validade: {(dataValida ? "✅ VÁLIDA" : "❌ VENCIDA")}");

                // Pedir CVV
                int cvvEsperado = bandeira == BandeiraCartao.AmericanExpress ? 4 : 3;
                Console.Write($"\n🔐 Digite o CVV ({cvvEsperado} dígitos): ");
                string cvv = Console.ReadLine();
                
                bool cvvValido = ValidadorCartao.ValidarCVV(cvv, bandeira);
                Console.WriteLine($"✓  CVV válido: {(cvvValido ? "✅ SIM" : "❌ NÃO")}");

                // Resultado final
                Console.WriteLine("\n" + new string('═', 52));
                
                var resultado = new ResultadoValidacao
                {
                    NumeroValido = valido,
                    Bandeira = bandeira,
                    DataValida = dataValida,
                    CVVValido = cvvValido,
                    NumeroMascarado = mascarado
                };

                if (resultado.CartaoValido)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("🎉 CARTÃO COMPLETAMENTE VÁLIDO! 🎉");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("⚠️  CARTÃO COM PROBLEMAS - NÃO ACEITAR");
                    Console.ResetColor();
                }
                
                Console.WriteLine(new string('═', 52));
                
                // Mostrar resumo
                Console.WriteLine("\n📋 RESUMO:");
                Console.WriteLine($"   Bandeira: {resultado.Bandeira}");
                Console.WriteLine($"   Número: {resultado.NumeroMascarado}");
                Console.WriteLine($"   Validade: {mes:D2}/{ano}");
                Console.WriteLine($"   Status: {(resultado.CartaoValido ? "APROVADO" : "REJEITADO")}");
            }
        }
    }
}