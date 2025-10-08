// Cálculo de média e aprovação
float Nota1, Nota2, Nota3;
Console.WriteLine("Digite três notas: ");
Nota1 = float.Parse(Console.ReadLine());
Nota2 = float.Parse(Console.ReadLine());
Nota3 = float.Parse(Console.ReadLine());

if ((Nota1 + Nota2 + Nota3) / 3 >= 7)
{
    Console.WriteLine("Aprovado");
}
else
{
    Console.WriteLine("Reprovado");
}
Console.ReadKey();


// Verificação de par ou ímpar
int Number;
Console.WriteLine("Digite um número inteiro: ");
Number = int.Parse(Console.ReadLine());

if (Number % 2 == 0)
{
    Console.WriteLine("Esse número é par.");
}
else
{
    Console.WriteLine("Esse número é ímpar.");
}
Console.ReadKey();


// Maior de dois números
float Num1, Num2;
Console.WriteLine("Digite dois números: ");
Num1 = float.Parse(Console.ReadLine());
Num2 = float.Parse(Console.ReadLine());

if (Num1 > Num2)
{
    Console.WriteLine(Num1 + "é maior");
}
else if (Num2 > Num1)
{
    Console.WriteLine(Num2 + "é maior");
}
else
{
    Console.WriteLine("Os dois números são iguais");
}
Console.ReadKey();


// Cálculo de IMC (Índice de Massa Corporal)
float Peso, Altura, IMC;
Console.WriteLine("Digite seu peso e sua altura: ");
Peso = float.Parse(Console.ReadLine());
Altura = float.Parse(Console.ReadLine());
IMC = Peso / (Altura * Altura);

if (IMC < 18.5) { Console.WriteLine("Está abaixo do peso"); }
else if (IMC < 24.9) { Console.WriteLine("Está com peso normal"); }
else if (IMC < 29.9) { Console.WriteLine("Está sobrepeso"); }
else { Console.WriteLine("Está obeso"); }
Console.ReadKey();


// Verificação de múltiplos
int Number1, Number2;
Console.WriteLine("Digite dois números inteiros: ");
Number1 = int.Parse(Console.ReadLine());
Number2 = int.Parse(Console.ReadLine());

if (Number1 % Number2 == 0)
{
    Console.WriteLine(Number1 + " é múltiplo de " + Number2);
}
else if (Number2 % Number1 == 0)
{
    Console.WriteLine(Number2 + " é múltiplo de " + Number1);
}
else
{
    Console.WriteLine("Nenhum número é múltiplo do outro");
}
Console.ReadKey();


// Cálculo de desconto em produto
double Preco;
int Pagamento;
Console.WriteLine("Digite o preço do produto: ");
Preco = double.Parse(Console.ReadLine());
Console.WriteLine("Escolhe uma forma de pagamento:\n1 - à vista\n2 - parcelado");
Pagamento = int.Parse(Console.ReadLine());

if (Pagamento == 1)
{
    Preco *= 0.9;
}

Console.WriteLine("Valor a ser pago: " + Preco);
Console.ReadKey();


// Classificação de triângulo
int Lado1, Lado2, Lado3;
Console.WriteLine("Digite os três lado do triângulo: ");
Lado1 = int.Parse(Console.ReadLine());
Lado2 = int.Parse(Console.ReadLine());
Lado3 = int.Parse(Console.ReadLine());

if (Lado1 < Lado2 + Lado3 && Lado2 < Lado1 + Lado3 && Lado3 < Lado1 + Lado2)
{
    if (Lado1 == Lado2 && Lado2 == Lado3)
    {
        Console.WriteLine("Triângulo Equilátero");
    }
    else if (Lado1 == Lado2 || Lado2 == Lado3 || Lado1 == Lado3)
    {
        Console.WriteLine("Triângulo Isósceles");
    }
    else
    {
        Console.WriteLine("Triângulo Escaleno");
    }
}
else
{
    Console.WriteLine("Não é um triângulo");
}
Console.ReadKey();


// Cálculo de média ponderada
float Grade1, Grade2, Grade3;
int Weight1, Weight2, Weight3;

Console.WriteLine("Digite a primeiro nota e seu peso: ");
Grade1 = float.Parse(Console.ReadLine());
Weight1 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite a segunda nota e seu peso: ");
Grade2 = float.Parse(Console.ReadLine());
Weight2 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite a terceira nota e seu peso: ");
Grade3 = float.Parse(Console.ReadLine());
Weight3 = int.Parse(Console.ReadLine());

float WeightedMean = (Grade1 * Weight1 + Grade2 * Weight2 + Grade3 * Weight3) / (Weight1 + Weight2 + Weight3);

if (WeightedMean < 5)
{
    Console.WriteLine("Nota D");
}
else if (WeightedMean < 7)
{
    Console.WriteLine("Nota C");
}
else if (WeightedMean < 9)
{
    Console.WriteLine("Nota B");
}
else
{
    Console.WriteLine("Nota A");
}
Console.ReadKey();