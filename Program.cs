string text = "Ordeyimi qaytar";
int start = 9;
int length = 6;

string result = "";
for (int i = start; i < start + length; i++)
{
    result += text[i];
}

Console.WriteLine(result);  
