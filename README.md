# Bible Verse Generator (C# / Windows Forms)

A Windows desktop app that shows a random Bible verse at the click of a button. I built it as a personal project while taking C# (CMPR 213).

## What it does
- Click the button to get a random verse with its book, chapter and verse number
- Simple Windows Forms window with labels and a text box

## How it's built
- A `Verse` struct holds the book, chapter, verse number and text
- The verses are stored in a `List<Verse>` when the form loads
- `Random` picks a verse to show each time

## Run it
Open `Bible Verse Generator.sln` in Visual Studio and press **F5**. Needs Windows and .NET.

Antonio Leana
