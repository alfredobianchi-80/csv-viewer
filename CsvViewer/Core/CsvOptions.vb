Option Strict On
Option Explicit On

Imports System.Text

Namespace Core

    ''' <summary>Modalità di scelta del separatore di campo.</summary>
    Public Enum DelimiterMode
        ''' <summary>Rileva automaticamente tra punto e virgola e virgola.</summary>
        Automatic = 0
        ''' <summary>Punto e virgola (;).</summary>
        Semicolon = 1
        ''' <summary>Virgola (,).</summary>
        Comma = 2
    End Enum

    ''' <summary>Modalità di scelta della codifica dei caratteri.</summary>
    Public Enum EncodingMode
        ''' <summary>BOM se presente, altrimenti UTF-8 se valido, altrimenti Windows-1252.</summary>
        Automatic = 0
        Utf8 = 1
        Windows1252 = 2
    End Enum

    ''' <summary>Opzioni di lettura di un file CSV.</summary>
    Public Class CsvOptions
        Public Property Delimiter As DelimiterMode = DelimiterMode.Automatic
        Public Property Encoding As EncodingMode = EncodingMode.Automatic
        ''' <summary>Se True la prima riga contiene i nomi delle colonne.</summary>
        Public Property HasHeader As Boolean = True
        ''' <summary>Se True riconosce colonne numeriche e di data (necessario per ordinamenti e grafici corretti).</summary>
        Public Property InferTypes As Boolean = True
    End Class

    ''' <summary>Risultato della lettura di un file CSV.</summary>
    Public Class CsvLoadResult
        ''' <summary>Dati letti. Le colonne hanno nome tecnico "c0", "c1"... e intestazione originale in Caption.</summary>
        Public Property Table As DataTable
        Public Property Delimiter As Char
        Public Property Encoding As Encoding
        ''' <summary>True se il file iniziava con il BOM (da riscrivere uguale al salvataggio).</summary>
        Public Property HasBom As Boolean
        ''' <summary>Numero di righe con un numero di campi diverso dall'intestazione.</summary>
        Public Property IrregularRows As Integer
        Public Property FilePath As String
    End Class

End Namespace
