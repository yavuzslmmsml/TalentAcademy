using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
{
    // Liste boş veya null ise boş JSON dizisi döndür
    if (numbers == null || numbers.Count == 0)
        return "[]";

    //  maxSubArray: toplamı en büyük artan alt dizi
    List<int> maxSubArray = new List<int>();
    int maxSum = int.MinValue; // maxSubArray toplamını saklamak için

    //  currentSubArray: geçici olarak takip edilen artan alt dizi
    List<int> currentSubArray = new List<int> { numbers[0] };
    int currentSum = numbers[0]; // currentSubArray toplamını saklamak için

    //  Listeyi baştan sona dolaş
    for (int i = 1; i < numbers.Count; i++)
    {
        if (numbers[i] > numbers[i - 1])
        {
            // Eğer sayı önceki sayıdan büyükse, artan alt dizi devam ediyor
            currentSubArray.Add(numbers[i]);
            currentSum += numbers[i]; // toplamı güncelle
        }
        else
        {
            // Alt dizi sona erdi, toplamı maxSum ile karşılaştır
            if (currentSum > maxSum)
            {
                maxSubArray = new List<int>(currentSubArray);
                maxSum = currentSum;
            }

            // Yeni alt dizi başlat
            currentSubArray = new List<int> { numbers[i] };
            currentSum = numbers[i];
        }
    }

    //  Döngü sonunda son alt diziyi de kontrol et
    if (currentSum > maxSum)
    {
        maxSubArray = currentSubArray;
        maxSum = currentSum;
    }

    //  Sonuç JSON olarak döndür
    return JsonSerializer.Serialize(maxSubArray);
}
