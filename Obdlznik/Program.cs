Console.SetCursorPosition(9, 5);
Console.Write("╔");
Console.SetCursorPosition(21, 5);
Console.Write("╗");
Console.SetCursorPosition(9, 9);
Console.Write("╚");
Console.SetCursorPosition(21, 9);
Console.Write("╝");

for (int y = 6; y <= 8; y++)
{
    Console.SetCursorPosition(9, y);
    Console.Write("║");

    Console.SetCursorPosition(21, y);
    Console.Write("║");
}

for (int x = 10; x <= 20; x++)
{
    Console.SetCursorPosition(x, 5);
    Console.Write("═");
}

for (int x = 10; x <= 20; x++)
{
    Console.SetCursorPosition(x, 9);
    Console.Write("═");
}
