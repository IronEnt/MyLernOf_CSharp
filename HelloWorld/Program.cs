Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

for (int i = 0; i <= 10000; i++)
{
    string emoji = char.ConvertFromUtf32(0x1f600 + i);
    Console.WriteLine(emoji);
}
