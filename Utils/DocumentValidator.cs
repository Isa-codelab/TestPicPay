using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestPicPay.Utils
{
    public static class DocumentValidator
    {
        public static bool IsValid(string document)
        {
            if (string.IsNullOrWhiteSpace(document))
                return false;

            var digits = new string(document.Where(char.IsDigit).ToArray());

            return digits.Length switch
            {
                11 => IsValidCpf(digits),
                14 => IsValidCnpj(digits),
                _ => false
            };
        }

        private static bool IsValidCpf(string cpf)
        {
            if (cpf.Distinct().Count() == 1)
                return false;

            int[] weights1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] weights2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            var digit1 = CalculateDigit(cpf[..9], weights1);
            var digit2 = CalculateDigit(cpf[..10], weights2);

            return cpf.EndsWith($"{digit1}{digit2}");
        }

        private static bool IsValidCnpj(string cnpj)
        {
            if (cnpj.Distinct().Count() == 1)
                return false;

            int[] weights1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] weights2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            var digit1 = CalculateDigit(cnpj[..12], weights1);
            var digit2 = CalculateDigit(cnpj[..13], weights2);

            return cnpj.EndsWith($"{digit1}{digit2}");
        }

        private static int CalculateDigit(string baseDigits, int[] weights)
        {
            var sum = baseDigits
                .Select((c, i) => (c - '0') * weights[i])
                .Sum();

            var remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }
    }
}