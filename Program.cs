using AljabarLibraries; // import dari class library aljabar

class Program {
    static void Main(string[] args)
    {
        // Test Akar Persamaan Kuadrat: x^2 - 3x - 10 = 0
        double[] inputAkar = { 1, -3, -10 };
        double[] hasilAkar = PersamaanAljabar.AkarPersamaanKuadrat(inputAkar);
        Console.WriteLine($"Akar dari x^2 - 3x - 10: {{{hasilAkar[0]}, {hasilAkar[1]}}}");

        // Test Hasil Kuadrat: (2x - 3)^2
        double[] inputKuadrat = { 2, -3 };
        double[] hasilKuadrat = PersamaanAljabar.HasilKuadrat(inputKuadrat);
        Console.WriteLine($"Kuadrat dari (2x - 3): {{{hasilKuadrat[0]}x^2, {hasilKuadrat[1]}x, {hasilKuadrat[2]}}}");
    }
}