// See https://aka.ms/new-console-template for more information
using System;

var Geld = 0;
var IsJokerUsed = false;

Console.WriteLine("Wo spielt Christiano Ronaldo momentan");
Console.WriteLine("a Real Madrid b bei Al Nasar c bei Mancherster City");
var answear = Console.ReadKey().Key;

Console.WriteLine();
if (answear == ConsoleKey.J)
{
    if (IsJokerUsed == false)
    {
        Console.WriteLine("Es ist nicht bei Mancherster City ");

    }
    else
    {
        Console.WriteLine("Du hast schon Joker verwendet");
    }
}
else
{
    Console.WriteLine("Keinen Joker, was ist deine Antwort?");
}
    answear = Console.ReadKey().Key;
if (answear == ConsoleKey.B)
{
    Console.WriteLine("Diese Antwort ist Richtig");
    Console.WriteLine("Sie haben jetzt 1000Fr");
}
else
{
    Console.WriteLine("Diese Antwort ist Falsch");
    return;
}


Console.WriteLine("Möchten sie weitter machen?");
 answear = Console.ReadKey().Key;
Geld += 1000;


    Console.WriteLine();
if (answear == ConsoleKey.J)
{
    Console.WriteLine("ja");
}
 if(answear == ConsoleKey.N)
{
    Console.WriteLine("Nein");
    

    Environment.Exit(0);
}
Console.WriteLine("Wie viele Kontinente gibt es au dieser Welt?");
Console.WriteLine("A 7 Kontinente B 5 Kontinente  C 9 Kontinente" );
answear = Console.ReadKey().Key;
if (IsJokerUsed == false)
{
    Console.WriteLine("Es sind nicht 9 Kontinente");
}
else
{
    Console.WriteLine("Du hast schon Joker verwendet");
}
Geld += 1000;
Console.WriteLine();

if (answear == ConsoleKey.A)
{
    Console.WriteLine("Diese Antwort ist Richtig");
    Console.WriteLine("Sie haben jetzt 2000Fr");
    
}
else
{
    Console.WriteLine("Diese Antwort ist Falsch");
    return;
}
Console.WriteLine("Möchten sie weitter machen?");
answear = Console.ReadKey().Key;
Geld += 1000;
Console.WriteLine();

if (answear == ConsoleKey.J)
{
    Console.WriteLine("ja");
}
if (answear == ConsoleKey.N)
{
    Console.WriteLine("Nein");
    Environment.Exit(0);
}
Console.WriteLine("Im welchen Jahr starb John F. Kennedy?");
Console.WriteLine("A 1967 B 1973 C 1963");
answear = Console.ReadKey().Key;
if (IsJokerUsed == false)
{
    Console.WriteLine("Er starb nicht im Jahr 1967");
}
else
{
    Console.WriteLine("Du hast schon Joker verwendet");
}
Geld += 1000;
Console.WriteLine();

if (answear == ConsoleKey.C)
{
    Console.WriteLine("Diese Antwort ist Richtig");
    Console.WriteLine("Sie haben jetzt 3000Fr");
}
else
{
    Console.WriteLine("Diese Antwort ist Falsch");
    return;
}
Console.WriteLine("Möchten sie weitter machen?");
answear = Console.ReadKey().Key;
Geld += 1000;
Console.WriteLine();

if (answear == ConsoleKey.J)
{
    Console.WriteLine("ja");
}
if (answear == ConsoleKey.N)
{
    Console.WriteLine("Nein");
    Environment.Exit(0);
}
Console.WriteLine("Welches Land hat am meisten Inseln?");
Console.WriteLine("A Schweden B Grichenland C Kanada");
answear = Console.ReadKey().Key;
if (IsJokerUsed == false)
{
    Console.WriteLine("Das Land liegt in Europa");
}
else
{
    Console.WriteLine("Du hast schon Joker verwendet");
}
Geld += 1000;
Console.WriteLine();

if (answear == ConsoleKey.A)
{
    Console.WriteLine("Diese Antwort ist Richtig");
    Console.WriteLine("Sie haben jetzt 4000Fr");
}
else
{
    Console.WriteLine("Diese Antwort ist Falsch");
    return;
}
Console.WriteLine("Möchten sie weitter machen?");
answear = Console.ReadKey().Key;
Geld += 1000;
Console.WriteLine();

if (answear == ConsoleKey.J)
{
    Console.WriteLine("ja");
}
if (answear == ConsoleKey.N)
{
    Console.WriteLine("Nein");
    Environment.Exit(0);
}
Console.WriteLine("Wie lautet das chemische Symbol für Gold?");
Console.WriteLine("A ah B jh C au");
answear = Console.ReadKey().Key;
if (IsJokerUsed == false)
{
    Console.WriteLine("Der Buchstaben fängt mit a an");
}
else
{
    Console.WriteLine("Du hast schon Joker verwendet");
}
Console.WriteLine();
Geld += 1000;
if (answear == ConsoleKey.C)
{

}