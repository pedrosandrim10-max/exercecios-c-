//declaração das variaveis
double raio = 0.0;
double area = 0.0;
double pi = 3.14159;

Console.WriteLine("----- Cálculo da área de um círculo");
Console.Write("Informe o valor do raio do círculo ");
raio = Convert.ToDouble(Console.ReadLine());

//calculo da area
area = pi * (raio * raio);

//exibir o resultado no terminal
//interpolação de variaveis

Console.WriteLine($"O valor da area do círculo é {area:F3}");
