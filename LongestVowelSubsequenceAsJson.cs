using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public static string LongestVowelSubsequenceAsJson(List<string> words)
{
	// Sesli harfler tanýmlanýyor
	var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };

	// Sonuç listesi
	var results = new List<object>();

	foreach (var word in words)
	{
		string longestSequence = "";
		string currentSequence = "";

		foreach (char c in word)
		{
			if (vowels.Contains(char.ToLower(c)))
			{
				currentSequence += c;
				if (currentSequence.Length > longestSequence.Length)
				{
					longestSequence = currentSequence;
				}
			}
			else
			{
				currentSequence = "";
			}
		}

		results.Add(new
		{
			word = word,
			sequence = longestSequence,
			length = longestSequence.Length
		});
	}

	// JSON string olarak döndürülüyor
	return JsonSerializer.Serialize(results);
}