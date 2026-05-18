
//örnek guid
string data = "0201ecf3-7e30-4177-8962-258a505068ae";

char[] alphabet = {
    'A','B','C','D','E','F','G','H','I','J',
    'K','L','M','N','O','P','Q','R','S','T',
    'U','V','W','X','Y','Z'
};

void KucukYap(char[] arr)
{
    for(int i = 0; i < arr.Length; i++)
    {
        arr[i] = char.ToLower(arr[i]);
    }
}

KucukYap(alphabet);

string SayiYap(string data)
{
    data = data.Replace("-", "").ToLower();

    string result = "";

    for (int i = 0; i < data.Length; i++)
    {
        char c = data[i];

        for (int j = 0; j < alphabet.Length; j++)
        {
            if (c == alphabet[j])
            {
                result += (j + 1).ToString();
                break;
            }
        }
    }

    return result;
}
Console.WriteLine(SayiYap(data));