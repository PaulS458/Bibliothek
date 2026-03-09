Imports System
Imports System.Collections.Generic

' ============================================================
' PROJEKT: Bibliotheksverwaltungssystem
' BESCHREIBUNG: Verwaltung von Büchern und Nutzern, 
'               inklusive Ausleih- und Rückgabefunktionalität.
' ============================================================

Module Bibliothek

    Dim Testdaten As String = "978-3-16-148410-0;Einführung in die Informatik;Müller;verfügbar|" &
    "978-0-13-110362-7;Programmieren mit VB.NET;Schneider;verfügbar|" &
    "978-3-540-69006-6;Grundlagen der Softwaretechnik;Meier;ausgeliehen|" &
    "978-3-642-05445-3;Datenstrukturen und Algorithmen;Klein;verfügbar"

    Dim DatenBenutzer As String = "U001;Max Mustermann|" &
    "U002;Erika Musterfrau|" &
    "U003;Hans Meier|" &
    "U004;Laura Schmidt"

    Dim eingabe As String
    Dim buecherListe As New List(Of String())
    Dim nutzerListe As New List(Of String())

    Dim MaxNutzer As Integer = 999

    ''' ---------------------------------------------------------- 
    '''  
    ''' Einstiegspunkt des Programms. Steuert das Hauptmenü.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Enthält die zentrale While-Schleife zur Aufrechterhaltung des Programms.
    '''  
    Sub Main()
        LadeTestdaten()

        Dim programmBeenden As Boolean = False

        While programmBeenden = False
            Console.WriteLine(vbCrLf & "      BIBLIOTHEKSMENÜ")
            Console.WriteLine("A: Alle Bücher anzeigen")
            Console.WriteLine("B: Alle Nutzer anzeigen")
            Console.WriteLine("C: Neuer Nutzer")
            Console.WriteLine("D: Buch ausleihen")
            Console.WriteLine("E: Buch zurückgeben")
            Console.WriteLine("F: Bücher eines Nutzers anzeigen")
            Console.WriteLine("G: Programm beenden")
            Console.Write("Auswahl: ")

            eingabe = Console.ReadLine()

            If String.IsNullOrEmpty(eingabe) Then
                Console.WriteLine("Eingabe ungültig bitte wiederholen")
            Else
                Dim auswahl As Char = eingabe(0)

                If auswahl = "A" Or auswahl = "a" Then
                    AlleBuecher()
                ElseIf auswahl = "B" Or auswahl = "b" Then
                    AlleNutzer()
                ElseIf auswahl = "C" Or auswahl = "c" Then
                    NeuerNutzer()
                ElseIf auswahl = "D" Or auswahl = "d" Then
                    BuchAusleihen()
                ElseIf auswahl = "E" Or auswahl = "e" Then
                    BuchZurueckgeben()
                ElseIf auswahl = "F" Or auswahl = "f" Then
                    BuecherVonNutzer()
                ElseIf auswahl = "G" Or auswahl = "g" Then
                    programmBeenden = True
                Else
                    Console.WriteLine("Eingabe ungültig bitte wiederholen")
                End If
            End If

            ' Nebenmenü Steuerung
            Dim nebenmenü As Boolean = False
            While nebenmenü = False And programmBeenden = False
                If Not "ABCDEFGabcdefg".Contains(eingabe) Or eingabe = "" Then
                    Console.WriteLine("1 - Zurück zum Hauptmenü")
                    Console.WriteLine("2 - Programm beenden")
                    Console.Write("Auswahl: ")
                    Dim weiter As String = Console.ReadLine()

                    If weiter = "2" Then
                        programmBeenden = True
                        nebenmenü = True
                    ElseIf weiter = "1" Then
                        nebenmenü = True
                    Else
                        Console.WriteLine("falsche eingabe")
                    End If
                Else
                    nebenmenü = True
                End If
            End While
        End While
    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Wandelt die Test-Strings in Listen-Strukturen um.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Erstellt für jedes Buch 5 Felder (Index 4 für die Nutzer-ID).
    '''  
    Sub LadeTestdaten()
        Dim pfadBuecher As String = "buecher.csv"
        Dim pfadNutzer As String = "nutzer.csv"
        Dim zeilen() As String


        If File.Exists(pfadBuecher) Then
            zeilen = File.ReadAllLines(pfadBuecher)
        Else

            zeilen = Testdaten.Split("|"c)
        End If

        For Each eintrag In zeilen
            If Not String.IsNullOrWhiteSpace(eintrag) Then
                Dim daten = eintrag.Split(";"c)

                Dim buchMitNutzer(4) As String
                buchMitNutzer(0) = daten(0)
                buchMitNutzer(1) = daten(1)
                buchMitNutzer(2) = daten(2)
                buchMitNutzer(3) = daten(3)


                If daten.Length > 4 Then
                    buchMitNutzer(4) = daten(4)
                Else
                    buchMitNutzer(4) = ""
                End If
                buecherListe.Add(buchMitNutzer)
            End If
        Next


        If File.Exists(pfadNutzer) Then
            zeilen = File.ReadAllLines(pfadNutzer)
        Else

            zeilen = DatenBenutzer.Split("|"c)
        End If

        For Each eintrag In zeilen
            If Not String.IsNullOrWhiteSpace(eintrag) Then
                nutzerListe.Add(eintrag.Split(";"c))
            End If
        Next

    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Gibt alle Bücher in der Konsole aus.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Nutzt eine For-Each Schleife zur Iteration.
    '''  
    Sub AlleBuecher()
        Console.WriteLine(vbCrLf & "      ALLE BÜCHER ")
        For Each buch In buecherListe
            Console.WriteLine(buch(0) & " | " & buch(1) & " | " & buch(2) & " | " & buch(3))
        Next
    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Gibt alle Nutzer in der Konsole aus.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Basis für das geforderte Flussdiagramm (Aufgabe d).
    '''  
    Sub AlleNutzer()
        Console.WriteLine(vbCrLf & "      ALLE NUTZER ")
        For Each benutzer In nutzerListe
            Console.WriteLine(benutzer(0) & " | " & benutzer(1))
        Next
    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Legt einen neuen Nutzer an.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Berücksichtigt das Limit von 999 Nutzern und prüft auf Dubletten.
    '''  
    Sub NeuerNutzer()
        If nutzerListe.Count >= MaxNutzer Then
            Console.WriteLine("Limit von 999 Benutzern erreicht!")
            Return
        End If

        Console.Write("Neue Nutzer-ID: ")
        Dim id As String = Console.ReadLine()

        Dim existiert As Boolean = False
        For Each benutzer In nutzerListe
            If benutzer(0) = id Then
                existiert = True
            End If
        Next

        If existiert = True Then
            Console.WriteLine("Nutzer existiert bereits!")
        Else
            Console.Write("Name: ")
            Dim name As String = Console.ReadLine()
            If String.IsNullOrWhiteSpace(id) Or String.IsNullOrWhiteSpace(name) Then
                Console.WriteLine("ID oder Name darf nicht leer sein!")
            Else
                nutzerListe.Add(New String() {id, name})
                Console.WriteLine("Nutzer erfolgreich angelegt.")
            End If
        End If
    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Verknüpft eine ISBN mit einer Nutzer-ID zur Ausleihe.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Setzt den Status auf 'ausgeliehen' und speichert die ID in Index 4.
    '''  
    Sub BuchAusleihen()
        Console.Write("Nutzer-ID eingeben: ")
        Dim uID As String = Console.ReadLine()

        Dim nutzerGefunden As Boolean = False
        For Each n In nutzerListe
            If n(0) = uID Then nutzerGefunden = True
        Next

        If Not nutzerGefunden Then
            Console.WriteLine("Nutzer-ID nicht gefunden!")
            Return
        End If

        Console.Write("ISBN eingeben: ")
        Dim isbn As String = Console.ReadLine()

        For Each buch In buecherListe
            If buch(0) = isbn Then
                If buch(3) = "ausgeliehen" Then
                    Console.WriteLine("Buch ist bereits ausgeliehen.")
                Else
                    buch(3) = "ausgeliehen"
                    buch(4) = uID
                    Console.WriteLine("Buch erfolgreich an " & uID & " ausgeliehen.")
                End If
                Return
            End If
        Next
        Console.WriteLine("Buch nicht gefunden.")
    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Gibt ein Buch zurück und macht es wieder verfügbar.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Löscht die Nutzer-ID im Feld Index 4 des Buch-Arrays.
    '''  
    Sub BuchZurueckgeben()
        Console.Write("ISBN eingeben: ")
        Dim isbn As String = Console.ReadLine()

        For Each buch In buecherListe
            If buch(0) = isbn Then
                If buch(3) = "verfügbar" Then
                    Console.WriteLine("Buch ist nicht ausgeliehen.")
                Else
                    buch(3) = "verfügbar"
                    buch(4) = ""
                    Console.WriteLine("Buch erfolgreich zurückgegeben.")
                End If
                Return
            End If
        Next
        Console.WriteLine("Buch nicht gefunden.")
    End Sub

    ''' ---------------------------------------------------------- 
    '''  
    ''' Filtert die Bücherliste nach einer bestimmten Nutzer-ID.
    ''' 
    ''' (Keine Parameter)
    ''' (Kein Rückgabewert)
    '''  
    ''' Hilft dabei zu sehen, welche Medien eine Person aktuell besitzt.
    '''  
    Sub BuecherVonNutzer()
        Console.Write("Nutzer-ID eingeben: ")
        Dim uID As String = Console.ReadLine()
        Dim hatBücher As Boolean = False

        Console.WriteLine("Ausgeliehene Bücher von " & uID & ":")
        For Each buch In buecherListe
            If buch(4) = uID Then
                Console.WriteLine("- " & buch(1))
                hatBücher = True
            End If
        Next

        If Not hatBücher Then Console.WriteLine("Dieser Nutzer hat keine Bücher ausgeliehen.")
    End Sub

End Module