// Вариант 5


// Создаём генератор случайных чисел
Random rnd = new Random();
int n = rnd.Next(3, 6);

// Объявляем три квадратные матрицы
double[,] A = new double[n, n];
double[,] B = new double[n, n];
double[,] C = new double[n, n];

for (int i = 0; i < n; i++)
    for (int j = 0; j < n; j++)
    {
        A[i, j] = rnd.Next(-10, 11);  
        B[i, j] = rnd.Next(-10, 11);  
        C[i, j] = A[i, j] + B[i, j];  
    }


PrintMatrix(A, "A");
PrintMatrix(B, "B");
PrintMatrix(C, "C");

double normA = Norm(A);
double normB = Norm(B);
double normC = Norm(C);

Console.WriteLine($"Норма A: {normA:F2}");
Console.WriteLine($"Норма B: {normB:F2}");
Console.WriteLine($"Норма C: {normC:F2}");

// Находим наименьшую из трёх норм
double min = Math.Min(normA, Math.Min(normB, normC));
Console.WriteLine($"Наименьшая норма: {min:F2}");

// Определяем, какая матрица имеет наименьшую норму, и выводим её
if (normA == min) PrintMatrix(A, "A (наименьшая норма)");
else if (normB == min) PrintMatrix(B, "B (наименьшая норма)");
else PrintMatrix(C, "C (наименьшая норма)");



double Norm(double[,] m)
{
    double max = 0;  

    // Перебираем столбцы матрицы
    for (int j = 0; j < n; j++)
    {
        double sum = 0; 

        
        for (int i = 0; i < n; i++)
            sum += Math.Abs(m[i, j]);  

        
        if (sum > max) max = sum;
    }

    return max;
}

void PrintMatrix(double[,] m, string name)
{
    Console.WriteLine($"\nМатрица {name}:");

    
    for (int i = 0; i < n; i++)
    {
        
        for (int j = 0; j < n; j++)
            
            Console.Write($"{m[i, j],6:F1}");

        Console.WriteLine();  
    }
}
